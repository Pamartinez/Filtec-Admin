// One continuous session, no resets: an Editor prices a new product from raw material to sale price.
//
// The module specs each verify one screen in isolation. This walks the whole cost chain the way a
// person actually does — material → fórmula → empaque → presentación → discount tier → export — with
// every step depending on the one before it. That is where the cross-module failures live: a value
// that survives its own modal but not the hand-off to the next module, or a dropdown that never
// noticed the thing created two steps earlier.
//
// Editor, not Admin, because this is the role that would really do it, and it also proves the whole
// chain is reachable without Administración.
import { test, expect, list, NAME, fields, readTable } from '../../support/fixtures.mjs';
import { TAB } from '../../support/ui/modules.mjs';

const money = s => Number(String(s).replace(/[^\d,.-]/g, '').replace(/\./g, '').replace(',', '.'));
const ceil = (v, places) => Math.ceil(v * 10 ** places) / 10 ** places;

const stat = (modal, label) => modal.root
  .locator('.price-stat')
  .filter({ has: modal.page.locator('.price-stat-label', { hasText: new RegExp(`^\\s*${label}\\s*$`) }) })
  .first()
  .locator('.price-stat-value');

// A journey is inherently long: eight steps across four modules, each one a real modal round-trip.
// The 120s global timeout is sized for single-screen tests, so raise it here rather than trimming the
// journey into something that no longer crosses module boundaries.
test.describe.configure({ timeout: 6 * 60_000 });

test('an Editor prices a new presentación from scratch, then exports it', async ({ editorPage: page }) => {
  const MATERIAL = 'QA Journey Glicerina';
  const FORMULA  = 'QA Journey Jabón Líquido';
  const EMPAQUE  = 'QA Journey Botella 1 L';
  const PRES     = 'QA Journey Jabón 1 L';
  const TAG      = 'QA Journey';

  // Everything is Volume/L so the fórmula can actually be costed into the empaque.
  const VOLUME_TIPO = 'Liquidos';

  const materiales = list(page, 'materiales');
  const formulas   = list(page, 'formulas');
  const empaques   = list(page, 'empaques');
  const presentaciones = list(page, 'presentaciones');

  // ── 1. The raw material: 20 L costing ₡12.000, so ₡600 per litre ───────────────────────────────
  await materiales.open();
  const mat = await materiales.new(/Agregar Material/i);
  await mat.text('Nombre', MATERIAL);
  await mat.select('Tipo', VOLUME_TIPO);
  await mat.number('Cantidad', 20);
  await mat.number('Precio', 12000);
  const matProv = await mat.tab(TAB.proveedores);
  await fields.linkSupplier(matProv, NAME.supplier.quimicos);
  const matTags = await mat.tab(TAB.searchTags);
  await fields.addTag(matTags, TAG);
  await mat.saveAndAnswer(false);
  await expect(materiales.row(MATERIAL)).toBeVisible();

  // ── 2. A fórmula that draws 10 L of it into a 100 L batch → batch cost ₡6.000 ──────────────────
  await formulas.open();
  const form = await formulas.new(/Agregar Fórmula/i);
  await form.text('Nombre', FORMULA);
  await form.number('Cantidad:', 100);
  await form.select('Tipo:', VOLUME_TIPO);

  await form.tab(TAB.materiales);
  await form.root.locator('#Ingrediente-list-add').click();
  const ing = page.locator('.ant-modal-wrap:visible').filter({
    has: page.locator('.ant-modal-title', { hasText: /Agregar Ingrediente/i }),
  }).first();
  await expect(ing).toBeVisible();
  await fields.chooseSelect(ing, 'Material', MATERIAL);
  await fields.fillNumber(ing, 'Cantidad', 10);
  await page.locator('#Ingrediente-modal-save').click();
  await expect(ing.locator('.ant-select-selection-item').first()).toBeHidden({ timeout: 10_000 });
  await page.locator('#Ingrediente-modal-cancel').click();
  await expect(ing).toBeHidden({ timeout: 10_000 });

  await form.saveAndAnswer(false);
  await expect(formulas.row(FORMULA)).toBeVisible();

  // 10 L at ₡600/L — the ingredient price is the material's unit price, not its total.
  const batchCost = money(await formulas.cell(FORMULA, 'Costo'));
  expect(batchCost).toBeCloseTo(6000, 0);

  // ── 3. An empaque to put it in: 1 L bottle at ₡450 ────────────────────────────────────────────
  await empaques.open();
  const emp = await empaques.new(/Agregar Empaque/i);
  await emp.text('Nombre', EMPAQUE);
  await emp.select('Tipo', VOLUME_TIPO);
  await emp.number('Capacidad', 1);
  await emp.number('Precio', 450);
  const empProv = await emp.tab(TAB.proveedores);
  await fields.linkSupplier(empProv, NAME.supplier.envases);
  await emp.saveAndAnswer(false);
  await expect(empaques.row(EMPAQUE)).toBeVisible();

  // ── 4. Combine them. Both were created after the Presentaciones pane could have mounted, so this
  //      also exercises the dropdown reload on open. ───────────────────────────────────────────────
  await presentaciones.open();
  const pres = await presentaciones.new(/Agregar Presentación/i);
  await pres.text('Nombre', PRES);
  await pres.select('Fórmula', FORMULA);
  await pres.select('Empaque', EMPAQUE);

  // 1 L drawn from a 100 L batch costing ₡6.000 → ₡60, plus the ₡450 bottle.
  await expect(async () => {
    expect(money(await stat(pres, 'Costo Fórmula').innerText())).toBeCloseTo(60, 0);
    expect(money(await stat(pres, 'Costo Empaque').innerText())).toBeCloseTo(450, 0);
  }).toPass({ timeout: 15_000 });

  // 40 % margin on ₡510, then 13 % tax.
  await pres.number('Ganancia', 40);
  await pres.number('Impuesto (%)', 13);
  await pres.number('Redondeo', 2);

  const expectedSale = ceil(510 * 1.4 * 1.13, 2);
  await expect(async () => {
    expect(money(await stat(pres, 'Precio Venta').innerText())).toBeCloseTo(expectedSale, 0);
  }).toPass({ timeout: 15_000 });

  // ── 5. A volume discount, priced off SalePrice (a Presentación's base, unlike a Producto's) ────
  await pres.tab(TAB.descuentos);
  await pres.root.locator('#Discount-list-add').click();
  const tier = page.locator('.ant-modal-wrap:visible').filter({
    has: page.locator('.ant-modal-title', { hasText: /Agregar Descuento/i }),
  }).first();
  await expect(tier).toBeVisible();
  await fields.fillNumber(tier, 'Desde', 12);
  await fields.fillNumber(tier, 'Hasta', 48);
  await fields.fillNumber(tier, '% Descuento', 15);
  await page.locator('#Discount-modal-save').click();
  const tierNo = page.locator('#Discount-modal-no');
  await expect(tierNo).toBeVisible({ timeout: 10_000 });
  await tierNo.click();

  await pres.saveAndAnswer(false);
  await expect(presentaciones.row(PRES)).toBeVisible();

  // ── 6. What the list shows is what was computed, and it survives a round-trip to storage ───────
  await presentaciones.refresh();
  expect(await presentaciones.cell(PRES, 'Fórmula')).toBe(FORMULA);
  expect(await presentaciones.cell(PRES, 'Empaque')).toContain(EMPAQUE);
  expect(money(await presentaciones.cell(PRES, 'Costo Total'))).toBeCloseTo(510, 0);
  expect(money(await presentaciones.cell(PRES, 'Precio Venta'))).toBeCloseTo(expectedSale, 0);

  // Prices are computed, never stored — the row on disk carries only the inputs.
  const stored = (await readTable('presentaciones')).find(p => p.Name === PRES);
  expect(stored).toBeTruthy();
  expect(stored).not.toHaveProperty('SalePrice');
  expect(stored.Discounts).toHaveLength(1);
  expect(stored.Discounts[0].Discount).toBeCloseTo(0.15, 5);

  // ── 7. Export, and confirm the new presentación is really in the workbook ──────────────────────
  const download = await presentaciones.export();
  const { readFileSync } = await import('node:fs');
  const XLSX = await import('xlsx');
  const book = XLSX.read(readFileSync(await download.path()), { type: 'buffer' });
  const all = book.SheetNames
    .flatMap(n => XLSX.utils.sheet_to_json(book.Sheets[n], { header: 1 }))
    .flat()
    .map(c => String(c ?? ''))
    .join(' | ');
  expect(all).toContain(PRES);

  // ── 8. Tidy up, youngest first — a fórmula in use by a presentación cannot be deleted ──────────
  await presentaciones.delete(PRES);
  await empaques.open();
  await empaques.delete(EMPAQUE);
  await formulas.open();
  await formulas.delete(FORMULA);
  await materiales.open();
  await materiales.delete(MATERIAL);

  const tags = list(page, 'etiquetas');
  await tags.open();
  if (await tags.rows().filter({ hasText: TAG }).count()) await tags.delete(TAG);
});
