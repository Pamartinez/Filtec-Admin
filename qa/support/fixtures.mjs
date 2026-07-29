// Role-scoped fixtures. A spec declares the role it needs and gets a page that is already signed in
// and sitting on a loaded app shell.
import { test as base, expect } from '@playwright/test';
import { BASE, storageStateFor } from './env.mjs';
import { waitForApp } from './auth.mjs';
import { list } from './ui/list.mjs';
import { clearOrphanOverlays } from './ui/overlays.mjs';

/** Open the app and wait until it is actually usable. */
async function openApp(page) {
  await page.goto(BASE, { waitUntil: 'domcontentloaded' });
  await waitForApp(page);
  return page;
}

function rolePage(role) {
  return async ({ browser }, use) => {
    const context = await browser.newContext({ storageState: storageStateFor(role) });
    const page = await context.newPage();
    await openApp(page);
    try {
      await use(page);
    } finally {
      await clearOrphanOverlays(page).catch(() => {});
      await context.close();
    }
  };
}

export const test = base.extend({
  /** Signed out — the default for security checks. */
  anonPage: async ({ browser }, use) => {
    const context = await browser.newContext({ storageState: undefined });
    const page = await context.newPage();
    await openApp(page);
    try { await use(page); } finally { await context.close(); }
  },

  adminPage:    rolePage('admin'),
  editorPage:   rolePage('editor'),
  viewerPage:   rolePage('viewer'),
  catalogoPage: rolePage('catalogo'),

  /** `list(page, 'materiales')` without importing it in every spec. */
  ui: async ({}, use) => { await use({ list }); },
});

export { expect, list };
export * as fields from './ui/fields.mjs';
export { Modal } from './ui/modal.mjs';
export { clearOrphanOverlays, expectModalClosed } from './ui/overlays.mjs';
export { MODULES, GROUPS, EXPECTED_ACCESS } from './ui/modules.mjs';
export { ID, NAME, ROLES, UNUSED, IN_USE, currentFortnight } from './dataset.mjs';
export { BASE } from './env.mjs';
export { readTable } from './seed.mjs';
