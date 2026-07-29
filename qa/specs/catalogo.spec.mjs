// Catálogo — the app's default landing module, and until now the only one with zero coverage.
//
// The old suite could not even reach it: `helpers.mjs`'s nav map had no entry for it. It is also the
// one read-only module (Ver + Refrescar only, no OnNew/OnEdit/OnDelete/OnExport) and the one place a
// Producto and a Presentación are shown side by side, unified by CatalogoService into CatalogItem.
import { test, expect, list, NAME } from '../support/fixtures.mjs';

test.describe('the list', () => {
  test('is where the app lands, with its own columns', async ({ adminPage: page }) => {
    const catalogo = list(page, 'catalogo');
    await catalogo.expectLoaded();          // already active — no navigation needed

    expect(await catalogo.headers()).toEqual([
      'Tipo', 'Nombre', 'Precio Com.', 'Precio Venta', 'Descuentos',
    ]);
  });

  test('offers only Ver and Refrescar', async ({ adminPage: page }) => {
    const catalogo = list(page, 'catalogo');
    await catalogo.expectLoaded();
    // Even an Admin gets no write actions here: the list never wires them.
    expect(await catalogo.availableActions()).toEqual(['view', 'refresh']);
  });

  test('lists both Productos and Presentaciones, tagged by Tipo', async ({ adminPage: page }) => {
    const catalogo = list(page, 'catalogo');
    await catalogo.expectLoaded();

    await expect(catalogo.row(NAME.product.guantes)).toBeVisible();
    await expect(catalogo.row(NAME.presentacion.desengrasante20)).toBeVisible();

    expect(await catalogo.cell(NAME.product.guantes, 'Tipo')).toBe('Producto');
    // Note the accent: CatalogoService discriminates on the literal string "Presentación".
    expect(await catalogo.cell(NAME.presentacion.desengrasante20, 'Tipo')).toBe('Presentación');
  });

  test('Descuentos counts the tiers, showing 0 rather than a dash', async ({ adminPage: page }) => {
    const catalogo = list(page, 'catalogo');
    await catalogo.expectLoaded();

    // Guantes has three tiers; Producto Sin Descuentos has none. A count of zero is a real number,
    // not missing data, so it must not render as "—".
    expect(await catalogo.cell(NAME.product.guantes, 'Descuentos')).toBe('3');
    expect(await catalogo.cell(NAME.product.sinDescuento, 'Descuentos')).toBe('0');
  });

  test('prices are populated for both kinds of entry', async ({ adminPage: page }) => {
    const catalogo = list(page, 'catalogo');
    await catalogo.expectLoaded();

    for (const name of [NAME.product.guantes, NAME.presentacion.desengrasante20]) {
      expect(await catalogo.cell(name, 'Precio Venta')).toMatch(/\d/);
      expect(await catalogo.cell(name, 'Precio Com.')).toMatch(/\d/);
    }
  });
});

test.describe('the detail modal', () => {
  test('shows a Producto with its unit and supplier count', async ({ adminPage: page }) => {
    const catalogo = list(page, 'catalogo');
    await catalogo.expectLoaded();

    const modal = await catalogo.view(NAME.product.guantes, /Detalle del catálogo/i);
    await expect(modal.root.locator('.cd-name')).toHaveText(NAME.product.guantes);
    await expect(modal.root.locator('.cd-tag')).toHaveText('Producto');

    // Producto branch: Unidad + Proveedores, and "Precio de compra" as the second stat.
    await expect(modal.root.getByText('Unidad', { exact: true })).toBeVisible();
    await expect(modal.root.getByText('Proveedores', { exact: true })).toBeVisible();
    await expect(modal.root.getByText('Precio de compra', { exact: true })).toBeVisible();

    await modal.close();
  });

  test('shows a Presentación with its formula, packing and split costs', async ({ adminPage: page }) => {
    const catalogo = list(page, 'catalogo');
    await catalogo.expectLoaded();

    const modal = await catalogo.view(NAME.presentacion.desengrasante20, /Detalle del catálogo/i);
    await expect(modal.root.locator('.cd-name')).toHaveText(NAME.presentacion.desengrasante20);
    await expect(modal.root.locator('.cd-tag')).toHaveText('Presentación');

    // Presentación branch: the cost is broken into formula + packing, and there is no "Unidad" row.
    await expect(modal.root.getByText('Fórmula', { exact: true })).toBeVisible();
    await expect(modal.root.getByText('Empaque', { exact: true })).toBeVisible();
    await expect(modal.root.getByText('Costo fórmula', { exact: true })).toBeVisible();
    await expect(modal.root.getByText('Costo empaque', { exact: true })).toBeVisible();
    await expect(modal.root.getByText('Costo total', { exact: true })).toBeVisible();

    // The linked names actually resolved, rather than falling back to the "—" placeholder.
    // Matched on the exact label span: a plain hasText:'Fórmula' also catches the "Costo fórmula" row.
    const rowValue = label => modal.root
      .locator('.cd-row')
      .filter({ has: page.locator('.cd-row-label', { hasText: new RegExp(`^\\s*${label}\\s*$`) }) })
      .first()
      .locator('.cd-row-value');

    await expect(rowValue('Fórmula')).toHaveText(NAME.formula.desengrasante);
    await expect(rowValue('Empaque')).toContainText(NAME.packing.bidon);

    await modal.close();
  });

  test('lists the discount tiers of a Producto that has them', async ({ adminPage: page }) => {
    const catalogo = list(page, 'catalogo');
    await catalogo.expectLoaded();

    const modal = await catalogo.view(NAME.product.guantes, /Detalle del catálogo/i);
    await expect(modal.root.locator('.cd-count')).toHaveText('3');
    await expect(modal.root.locator('.cd-disc-row')).toHaveCount(3);
    await modal.close();
  });

  test('opens on double-click as well as via Ver', async ({ adminPage: page }) => {
    const catalogo = list(page, 'catalogo');
    await catalogo.expectLoaded();

    // With no OnEdit wired, BaseTable's double-click handler falls back to OnView.
    const modal = await catalogo.editByDoubleClick(NAME.product.sinDescuento, /Detalle del catálogo/i);
    await expect(modal.root.locator('.cd-name')).toHaveText(NAME.product.sinDescuento);
    await modal.close();
  });

  test('is read-only: the only way out is Cerrar or the ×', async ({ adminPage: page }) => {
    const catalogo = list(page, 'catalogo');
    await catalogo.expectLoaded();

    const modal = await catalogo.view(NAME.product.guantes, /Detalle del catálogo/i);
    // ReadOnly modals render a single Cerrar button — no save, no cancel.
    await expect(modal.closeButton()).toBeVisible();
    await expect(modal.saveButton()).toHaveCount(0);
    await expect(modal.cancelButton()).toHaveCount(0);
    // And no inputs at all.
    await expect(modal.root.locator('input')).toHaveCount(0);

    await modal.dismiss();                  // the × in the corner
  });
});

test('filtering by tag narrows the catalogue', async ({ adminPage: page }) => {
  const catalogo = list(page, 'catalogo');
  await catalogo.expectLoaded();
  const total = await catalogo.rows().count();

  // "Industrial" is on Guantes and on Desengrasante 20 L, but not on Producto Sin Descuentos.
  await catalogo.filterByTags(NAME.tag.industrial);
  await expect(catalogo.rows().filter({ hasText: NAME.product.sinDescuento })).toHaveCount(0);
  expect(await catalogo.rows().count()).toBeLessThan(total);

  await catalogo.refresh();
  expect(await catalogo.rows().count()).toBeLessThan(total);   // Refrescar keeps the filter
});
