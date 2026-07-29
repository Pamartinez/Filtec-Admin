// Writes the QA dataset to the isolated JSON database for this run.
//
// TIMING IS LOAD-BEARING: src/Filtec.Data.Json/Handlers/Handler.cs:23-31 reads each file ONCE in its
// constructor, and every handler is registered AddSingleton. So the files must be on disk before
// the server process starts — re-seeding a running app is invisible to it. Callers must therefore
// seed, then start; never the other way round.
import { writeFileSync } from 'node:fs';
import { resolve } from 'node:path';
import { DB_DIR, ensureDirs } from './env.mjs';
import { buildDataset } from './dataset.mjs';

/** File name per dataset key, matching each JSON handler's hard-coded file. */
const FILES = {
  searchtags:     'searchtags.json',
  suppliers:      'suppliers.json',
  materiales:     'materiales.json',
  empaques:       'empaques.json',
  formulas:       'formulas.json',
  productos:      'productos.json',
  presentaciones: 'presentaciones.json',
  empleados:      'empleados.json',
  useraccounts:   'useraccounts.json',
  ausencias:      'ausencias.json',
};

/**
 * Write a full, known dataset to the run's DB folder, replacing whatever was there.
 * Returns the dataset so a caller can assert against the same objects the app will load.
 */
export function seedDatabase(today = new Date()) {
  ensureDirs();
  const data = buildDataset(today);
  for (const [key, file] of Object.entries(FILES)) {
    writeFileSync(resolve(DB_DIR, file), JSON.stringify(data[key] ?? [], null, 2), 'utf8');
  }
  return data;
}

/** Read back what the app has persisted — the only way to assert storage without a DB client. */
export async function readTable(key) {
  const { readFileSync } = await import('node:fs');
  return JSON.parse(readFileSync(resolve(DB_DIR, FILES[key]), 'utf8'));
}
