// Logs each role in through the real UI once per run and saves its cookie as a storageState file.
//
// Specs then start already authenticated, which keeps credential handling in exactly one place
// (security.spec.mjs still drives the modal by hand) and avoids paying for a login per test.
import { chromium } from '@playwright/test';
import { BASE, storageStateFor } from './env.mjs';
import { ROLES } from './dataset.mjs';
import { fillText } from './ui/fields.mjs';

/** Wait until the Blazor circuit has rendered the shell; nothing is interactive before this. */
export async function waitForApp(page) {
  await page.waitForSelector('.app-nav-menu', { state: 'visible', timeout: 45_000 });
}

/**
 * Drive the login popup as a person would: open it, type, submit.
 * Exported so security.spec.mjs can reuse the exact same interaction it is asserting on.
 */
export async function loginThroughUi(page, user, password) {
  await page.locator('#login').click();

  const modal = page.locator('.ant-modal-wrap').filter({
    has: page.locator('.ant-modal-title', { hasText: /Ingresar/i }),
  }).first();
  await modal.waitFor({ state: 'visible' });

  // Addressed through the shared field adapter: Blazor peppers the markup with <!--!--> comment
  // nodes, so a label's textContent is "\n  Usuario\n" and a strict /^Usuario$/ never matches.
  await fillText(modal, 'Usuario', user);
  await fillText(modal, 'Contraseña', password);
  await page.locator('#login-submit').click();
}

/** True once the header shows a signed-in user. Login triggers a full reload, so re-wait for the shell. */
export async function waitForSignedIn(page, timeout = 45_000) {
  await page.waitForSelector('.app-user-name', { state: 'visible', timeout });
}

/** Log every role in and persist its storageState. Returns the map of role -> file path. */
export async function createRoleStates() {
  const browser = await chromium.launch();
  const created = {};
  try {
    for (const [role, creds] of Object.entries(ROLES)) {
      const context = await browser.newContext({ viewport: { width: 1920, height: 1080 } });
      const page = await context.newPage();
      try {
        await page.goto(BASE, { waitUntil: 'domcontentloaded' });
        await waitForApp(page);
        await loginThroughUi(page, creds.user, creds.password);
        await waitForSignedIn(page);

        const path = storageStateFor(role);
        await context.storageState({ path });
        created[role] = path;
      } finally {
        await context.close();
      }
    }
  } finally {
    await browser.close();
  }
  return created;
}
