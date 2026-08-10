// Writes the QA dataset to the isolated database for this run.
//
// A thin pass-through to sql.mjs since the JSON backend was removed (2026-07-30). It stays as its own
// module because every spec imports seedDatabase/readTable from here, and because the seed-then-start
// ordering below is a rule about the harness, not about SQL.
//
// Callers must seed, then start the app — never the other way round. That mattered absolutely on the old
// JSON backend, whose singleton handlers read each file once in their constructor, so re-seeding a
// running app was invisible to it. SQL queries live and does not care, but the order is kept so there is
// one code path and so a future cache cannot reintroduce the bug quietly.
import { seedSqlDatabase, readSqlTable } from './sql.mjs';

/**
 * Replace the run's database with a full, known dataset.
 * Returns the dataset so a caller can assert against the same objects the app will load.
 */
export async function seedDatabase(today = new Date()) {
  return seedSqlDatabase(today);
}

/** Read back what the app has persisted. */
export async function readTable(key) {
  return readSqlTable(key);
}
