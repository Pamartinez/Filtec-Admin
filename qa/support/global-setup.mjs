// One ordered place for everything the suite needs before the first test runs.
//
// The order is not incidental: the JSON handlers read their files once at construction (seed.mjs),
// so the dataset must exist before the app starts; and the app must be serving before anyone can
// log in to produce a storageState.
import { seedDatabase } from './seed.mjs';
import { startApp, stopApp } from './app.mjs';
import { createRoleStates } from './auth.mjs';
import { BASE, DB_DIR, ensureDirs, writeRunState } from './env.mjs';

export default async function globalSetup() {
  ensureDirs();

  console.log('[qa] seeding isolated database …');
  seedDatabase();
  console.log(`[qa]   -> ${DB_DIR}`);

  console.log('[qa] starting app …');
  const pid = await startApp();
  console.log(`[qa]   -> ${BASE} (pid ${pid})`);

  try {
    console.log('[qa] signing in each role …');
    const states = await createRoleStates();
    console.log(`[qa]   -> ${Object.keys(states).join(', ')}`);
    writeRunState({ pid, base: BASE, dbDir: DB_DIR, startedAt: new Date().toISOString() });
  } catch (err) {
    // Leaving a live server behind after a failed setup makes the next run fail on a busy port.
    stopApp();
    throw err;
  }
}
