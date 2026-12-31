// Starts and stops the Blazor Server app for a QA run.
//
// Deliberately not Playwright's `webServer`: the seed must land before the process starts (see
// seed.mjs), and on Windows a `webServer` command that spawns dotnet as a child leaves the child
// alive when Playwright kills the wrapper. Owning the lifecycle here keeps the order explicit and
// the teardown reliable.
import { spawn, execSync } from 'node:child_process';
import { existsSync, openSync } from 'node:fs';
import { resolve } from 'node:path';
import { APP_BIN, APP_DLL, BASE, PORT, RUN_DIR, SQL_CONNECTION_STRING } from './env.mjs';

/** Where the app's own stdout/stderr goes. */
export const APP_LOG = resolve(RUN_DIR, 'app.log');

/** Kill whatever currently listens on the QA port, so a stale run cannot poison this one. */
export function killPort(port = PORT) {
  try {
    execSync(
      `powershell -NoProfile -Command "try { Stop-Process -Id (Get-NetTCPConnection -LocalPort ${port} -State Listen -ErrorAction Stop).OwningProcess -Force -ErrorAction Stop } catch { }"`,
      { stdio: 'ignore' },
    );
  } catch { /* nothing was listening */ }
}

async function waitForReady(timeoutMs = 60_000) {
  const deadline = Date.now() + timeoutMs;
  while (Date.now() < deadline) {
    try {
      const res = await fetch(BASE, { signal: AbortSignal.timeout(1500) });
      if (res.ok) return true;
    } catch { /* still starting */ }
    await new Promise(r => setTimeout(r, 300));
  }
  return false;
}

/**
 * Launch the app against the run's isolated database.
 *
 * The connection string is passed as an environment variable, which outranks appsettings.QA.json. The
 * doubled underscore in SqlConfiguration__ConnectionStrings__SqlServerConnection is how ASP.NET maps an
 * environment variable onto nested configuration, so no app code has to change.
 *
 * appsettings.QA.json names Filtec_QA as well, deliberately duplicating this value. Removing the JSON
 * backend turned a missing override from "run on files" into "run on the DEV database" — and
 * resetDatabase() truncates every table, so that fallback would have destroyed dev data. Both layers now
 * point at Filtec_QA, so the suite cannot reach Filtec even if this env var is dropped.
 */
function backendEnv() {
  return {
    DataSource: 'Sql',
    SqlConfiguration__ConnectionStrings__SqlServerConnection: SQL_CONNECTION_STRING,
  };
}

export async function startApp() {
  if (!existsSync(APP_DLL)) {
    throw new Error(`Filtec.Admin.dll not found at ${APP_DLL}. Run: dotnet build Formula.Calculator.slnx`);
  }

  killPort();

  // The app's output goes to qa/.run/app.log rather than being discarded. With stdio:'ignore' a
  // server-side exception left no trace anywhere, so a failing spec only ever showed "element not
  // found" and the actual cause had to be reproduced by hand.
  const log = openSync(APP_LOG, 'w');

  const child = spawn('dotnet', [APP_DLL], {
    cwd: APP_BIN,
    detached: true,
    stdio: ['ignore', log, log],
    env: {
      ...process.env,
      ASPNETCORE_ENVIRONMENT: 'QA',
      ASPNETCORE_URLS: BASE,
      ...backendEnv(),
    },
  });
  child.unref();

  if (!await waitForReady()) {
    killPort();
    throw new Error(`App did not become ready at ${BASE} within 60s.`);
  }
  return child.pid;
}

export function stopApp() {
  killPort();
}
