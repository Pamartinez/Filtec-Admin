import { defineConfig } from '@playwright/test';

// The suite owns its environment: global-setup seeds an isolated JSON database, starts the app
// against it, and signs each role in. No `webServer` block — the seed must land before the process
// starts (the JSON handlers read their files once, in their constructors), and on Windows a
// webServer command that spawns dotnet as a child leaves the child alive when Playwright kills it.
export default defineConfig({
  testDir: './qa/specs',
  testMatch: ['**/*.spec.mjs'],

  globalSetup:    './qa/support/global-setup.mjs',
  globalTeardown: './qa/support/global-teardown.mjs',

  outputDir: 'qa/.run/test-results',
  reporter: [
    ['list'],
    // 'on-failure', not 'always': the report opens itself when there is something to look at, but an
    // unattended or background run still finishes without blocking on a browser.
    ['html', { outputFolder: 'qa/.run/report', open: 'on-failure' }],
    ['junit', { outputFile: 'qa/.run/junit.xml' }],
    // Where the time goes: per-step waiting, time with a modal open, and any step that hits the
    // action-timeout budget — which means a locator never matched, not that the app is slow.
    ['./qa/support/timing-reporter.mjs', { outputFile: 'qa/.run/timings.csv' }],
  ],

  // One retry so `trace: 'on-first-retry'` actually produces a trace. The old config asked for
  // traces but left retries at 0, so none were ever written.
  retries: process.env.CI ? 2 : 1,

  // Serial for now: the app is a single process over one shared JSON database, and the JSON handlers
  // hold an unlocked in-memory List<T> singleton shared across circuits.
  workers: 1,
  fullyParallel: false,

  timeout: 120_000,
  expect: { timeout: 15_000 },

  use: {
    baseURL: `http://localhost:${process.env.QA_PORT ?? 7100}`,
    screenshot: 'only-on-failure',
    video: 'retain-on-failure',
    trace: 'on-first-retry',
    headless: process.env.PW_HEADED !== '1',
    slowMo: process.env.PW_SLOW_MO ? Number(process.env.PW_SLOW_MO) : 0,
    // 1920x1080 is the app's design target; adaptive-ui.spec.mjs drives 1280/1440 explicitly.
    viewport: { width: 1920, height: 1080 },
    // 8s, not 15s. The slowest legitimate in-test action measured is ~0.5s, so this is ample — and a
    // locator that can never match now fails the test instead of silently spending 15s behind a
    // `.catch()`. Navigation keeps its own budget below.
    actionTimeout: 8_000,
    navigationTimeout: 45_000,
    ignoreHTTPSErrors: true,
    locale: 'es-CR',
    timezoneId: 'America/Costa_Rica',
    acceptDownloads: true,
  },
});
