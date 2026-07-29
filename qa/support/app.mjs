// Starts and stops the Blazor Server app for a QA run.
//
// Deliberately not Playwright's `webServer`: the seed must land before the process starts (see
// seed.mjs), and on Windows a `webServer` command that spawns dotnet as a child leaves the child
// alive when Playwright kills the wrapper. Owning the lifecycle here keeps the order explicit and
// the teardown reliable.
import { spawn, execSync } from 'node:child_process';
import { existsSync } from 'node:fs';
import { APP_BIN, APP_DLL, BASE, DB_DIR, PORT } from './env.mjs';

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
 * Launch the app against the run's isolated JSON database.
 * `FolderPath` is passed as an environment variable so appsettings.QA.json's absolute path is
 * overridden and the suite is portable across machines.
 */
export async function startApp() {
  if (!existsSync(APP_DLL)) {
    throw new Error(`Filtec.Admin.dll not found at ${APP_DLL}. Run: dotnet build Formula.Calculator.slnx`);
  }

  killPort();

  const child = spawn('dotnet', [APP_DLL], {
    cwd: APP_BIN,
    detached: true,
    stdio: 'ignore',
    env: {
      ...process.env,
      ASPNETCORE_ENVIRONMENT: 'QA',
      ASPNETCORE_URLS: BASE,
      DataSource: 'Json',
      FolderPath: DB_DIR,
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
