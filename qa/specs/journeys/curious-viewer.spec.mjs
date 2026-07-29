// One continuous session: a Viewer looks around the whole app and finds nothing they can break.
//
// security.spec.mjs checks the gating one module at a time. This does it as a single browse, because
// the interesting failures are stateful: a pane visited earlier leaving a modal or a selected row
// behind, a toolbar that re-enables after a tag filter, or Ver working on one module and not another.
// The service layer refuses an unauthorised write too, but the UI is what a person actually meets, so
// it deserves to be walked rather than sampled — a stray affordance is a bug even when the write behind
// it would be refused.
import { test, expect, list, NAME, BASE } from '../../support/fixtures.mjs';
import { MODULES } from '../../support/ui/modules.mjs';

test.describe.configure({ timeout: 6 * 60_000 });

/** The six CRUD modules a Viewer may read. */
const READABLE = ['materiales', 'empaques', 'formulas', 'productos', 'presentaciones', 'proveedores'];

test('a Viewer browses everything permitted and can change none of it', async ({ viewerPage: page }) => {
  // ── 1. Catálogo is the landing module, and it is Ver-only for everyone ─────────────────────────
  const catalogo = list(page, 'catalogo');
  await catalogo.open();
  expect(await catalogo.availableActions()).toEqual(['view', 'refresh']);

  // Ver opens a read-only detail modal whose only exit is Cerrar or the ×.
  const detail = await catalogo.view(NAME.product.guantes);
  await expect(detail.heading()).toBeVisible();
  await expect(page.locator('#Catalogo-modal-save')).toHaveCount(0);
  await detail.close();

  // ── 2. Every CRUD module: readable, exportable, otherwise inert ────────────────────────────────
  for (const key of READABLE) {
    const module = list(page, key);
    await module.open();

    expect(await module.availableActions(), `${key} offers the wrong actions to a Viewer`)
      .toEqual(['refresh', 'export']);

    // Rows are really there — read-only is not the same as empty.
    await expect(module.rows().first()).toBeVisible();

    // Selecting a row must not conjure an edit affordance, and double-click must not open one.
    const first = (await module.column('Nombre'))[0];
    await module.select(first);
    expect(await module.isSelected(first)).toBe(true);
    await expect(page.locator(`#${MODULES[key].tableId}-list-edit`)).toHaveCount(0);
    await expect(page.locator(`#${MODULES[key].tableId}-list-delete`)).toHaveCount(0);

    await module.row(first).dblclick();
    await expect(page.locator('.ant-modal-wrap:visible')).toHaveCount(0);
  }

  // ── 3. The tag filter is a read operation, so it works — and does not re-enable anything ───────
  const materiales = list(page, 'materiales');
  await materiales.open();
  await materiales.filterByTags(NAME.tag.limpieza);
  await expect(materiales.row(NAME.material.cloro)).toBeVisible();
  expect(await materiales.availableActions()).toEqual(['refresh', 'export']);
  await materiales.clearTagFilter();

  // ── 4. Export is genuinely allowed at this level, both through the UI … ────────────────────────
  const download = await materiales.export();
  expect(download.suggestedFilename()).toMatch(/Materiales\.xlsx$/i);

  // … and through the endpoint, which enforces AccessPolicy.CanExport server-side rather than
  // trusting the hidden button.
  const res = await page.request.get(`${BASE}/api/export/materials`);
  expect(res.status()).toBe(200);

  // ── 5. Administración does not exist for this role, by menu or by URL ─────────────────────────
  for (const key of ['empleados', 'ausencias']) {
    await expect(page.locator(`[data-submenu-key="${key}"]`)).toHaveCount(0);

    await page.goto(`${BASE}/${key}`);
    // MainLayout.ApplyUrl runs CanAccessModule and falls back to Catálogo.
    await expect(list(page, 'catalogo').heading()).toBeVisible({ timeout: 15_000 });
  }

  // ── 6. And the global export in the header is still there, because Viewers may export ─────────
  await expect(page.locator('#global-export')).toBeVisible();
});
