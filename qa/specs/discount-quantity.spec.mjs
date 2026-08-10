// The quantity preview on the Descuento por volumen tab.
//
// `FormulaHelper.ResolveForQuantity` decides which tier an order of N items falls in. It is unit-tested
// in `DiscountResolverTests`; what those tests cannot reach is the wiring — that the typed quantity gets
// there, that the price shown is the tier's and not the undiscounted one, and that a quantity below every
// tier says so instead of showing ₡0.
//
// The preview lives in `DiscountTable`, which both ProductoModal and PresentacionModal embed, so this
// exercises one component through two hosts.
import { test, expect, list, NAME, fields } from '../support/fixtures.mjs';
import { TAB } from '../support/ui/modules.mjs';

const money = s => Number(String(s).replace(/[^\d,.-]/g, '').replace(/\./g, '').replace(',', '.'));

const preview = pane => ({
  price: pane.locator('.price-stat').filter({ hasText: /Precio por unidad/i }).locator('.price-stat-value'),
  note:  pane.locator('.discount-preview-note'),
});

test('a quantity resolves to its tier price on a Producto', async ({ adminPage: page }) => {
  const productos = list(page, 'productos');
  await productos.open();

  // Guantes carries 1–10 at 0 %, 11–50 at 5 %, 51+ at 10 %.
  const modal = await productos.edit(NAME.product.guantes, /Actualizar Producto/i);
  const pane = await modal.tab(TAB.descuentos);
  const { price, note } = preview(pane);

  // Nothing typed yet: "—", not ₡0. A zero would read as free.
  await expect(price).toHaveText('—');
  await expect(note).toContainText(/indique una cantidad/i);

  // 30 lands in the middle tier.
  await fields.fillNumber(pane, 'Cantidad', 30);
  await expect(note).toContainText(/tramo 11 a 50/i);
  await expect(note).toContainText(/5/);

  const midTierPrice = money(await price.innerText());
  expect(midTierPrice).toBeGreaterThan(0);

  // 100 lands in the open-ended top tier, which is cheaper per unit.
  await fields.fillNumber(pane, 'Cantidad', 100);
  await expect(note).toContainText(/tramo 51 en adelante/i);
  expect(money(await price.innerText())).toBeLessThan(midTierPrice);

  await modal.cancel();
});

test('a quantity below every tier falls back to the undiscounted price', async ({ adminPage: page }) => {
  const presentaciones = list(page, 'presentaciones');
  await presentaciones.open();

  // Built on the tier-less Presentación rather than by editing a seeded tier: raising an existing tier's
  // floor collides with the next one, and DiscountTable refuses overlapping ranges.
  const modal = await presentaciones.edit(NAME.presentacion.mixta, /Actualizar Presentación/i);
  const pane = await modal.tab(TAB.descuentos);
  const { price, note } = preview(pane);

  // One open-ended tier starting at 200, so anything under 200 is covered by nothing.
  await pane.page().locator('#Discount-list-add').click();
  const tier = page.locator('.ant-modal-wrap:visible').filter({
    has: page.locator('.ant-modal-title', { hasText: /Agregar Descuento/i }),
  }).first();
  await expect(tier).toBeVisible();
  await fields.fillNumber(tier, 'Desde', 200);
  await fields.setCheckbox(tier, 'Tiene límite superior', false);
  await fields.fillNumber(tier, '% Descuento', 15);
  await page.locator('#Discount-modal-save').click();
  // No upper limit means DiscountTable closes the dialog instead of offering another.
  await expect(tier).toBeHidden({ timeout: 10_000 });

  await expect(pane.locator('tr.ant-table-row')).toHaveCount(1);

  // 5 falls below the only tier.
  await fields.fillNumber(pane, 'Cantidad', 5);
  await expect(note).toContainText(/ning[úu]n tramo cubre/i);
  expect(money(await price.innerText())).toBeGreaterThan(0);

  // 250 is inside it, and must be cheaper than the undiscounted price above.
  const undiscounted = money(await price.innerText());
  await fields.fillNumber(pane, 'Cantidad', 250);
  await expect(note).toContainText(/tramo 200 en adelante/i);
  expect(money(await price.innerText())).toBeLessThan(undiscounted);

  // Abandoned, so the record stays tier-less for every other spec.
  await modal.cancel();
});

test('the same preview works on a Presentación, and a tier-less record says so', async ({ adminPage: page }) => {
  const presentaciones = list(page, 'presentaciones');
  await presentaciones.open();

  // Presentación Heredada Mixta has no tiers.
  const modal = await presentaciones.edit(NAME.presentacion.mixta, /Actualizar Presentación/i);
  const pane = await modal.tab(TAB.descuentos);
  const { note } = preview(pane);

  await expect(pane.locator('tr.ant-table-row')).toHaveCount(0);
  await expect(note).toContainText(/sin tramos/i);

  await modal.cancel();
});

test('typing a preview quantity is not treated as an unsaved change', async ({ adminPage: page }) => {
  const productos = list(page, 'productos');
  await productos.open();

  // The preview is read-only output. If _previewQuantity leaked into DirtyState, Cancelar would ask to
  // discard changes that were never made — which is the failure mode the guard exists to avoid.
  const modal = await productos.edit(NAME.product.guantes, /Actualizar Producto/i);
  const pane = await modal.tab(TAB.descuentos);

  await fields.fillNumber(pane, 'Cantidad', 42);

  await modal.cancelButton().click();
  await expect(page.locator('#Productos-modal-discard-confirm')).toBeHidden();
  await expect(modal.root).toBeHidden({ timeout: 10_000 });
});
