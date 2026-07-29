// Where the suite's time actually goes.
//
// Written because a 15s swallowed action timeout is invisible: the modal just sits there, the test
// passes, and nothing in the output says a locator was never found. `.catch()` around an
// auto-waiting call turns a harness bug into pure runtime, and that accounted for 65 % of a
// 27-minute run before anyone noticed.
//
// Playwright hands reporters every locator call as a step with a duration, so this needs no
// cooperation from the specs: onStepEnd is the whole measurement. Modal-open durations are the one
// thing steps cannot show (a modal's lifetime spans many steps), so Modal records those as
// annotations and they are aggregated here.
import fs from 'node:fs';
import path from 'node:path';

/** Steps at or above this are reported individually — it is the action-timeout budget. */
const SLOW_STEP_MS = 8_000;

/** Only these categories are real waiting; 'hook' and 'test.step' are containers. */
const MEASURED = new Set(['pw:api', 'expect']);

const ms = n => `${(n / 1000).toFixed(1)}s`;

export default class TimingReporter {
  constructor(options = {}) {
    this.outputFile = options.outputFile ?? 'qa/.run/timings.csv';
    this.tests = [];        // one row per test
    this.slowSteps = [];    // every step >= SLOW_STEP_MS, across the run
    this.byStep = new Map();  // step title -> { total, count }
    this.byModal = new Map(); // modal title -> { total, count, max }
    this.current = null;
  }

  onTestBegin() {
    this.current = { steps: [], byCategory: new Map() };
  }

  onStepEnd(test, result, step) {
    if (!this.current || !MEASURED.has(step.category)) return;

    const title = (step.title ?? '').replace(/\s+/g, ' ').trim();
    this.current.steps.push({ title, ms: step.duration, category: step.category });

    const cat = this.current.byCategory;
    cat.set(step.category, (cat.get(step.category) ?? 0) + step.duration);

    const agg = this.byStep.get(title) ?? { total: 0, count: 0 };
    agg.total += step.duration;
    agg.count += 1;
    this.byStep.set(title, agg);

    if (step.duration >= SLOW_STEP_MS) {
      this.slowSteps.push({ ms: step.duration, title, test: test.title, file: relFile(test) });
    }
  }

  onTestEnd(test, result) {
    const steps = this.current?.steps ?? [];
    const slowest = steps.reduce((a, b) => (b.ms > (a?.ms ?? -1) ? b : a), null);

    // Annotations live on the result in recent Playwright and on the case in older builds.
    const annotations = result.annotations ?? test.annotations ?? [];
    let modalTotal = 0;
    for (const a of annotations) {
      if (a.type !== 'modal-open') continue;
      const m = /^(.*) (\d+)ms$/.exec(a.description ?? '');
      if (!m) continue;
      const [, title, raw] = m;
      const open = Number(raw);
      modalTotal += open;
      const agg = this.byModal.get(title) ?? { total: 0, count: 0, max: 0 };
      agg.total += open;
      agg.count += 1;
      agg.max = Math.max(agg.max, open);
      this.byModal.set(title, agg);
    }

    this.tests.push({
      file: relFile(test),
      title: test.title,
      status: result.status,
      ms: result.duration,
      api: this.current?.byCategory.get('pw:api') ?? 0,
      expect: this.current?.byCategory.get('expect') ?? 0,
      steps: steps.length,
      slowestMs: slowest?.ms ?? 0,
      slowestTitle: slowest?.title ?? '',
      modalOpenMs: modalTotal,
    });
    this.current = null;
  }

  onEnd() {
    if (!this.tests.length) return;
    this.writeCsv();

    const total = this.tests.reduce((s, t) => s + t.ms, 0);
    const line = '─'.repeat(96);

    console.log(`\n${line}\n  TIMING — ${this.tests.length} tests, ${ms(total)} of test time\n${line}`);

    this.table('Slowest tests', this.tests.slice().sort((a, b) => b.ms - a.ms).slice(0, 12),
      t => `${pad(ms(t.ms), 7)} ${pad(`api ${ms(t.api)}`, 12)} ${t.file} › ${clip(t.title, 44)}`);

    const worstSteps = [...this.byStep.entries()]
      .map(([title, a]) => ({ title, ...a }))
      .sort((a, b) => b.total - a.total)
      .slice(0, 10);
    this.table('Most expensive step kinds (cumulative)', worstSteps,
      s => `${pad(ms(s.total), 8)} ${pad(`×${s.count}`, 6)} ${clip(s.title, 68)}`);

    if (this.byModal.size) {
      const modals = [...this.byModal.entries()]
        .map(([title, a]) => ({ title, ...a }))
        .sort((a, b) => b.total - a.total);
      this.table('Time with a modal open', modals,
        m => `${pad(ms(m.total), 8)} ${pad(`×${m.count}`, 6)} max ${pad(ms(m.max), 7)} ${clip(m.title, 48)}`);
    }

    // The headline check: any single step at the action-timeout budget is a locator that never
    // resolved, not a slow app.
    if (this.slowSteps.length) {
      this.table(`Steps at or over ${ms(SLOW_STEP_MS)} — likely a locator that never matched`,
        this.slowSteps.sort((a, b) => b.ms - a.ms).slice(0, 15),
        s => `${pad(ms(s.ms), 7)} ${s.file} › ${clip(s.test, 34)} :: ${clip(s.title, 44)}`);
    } else {
      console.log(`\n  No step reached ${ms(SLOW_STEP_MS)}. ✓`);
    }

    console.log(`\n  Full detail: ${this.outputFile}\n${line}\n`);
  }

  table(heading, rows, render) {
    if (!rows.length) return;
    console.log(`\n  ${heading}`);
    for (const r of rows) console.log(`    ${render(r)}`);
  }

  writeCsv() {
    const head = 'file,test,status,duration_ms,pw_api_ms,expect_ms,steps,slowest_ms,slowest_step,modal_open_ms';
    const body = this.tests
      .slice()
      .sort((a, b) => b.ms - a.ms)
      .map(t => [t.file, t.title, t.status, t.ms, t.api, t.expect, t.steps, t.slowestMs, t.slowestTitle, t.modalOpenMs]
        .map(csv).join(','));

    fs.mkdirSync(path.dirname(this.outputFile), { recursive: true });
    fs.writeFileSync(this.outputFile, [head, ...body].join('\n') + '\n', 'utf8');
  }
}

const csv = v => {
  const s = String(v ?? '');
  return /[",\n]/.test(s) ? `"${s.replace(/"/g, '""')}"` : s;
};
const pad = (s, n) => String(s).padEnd(n);
const clip = (s, n) => (s.length > n ? `${s.slice(0, n - 1)}…` : s);
const relFile = test => (test.location?.file ?? '').split(/[\\/]qa[\\/]specs[\\/]/).pop() || 'unknown';
