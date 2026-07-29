// Adaptive UI — the layout at the widths this app actually targets.
//
// doc/29-adaptive-ui.md sets the scope: 1280px is the supported minimum, 1440px the design target,
// mobile explicitly out of scope. So these are the only two widths asserted, plus a resize from the
// 1920px default, which is where a layout that was only ever measured on load tends to break.
//
// The role fixtures build their own context without a viewport, so they inherit the config's
// 1920x1080 — test.use({ viewport }) would not reach them. Each test sets its own size instead.
import { test, expect, list } from '../support/fixtures.mjs';

const SIZES = [
  { label: '1280px', width: 1280, height: 800 },
  { label: '1440px', width: 1440, height: 900 },
];

/** Horizontal overflow of the document — the single clearest sign a layout has broken. */
const hasBodyHScroll = page => page.evaluate(() =>
  document.documentElement.scrollWidth > document.documentElement.clientWidth + 1);

/** Distinct y positions of a set of elements, rounded — one entry means "all on one row". */
async function rowCount(locator) {
  const boxes = await locator.evaluateAll(els =>
    els.filter(e => e.offsetParent !== null).map(e => Math.round(e.getBoundingClientRect().y / 8)));
  return new Set(boxes).size;
}

for (const size of SIZES) {
  test.describe(`at ${size.label}`, () => {
    test('no list module overflows the viewport horizontally', async ({ adminPage: page }) => {
      await page.setViewportSize(size);

      for (const key of ['materiales', 'empaques', 'productos', 'presentaciones', 'proveedores', 'empleados']) {
        const module = list(page, key);
        await module.open();
        expect(await hasBodyHScroll(page), `${key} overflows at ${size.label}`).toBe(false);
      }
    });

    test('the toolbar buttons stay on one row and the tag filter sits above them', async ({ adminPage: page }) => {
      await page.setViewportSize(size);
      const materiales = list(page, 'materiales');
      await materiales.open();

      // Scoped to .list-toolbar-crud, not .list-toolbar: the latter also holds the filter row and
      // its Buscar button, which is *supposed* to be on a line of its own.
      // Materiales has the widest CRUD row: Agregar, Actualizar, Borrar, Refrescar, Exportar and the
      // "Fórmulas" extra button.
      const buttons = materiales.pane.locator('.list-toolbar-crud .ant-btn');
      expect(await buttons.count()).toBeGreaterThan(5);
      expect(await rowCount(buttons)).toBe(1);

      // The filter row must sit clear of the CRUD row, not overlap it.
      const filter = materiales.pane.locator('.list-toolbar-filter').first();
      const filterBox = await filter.boundingBox();
      const crudBox = await materiales.pane.locator('.list-toolbar-crud').first().boundingBox();
      expect(filterBox.y + filterBox.height).toBeLessThanOrEqual(crudBox.y + 1);
    });

    test('the pinned Nombre column survives a horizontal table scroll', async ({ adminPage: page }) => {
      await page.setViewportSize(size);
      const empleados = list(page, 'empleados');
      await empleados.open();          // 12 columns — the widest list, so it really does scroll

      const body = empleados.pane.locator('.ant-table-body').first();
      const scrollable = await body.evaluate(el => el.scrollWidth > el.clientWidth + 1);
      test.skip(!scrollable, 'table already fits, nothing to scroll');

      await body.evaluate(el => { el.scrollLeft = el.scrollWidth; });

      // Fixed="left" keeps Nombre against the table's left edge rather than scrolling away.
      const cell = empleados.pane.locator('.ant-table-body .ant-table-cell-fix-left').first();
      await expect(cell).toBeVisible();
      const cellBox = await cell.boundingBox();
      const bodyBox = await body.boundingBox();
      expect(cellBox.x).toBeLessThan(bodyBox.x + 8);
    });

    test('the widest modals stay inside the viewport', async ({ adminPage: page }) => {
      await page.setViewportSize(size);

      // Fórmulas is Width=860 and Presentaciones 760 — the two that could exceed a narrow window.
      for (const [key, title] of [['formulas', /Agregar Fórmula/i], ['presentaciones', /Agregar Presentación/i]]) {
        const module = list(page, key);
        await module.open();
        const modal = await module.new(title);

        const box = await modal.root.locator('.ant-modal').first().boundingBox();
        expect(box.x, `${key} modal starts off-screen at ${size.label}`).toBeGreaterThanOrEqual(-1);
        expect(box.x + box.width, `${key} modal overflows at ${size.label}`)
          .toBeLessThanOrEqual(size.width + 1);
        expect(await hasBodyHScroll(page)).toBe(false);

        await modal.cancel();
      }
    });
  });
}

test.describe('resizing down from the default', () => {
  test('a list page reflows from 1920 to 1280 without a scrollbar', async ({ adminPage: page }) => {
    const materiales = list(page, 'materiales');
    await materiales.open();
    expect(await hasBodyHScroll(page)).toBe(false);

    // BaseTable measures its own height in JS and a ResizeObserver drives recalculation outside
    // modals, so a resize is a real code path rather than pure CSS.
    await page.setViewportSize({ width: 1280, height: 800 });
    await materiales.expectLoaded();

    expect(await hasBodyHScroll(page)).toBe(false);
    await expect(materiales.rows().first()).toBeVisible();
  });

  test('an open modal stays centred and in view when the window narrows', async ({ adminPage: page }) => {
    const formulas = list(page, 'formulas');
    await formulas.open();
    const modal = await formulas.new(/Agregar Fórmula/i);

    await page.setViewportSize({ width: 1280, height: 800 });

    const dialog = modal.root.locator('.ant-modal').first();
    await expect(dialog).toBeVisible();
    await expect(async () => {
      const box = await dialog.boundingBox();
      expect(box.x).toBeGreaterThanOrEqual(-1);
      expect(box.x + box.width).toBeLessThanOrEqual(1281);
      // Centred: the gaps either side match within a few pixels.
      expect(Math.abs(box.x - (1280 - box.x - box.width))).toBeLessThan(8);
    }).toPass({ timeout: 10_000 });

    await modal.cancel();
  });
});
