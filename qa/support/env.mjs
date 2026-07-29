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
export const DB_DIR    = resolve(RUN_DIR, 'db');            // isolated JSON DB for this run
export const AUTH_DIR  = resolve(RUN_DIR, 'auth');          // per-role storageState
export const STATE_FILE = resolve(RUN_DIR, 'state.json');   // port + pid, for teardown

export const PORT = Number(process.env.QA_PORT ?? 7100);
export const BASE = `http://localhost:${PORT}`;

export function ensureDirs() {
  for (const d of [RUN_DIR, DB_DIR, AUTH_DIR]) mkdirSync(d, { recursive: true });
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
