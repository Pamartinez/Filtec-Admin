// One ordered place for everything the suite needs before the first test runs.
//
// The order is not incidental: the dataset must exist before the app starts (see seed.mjs), and the app
// must be serving before anyone can log in to produce a storageState.
import { seedDatabase } from './seed.mjs';
import { startApp, stopApp } from './app.mjs';
import { createRoleStates } from './auth.mjs';
import { BASE, QA_DB_NAME, ensureDirs, writeRunState } from './env.mjs';

export default async function globalSetup() {
  ensureDirs();

  console.log('[qa] seeding isolated database …');
  await seedDatabase();
  console.log(`[qa]   -> ${QA_DB_NAME}`);

  console.log('[qa] starting app …');
  const pid = await startApp();
  console.log(`[qa]   -> ${BASE} (pid ${pid})`);

  try {
    console.log('[qa] signing in each role …');
    const states = await createRoleStates();
    console.log(`[qa]   -> ${Object.keys(states).join(', ')}`);
    writeRunState({
      pid, base: BASE, db: QA_DB_NAME,
      startedAt: new Date().toISOString(),
    });
  } catch (err) {
    // Leaving a live server behind after a failed setup makes the next run fail on a busy port.
    stopApp();
    throw err;
  }
}
