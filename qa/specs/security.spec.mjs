// Login and access control.
//
// This is the spec that guards the TEMP LOGIN BYPASS rollback: MainLayout used to hand anonymous
// visitors AccessLevel.Admin, which opened the entire site to anyone. If that ever regresses, the
// first test here fails immediately.
import { test, expect, list, fields, BASE, ROLES, NAME, MODULES, GROUPS, EXPECTED_ACCESS } from '../support/fixtures.mjs';
import { loginThroughUi, waitForApp, waitForSignedIn } from '../support/auth.mjs';

// ── anonymous ────────────────────────────────────────────────────────────────────────────────────
/**
 * Fetch an antiforgery cookie + its matching request token, the way login.js does.
 *
 * The cookie must be replayed by hand: Playwright's `request` fixture keeps its own cookie jar, and
 * the double-submit check compares the cookie against the form field, so sending one without the
 * other is indistinguishable from a forgery.
 */
async function antiforgeryPair(request) {
  const response = await request.get(`${BASE}/Account/antiforgery`);
  expect(response.status()).toBe(200);

  const setCookie = response.headersArray()
    .filter(h => h.name.toLowerCase() === 'set-cookie')
    .map(h => h.value.split(';')[0]);
  expect(setCookie.length, 'the endpoint must issue an antiforgery cookie').toBeGreaterThan(0);

  return { token: (await response.json()).token, cookie: setCookie.join('; ') };
}

test.describe('anonymous visitor', () => {
  test('sees only Catálogo, and it is read-only', async ({ anonPage: page }) => {
    // The menu offers one destination — no Precios/Producción/Gestión/Administración groups.
    await expect(page.locator('.app-nav-menu .ant-menu-item, .app-nav-menu .ant-menu-submenu')).toHaveCount(1);
    for (const group of GROUPS) {
      await expect(page.locator('.app-nav-menu', { hasText: group })).toHaveCount(0);
    }

    const catalogo = list(page, 'catalogo');
    await catalogo.expectLoaded();
    await expect(catalogo.heading()).toBeVisible();

    // Ver + Refrescar only. Nothing that writes, and no export.
    expect(await catalogo.availableActions()).toEqual(['view', 'refresh']);
    await expect(page.locator('#global-export')).toHaveCount(0);

    // And an invitation to sign in.
    await expect(page.locator('#login')).toBeVisible();
  });

  test('cannot reach another module by typing its URL', async ({ anonPage: page }) => {
    await page.goto(`${BASE}/materiales`, { waitUntil: 'domcontentloaded' });
    await waitForApp(page);
    // MainLayout.ApplyUrl runs CanAccessModule and falls back to Catálogo.
    await expect(page.getByRole('heading', { name: 'Catálogo', exact: true })).toBeVisible();
    await expect(page.getByRole('heading', { name: 'Materiales', exact: true })).toHaveCount(0);
  });

  test('logout cannot be forced without an antiforgery token', async ({ request }) => {
    // A signed-in user must not be signable-out by a cross-site form post.
    expect((await request.post(`${BASE}/Account/logout`)).status()).toBe(400);
    expect((await request.post(`${BASE}/Account/logout`, {
      form: { __RequestVerificationToken: 'forged' },
    })).status()).toBe(400);
  });
});

// ── signing in ───────────────────────────────────────────────────────────────────────────────────
test.describe('login', () => {
  test('wrong password is rejected with an inline message and the popup stays open', async ({ anonPage: page }) => {
    await loginThroughUi(page, ROLES.admin.user, 'definitivamente-incorrecta');

    const error = page.locator('.ant-modal-wrap .login-error[role="alert"]');
    await expect(error).toBeVisible();
    await expect(error).toHaveText('Usuario o contraseña inválidos.');

    // Still anonymous, and the popup is still there to try again.
    await expect(page.locator('.app-user-name')).toHaveCount(0);
    await expect(page.locator('#login-submit')).toBeVisible();
  });

  test('empty credentials are rejected', async ({ anonPage: page }) => {
    // LoginModal has no client-side required check (neither field is marked Required), so this
    // round-trips to the server. Documenting real behaviour, not asserting a guard that isn't there.
    await loginThroughUi(page, '', '');
    await expect(page.locator('.ant-modal-wrap .login-error[role="alert"]')).toBeVisible();
    await expect(page.locator('.app-user-name')).toHaveCount(0);
  });

  test('login cannot be forced without an antiforgery token', async ({ request }) => {
    // /Account/login binds [FromForm], so UseAntiforgery validates it. A cross-site form post cannot
    // read the antiforgery cookie to forge the matching field, so it never reaches the credentials.
    expect((await request.post(`${BASE}/Account/login`, {
      form: { userName: ROLES.admin.user, password: ROLES.admin.password },
    })).status()).toBe(400);

    expect((await request.post(`${BASE}/Account/login`, {
      form: { userName: ROLES.admin.user, password: ROLES.admin.password, __RequestVerificationToken: 'forged' },
    })).status()).toBe(400);
  });

  test('the login endpoint answers 401 — not 400 — for bad credentials', async ({ request }) => {
    // Regression guard: UseStatusCodePagesWithReExecute used to re-run the failed POST against
    // /not-found, a Razor component endpoint requiring antiforgery, rewriting the 401 into a 400
    // with an HTML antiforgery body.
    //
    // The token has to be real now, and this is also what proves antiforgery did not simply swallow
    // the endpoint: with a valid pair the credentials are still what decides 401 vs 200.
    const { token, cookie } = await antiforgeryPair(request);
    const headers = { cookie };

    expect((await request.post(`${BASE}/Account/login`, {
      headers,
      form: { userName: ROLES.admin.user, password: 'nope', __RequestVerificationToken: token },
    })).status()).toBe(401);

    expect((await request.post(`${BASE}/Account/login`, {
      headers,
      form: { userName: ROLES.admin.user, password: ROLES.admin.password, __RequestVerificationToken: token },
    })).status()).toBe(200);
  });

  test('Enter submits the form', async ({ anonPage: page }) => {
    await page.locator('#login').click();
    const modal = page.locator('.ant-modal-wrap').filter({
      has: page.locator('.ant-modal-title', { hasText: /Ingresar/i }),
    }).first();
    await expect(modal).toBeVisible();

    // Addressed by label, not position: the form's first <input> is the hidden
    // __RequestVerificationToken that AntBlazor's <Form> emits.
    // fillText blurs each field, which is what commits Blazor's binding — a bare fill() leaves the
    // model empty and the sign-in would be rejected for reasons that have nothing to do with Enter.
    await fields.fillText(modal, 'Usuario', ROLES.admin.user);
    await fields.fillText(modal, 'Contraseña', ROLES.admin.password);

    const password = fields.formItem(modal, 'Contraseña').locator('input').first();
    await password.click();
    await password.press('Enter');            // LoginModal wires OnKeyDown -> DoLogin

    await waitForSignedIn(page);
    await expect(page.locator('.app-user-name')).toHaveText(ROLES.admin.user);
  });

  test('Cancelar closes the popup and leaves the visitor anonymous', async ({ anonPage: page }) => {
    await page.locator('#login').click();
    const modal = page.locator('.ant-modal-wrap').filter({
      has: page.locator('.ant-modal-title', { hasText: /Ingresar/i }),
    }).first();
    await expect(modal).toBeVisible();
    await page.locator('#login-cancel').click();
    await expect(modal).toBeHidden();
    await expect(page.locator('#login')).toBeVisible();
  });

  test('signing in as admin opens the whole site', async ({ anonPage: page }) => {
    await loginThroughUi(page, ROLES.admin.user, ROLES.admin.password);
    await waitForSignedIn(page);

    await expect(page.locator('.app-user-name')).toHaveText(ROLES.admin.user);
    await expect(page.locator('.app-role-label')).toContainText(/Admin/i);
    for (const group of GROUPS) {
      await expect(page.locator('.app-nav-menu [data-submenu-key]', { hasText: group }).first()).toBeVisible();
    }
    await expect(page.locator('#global-export')).toBeVisible();
  });
});

// ── logging out ──────────────────────────────────────────────────────────────────────────────────
test('logging out returns to the anonymous, Catálogo-only view', async ({ adminPage: page }) => {
  await expect(page.locator('.app-user-name')).toBeVisible();
  await page.locator('.app-logout-btn').click();      // real form post, carries the antiforgery token
  await waitForApp(page);

  await expect(page.locator('.app-user-name')).toHaveCount(0);
  await expect(page.locator('#login')).toBeVisible();
  await expect(page.locator('.app-nav-menu .ant-menu-item, .app-nav-menu .ant-menu-submenu')).toHaveCount(1);
});

// ── per-role gating ──────────────────────────────────────────────────────────────────────────────
const ROLE_PAGES = [
  ['admin',    'Admin'],
  ['editor',   'Editor'],
  ['viewer',   'Viewer'],
  ['catalogo', 'Catalogo'],
];

for (const [role, level] of ROLE_PAGES) {
  test(`${level} sees exactly the menu groups its level allows`, async ({ browser }, testInfo) => {
    const { storageStateFor } = await import('../support/env.mjs');
    const context = await browser.newContext({ storageState: storageStateFor(role) });
    const page = await context.newPage();
    try {
      await page.goto(BASE, { waitUntil: 'domcontentloaded' });
      await waitForApp(page);

      const allowed = EXPECTED_ACCESS[level].modules;
      const adminArea = allowed.includes('empleados');

      // Administración appears only for Admin.
      await expect(page.locator('.app-nav-menu [data-submenu-key]', { hasText: 'Administración' }))
        .toHaveCount(adminArea ? 1 : 0);

      // Catálogo-only sees a single entry; everyone else sees Catálogo + their groups.
      const entries = page.locator('.app-nav-menu .ant-menu-item, .app-nav-menu .ant-menu-submenu');
      await expect(entries).toHaveCount(level === 'Catalogo' ? 1 : (adminArea ? 5 : 4));

      // Export follows AccessPolicy.CanExport: everyone but Catálogo.
      await expect(page.locator('#global-export')).toHaveCount(EXPECTED_ACCESS[level].export ? 1 : 0);
    } finally {
      await context.close();
    }
  });
}

test('Viewer can read and export but has no create, edit or delete', async ({ viewerPage: page }) => {
  const materiales = list(page, 'materiales');
  await materiales.open();

  // Only Catálogo passes OnView to BaseTable, so no Ver button exists here for ANY role — a Viewer
  // is left with the table columns and nothing else. See the note below.
  expect(await materiales.availableActions()).toEqual(['refresh', 'export']);
  await expect(materiales.row(NAME.material.sosa)).toBeVisible();
});

// Capability gap, asserted so it is visible rather than merely known: on the six CRUD modules a
// Viewer has no read path into a record at all. Agregar/Actualizar/Borrar are hidden by
// AccessPolicy, and those lists never wire OnView, so suppliers, tags, ingredients and discount
// tiers are unreachable for a read-only user. Giving those lists a Ver button (BaseTable already
// supports it, and ListToolbar does not gate `view` behind any Can* flag) would close it.
test('a Viewer has no way to open a record on the CRUD modules', async ({ viewerPage: page }) => {
  for (const key of ['materiales', 'empaques', 'formulas', 'productos', 'presentaciones', 'proveedores']) {
    const page_ = list(page, key);
    await page_.open();
    const actions = await page_.availableActions();
    expect(actions, `${key} should offer no way in for a Viewer`).not.toContain('view');
    expect(actions).not.toContain('edit');
  }
});

test('Editor can write everywhere except Administración', async ({ editorPage: page }) => {
  const materiales = list(page, 'materiales');
  await materiales.open();
  expect(await materiales.availableActions()).toEqual(
    expect.arrayContaining(['add', 'edit', 'delete', 'refresh', 'export']),
  );

  // Administración is not reachable, by menu or by URL.
  await expect(page.locator('.app-nav-menu [data-submenu-key]', { hasText: 'Administración' })).toHaveCount(0);
  await page.goto(`${BASE}/empleados`, { waitUntil: 'domcontentloaded' });
  await waitForApp(page);
  await expect(page.getByRole('heading', { name: 'Catálogo', exact: true })).toBeVisible();
});

test('Catálogo level is confined to Catálogo even by URL', async ({ catalogoPage: page }) => {
  for (const key of ['materiales', 'productos', 'empleados', 'formulas']) {
    await page.goto(`${BASE}/${key}`, { waitUntil: 'domcontentloaded' });
    await waitForApp(page);
    await expect(page.getByRole('heading', { name: 'Catálogo', exact: true })).toBeVisible();
    await expect(page.getByRole('heading', { name: MODULES[key].label, exact: true })).toHaveCount(0);
  }
});

// ── server-side enforcement ──────────────────────────────────────────────────────────────────────
test.describe('export endpoint authorization', () => {
  test('rejects an anonymous request', async ({ request }) => {
    // ExportController is [Authorize]; unauthenticated /api/* gets 401 rather than an HTML redirect.
    expect((await request.get(`${BASE}/api/export/all`)).status()).toBe(401);
  });

  test('allows a Viewer, whose level does permit export', async ({ browser }) => {
    const { storageStateFor } = await import('../support/env.mjs');
    const context = await browser.newContext({ storageState: storageStateFor('viewer') });
    try {
      expect((await context.request.get(`${BASE}/api/export/all`)).status()).toBe(200);
    } finally {
      await context.close();
    }
  });

  // ExportController enforces CanExport in OnActionExecuting. Without it a Catálogo-level account —
  // which cannot even see the export button — could still GET the route and download the whole
  // workbook, because [Authorize] only proves the caller is signed in.
  test('refuses a Catálogo-level account, which cannot export', async ({ browser }) => {
    const { storageStateFor } = await import('../support/env.mjs');
    const context = await browser.newContext({ storageState: storageStateFor('catalogo') });
    try {
      expect((await context.request.get(`${BASE}/api/export/all`)).status()).toBe(403);
    } finally {
      await context.close();
    }
  });
});
