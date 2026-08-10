// Shared paths, port and run-state for the QA harness. Everything machine-specific is derived
// here so no other file hard-codes an absolute path (the old suite pinned
// "D:\My Repo\Formula.Calculator\DataBase\qa" in appsettings.QA.json and in qa-integration.mjs).
import { fileURLToPath } from 'node:url';
import { dirname, resolve } from 'node:path';
import { readFileSync, writeFileSync, mkdirSync, existsSync } from 'node:fs';

const here = dirname(fileURLToPath(import.meta.url));

export const REPO      = resolve(here, '../..');
export const APP_DIR   = resolve(REPO, 'src/Filtec.Admin');
export const APP_BIN   = resolve(APP_DIR, 'bin/Debug/net10.0');
export const APP_DLL   = resolve(APP_BIN, 'Filtec.Admin.dll');
export const QA_DIR    = resolve(REPO, 'qa');
export const RUN_DIR   = resolve(QA_DIR, '.run');           // git-ignored run state
export const AUTH_DIR  = resolve(RUN_DIR, 'auth');          // per-role storageState
export const STATE_FILE = resolve(RUN_DIR, 'state.json');   // port + pid, for teardown

export const PORT = Number(process.env.QA_PORT ?? 7100);
export const BASE = `http://localhost:${PORT}`;

// SQL Server is the only backend — the JSON store and the QA_DATA_SOURCE switch that selected it were
// removed on 2026-07-30. Requires the `sqlserver` container to be up and Filtec_QA provisioned; see
// doc/40-sql-server-docker.md.

// Its own database, never the dev one. resetDatabase() truncates every table on each run, so pointing
// this at Filtec would destroy dev data.
export const QA_DB_NAME = process.env.QA_DB_NAME ?? 'Filtec_QA';

const SQL_HOST = process.env.QA_SQL_HOST ?? 'localhost';
const SQL_PORT = Number(process.env.QA_SQL_PORT ?? 1433);
const SQL_USER = process.env.QA_SQL_USER ?? 'Filtec';
const SQL_PASS = process.env.QA_SQL_PASSWORD ?? 'MyPass@word';

/** Config for the `mssql` driver used by the seeder. */
export const SQL_CONFIG = {
  server: SQL_HOST,
  port: SQL_PORT,
  database: QA_DB_NAME,
  user: SQL_USER,
  password: SQL_PASS,
  // The container serves a self-signed certificate, so encryption has to be trusted explicitly or
  // every connection fails the handshake.
  options: { encrypt: true, trustServerCertificate: true },
};

/** The same target as an ADO.NET string, for the app process. */
export const SQL_CONNECTION_STRING =
  `Server=${SQL_HOST},${SQL_PORT};Database=${QA_DB_NAME};User Id=${SQL_USER};Password=${SQL_PASS};`
  + 'TrustServerCertificate=True;MultipleActiveResultSets=True;';

export function ensureDirs() {
  for (const d of [RUN_DIR, AUTH_DIR]) mkdirSync(d, { recursive: true });
}

export function writeRunState(state) {
  ensureDirs();
  writeFileSync(STATE_FILE, JSON.stringify(state, null, 2), 'utf8');
}

export function readRunState() {
  if (!existsSync(STATE_FILE)) return null;
  try { return JSON.parse(readFileSync(STATE_FILE, 'utf8')); } catch { return null; }
}

export const storageStateFor = role => resolve(AUTH_DIR, `${role}.json`);
