// Productos — the price math, end to end through the UI.
//
// This is where FormulaHelper.SetCalculatePrices is actually observable: margin, then tax, then a
// ceiling-rounding at every step (RoundingHelper always rounds UP — a deliberate business rule), and
// UnitPrice ceilinged twice, once on the total and again after dividing by Amount.
//
// It also carries the coverage that only existed in the orphaned root qa-run.mjs: the
// Porcentaje/Neto toggle and the percent-vs-fraction round trip.
import { test, expect, list, NAME, ID, readTable, fields } from '../support/fixtures.mjs';
import { TAB } from '../support/ui/modules.mjs';

/** Read a read-only PriceStat tile by its label. */
const stat = (modal, label) => modal.root
  .locator('.price-stat')
  .filter({ has: modal.page.locator('.price-stat-label', { hasText: new RegExp(`^\\s*${label}\\s*$`) }) })
  .first()
  .locator('.price-stat-value');

const money = s => Number(String(s).replace(/[^\d,.-]/g, '').replace(/\./g, '').replace(',', '.'));
const ceil = (v, places) => Math.ceil(v * 10 ** places) / 10 ** places;

/** The DiscountTable dialog. Its ids are shared with PresentacionModal, so scope by title. */
const tierModal = (page, title) => page.locator('.ant-modal-wrap:visible').filter({
  has: page.locator('.ant-modal-title', { hasText: title }),
}).first();

/** Add one bounded tier and dismiss the "¿Desea agregar otro?" prompt. */
async function addTier(page, modal, { from, to, discount }) {
  await modal.root.locator('#Discount-list-add').click();
  const tier = tierModal(page, /Agregar Descuento/i);
  await expect(tier).toBeVisible();
  await fields.fillNumber(tier, 'Desde', from);
  await fields.fillNumber(tier, 'Hasta', to);
  await fields.fillNumber(tier, '% Descuento', discount);
  await page.locator('#Discount-modal-save').click();
  const no = page.locator('#Discount-modal-no');
  await expect(no).toBeVisible({ timeout: 10_000 });
  await no.click();
  await expect(tier).toBeHidden({ timeout: 10_000 });
}


test.describe('the list', () => {
  test('shows the expected columns and both seeded products', async ({ adminPage: page }) => {
    const productos = list(page, 'productos');
    await productos.open();

    expect(await productos.headers()).toEqual([
      'Nombre', 'Unidades', 'Cantidad', 'Precio Com.', 'Precio Venta', 'Proveedoras',
      'Creado', 'Actualización',
    ]);
    await expect(productos.row(NAME.product.guantes)).toBeVisible();
    await expect(productos.row(NAME.product.sinDescuento)).toBeVisible();
  });

  test('Precio Venta is the computed sale price, not the gross price', async ({ adminPage: page }) => {
    const productos = list(page, 'productos');
    await productos.open();

    // Guantes: 3500 gross, +25% margin, +13% tax.
    const gross = money(await productos.cell(NAME.product.guantes, 'Precio Com.'));
    const sale = money(await productos.cell(NAME.product.guantes, 'Precio Venta'));
    expect(gross).toBe(3500);
    expect(sale).toBeGreaterThan(gross);
    expect(sale).toBeCloseTo(ceil(ceil(3500 * 1.25, 2) * 1.13, 2), 1);
  });

  test('Cantidad sorts by quantity now that it is bound to the property', async ({ adminPage: page }) => {
    const productos = list(page, 'productos');
    await productos.open();

    await productos.sortBy('Cantidad');
    const numbers = (await productos.column('Cantidad'))
      .map(v => Number(v.replace(/[^\d,.]/g, '').replace(/\./g, '').replace(',', '.')));
    expect(numbers).toEqual([...numbers].sort((a, b) => a - b));
  });
});

test.describe('the price math', () => {
  test('margin is applied before tax, and both are visible live in the modal', async ({ adminPage: page }) => {
    const productos = list(page, 'productos');
    await productos.open();

    const modal = await productos.edit(NAME.product.guantes);

    // 3500 * (1 + 0.25) = 4375, ceilinged; then * 1.13, ceilinged again.
    const expectedSale = ceil(ceil(3500 * 1.25, 2) * 1.13, 2);
    expect(money(await stat(modal, 'Precio de venta').innerText())).toBeCloseTo(expectedSale, 1);

    // UnitPrice divides the already-rounded sale price by Amount, then rounds up AGAIN.
    const expectedUnit = ceil(expectedSale / 100, 2);
    expect(money(await stat(modal, 'Precio unitario').innerText())).toBeCloseTo(expectedUnit, 1);

    await modal.cancel();
  });

  test('changing the gross price recalculates the sale price without saving', async ({ adminPage: page }) => {
    const productos = list(page, 'productos');
    await productos.open();

    const modal = await productos.edit(NAME.product.guantes);
    const before = money(await stat(modal, 'Precio de venta').innerText());

    await modal.number('Precio Bruto:', 7000);

    // Assert the formula against whatever the field actually holds, re-read on each attempt, rather
    // than against the 7000 we meant to type. The recalculation is what is under test; if the typed
    // value settles differently the maths must still hold, and a mid-typing render cannot produce a
    // false failure.
    await expect(async () => {
      const gross = money(await modal.value('Precio Bruto:'));
      expect(gross).toBeGreaterThan(3500);
      const sale = money(await stat(modal, 'Precio de venta').innerText());
      expect(sale).toBeCloseTo(ceil(ceil(gross * 1.25, 2) * 1.13, 2), 0);
      expect(sale).toBeGreaterThan(before);
    }).toPass({ timeout: 15_000 });

    await modal.cancel();
    // And nothing was persisted.
    expect(money(await productos.cell(NAME.product.guantes, 'Precio Com.'))).toBe(3500);
  });

  // Only the orphaned root qa-run.mjs ever covered this toggle.
  test('switching Ganancia between Porcentaje and Neto resets it and changes the maths', async ({ adminPage: page }) => {
    const productos = list(page, 'productos');
    await productos.open();

    const modal = await productos.edit(NAME.product.guantes);

    // Neto: the margin is added as currency rather than as a multiplier.
    await modal.radio('Neto');
    // ProductoModal clears Revenue on the switch, so the sale price falls back to gross + tax only.
    await expect(async () => {
      const sale = money(await stat(modal, 'Precio de venta').innerText());
      expect(sale).toBeCloseTo(ceil(3500 * 1.13, 2), 1);
    }).toPass({ timeout: 10_000 });

    // A flat 1000 colones of margin.
    await modal.number('Ganancia:', 1000);
    await expect(async () => {
      const sale = money(await stat(modal, 'Precio de venta').innerText());
      expect(sale).toBeCloseTo(ceil((3500 + 1000) * 1.13, 2), 1);
    }).toPass({ timeout: 10_000 });

    await modal.cancel();
  });

  test('Ganancia round-trips as a percentage on screen and a fraction in storage', async ({ adminPage: page }) => {
    const productos = list(page, 'productos');
    await productos.open();

    // Stored as 0.25; PercentageInput must show 25, not 0.25 and not 2500.
    const modal = await productos.edit(NAME.product.guantes);
    expect(money(await modal.value('Ganancia:'))).toBeCloseTo(25, 1);

    // Change it to 40 % and confirm 0.4 lands in storage.
    await modal.number('Ganancia:', 40);
    await modal.saveAndClose();

    const stored = (await readTable('productos')).find(p => p.Id === ID.product.guantes);
    expect(stored.Revenue).toBeCloseTo(0.4, 5);

    // Put it back.
    const undo = await productos.edit(NAME.product.guantes);
    await undo.number('Ganancia:', 25);
    await undo.saveAndClose();
    expect((await readTable('productos')).find(p => p.Id === ID.product.guantes).Revenue).toBeCloseTo(0.25, 5);
  });

  test('Impuesto is typed as a whole percent and stored as a fraction', async ({ adminPage: page }) => {
    const productos = list(page, 'productos');
    await productos.open();

    // Stored as 0.13, shown as 13.
    const modal = await productos.edit(NAME.product.guantes);
    expect(money(await modal.value('Impuesto (%):'))).toBe(13);
    await modal.cancel();

    const stored = (await readTable('productos')).find(p => p.Id === ID.product.guantes);
    expect(stored.Tax).toBeCloseTo(0.13, 5);
  });
});

test.describe('discount tiers', () => {
  test('the seeded tiers are listed with their computed prices', async ({ adminPage: page }) => {
    const productos = list(page, 'productos');
    await productos.open();

    const modal = await productos.edit(NAME.product.guantes);
    const pane = await modal.tab(TAB.descuentos);

    // Three tiers: 1-10 at 0 %, 11-50 at 5 %, 51+ at 10 %.
    await expect(pane.locator('tr.ant-table-row')).toHaveCount(3);
    // The open-ended tier renders its upper bound as ∞.
    await expect(pane.locator('tr.ant-table-row').last()).toContainText('∞');

    await modal.cancel();
  });

  test('a tier price is the unit price less the discount', async ({ adminPage: page }) => {
    const productos = list(page, 'productos');
    await productos.open();

    const modal = await productos.edit(NAME.product.guantes);
    const unit = money(await stat(modal, 'Precio unitario').innerText());

    const pane = await modal.tab(TAB.descuentos);
    const rows = pane.locator('tr.ant-table-row');

    // Discounts apply to UnitPrice for a Producto (they apply to SalePrice for a Presentación —
    // the two implementations of the same idea disagree, which is worth knowing).
    const tier5 = (await rows.nth(1).innerText()).split('\t');
    expect(money(tier5[tier5.length - 1])).toBeCloseTo(ceil(unit * 0.95, 2), 0);

    await modal.cancel();
  });

  test('a tier must end above where it starts', async ({ adminPage: page }) => {
    const productos = list(page, 'productos');
    await productos.open();

    const modal = await productos.edit(NAME.product.sinDescuento);
    await modal.tab(TAB.descuentos);

    await page.locator('#Discount-list-add').click();
    const tier = page.locator('.ant-modal-wrap').filter({
      has: page.locator('.ant-modal-title', { hasText: /Agregar Descuento/i }),
    }).first();
    await expect(tier).toBeVisible();

    // Desde 10, Hasta 5 — inverted.
    const { fillNumber } = await import('../support/ui/fields.mjs');
    await fillNumber(tier, 'Desde', 10);
    await fillNumber(tier, 'Hasta', 5);
    await page.locator('#Discount-modal-save').click();

    const notice = page.locator('.ant-notification-notice').first();
    await expect(notice).toBeVisible();
    await expect(notice).toContainText(/debe ser mayor/i);

    await page.locator('#Discount-modal-cancel').click();
    await modal.cancel();
  });

  // The auto-step machinery. "Aumento automático" is not decoration: answering Sí to
  // "¿Desea agregar otro?" runs Incrementar(Discounts.Last()), which pre-fills the whole next tier
  // from the previous one — nextFrom = (last.ToQuantity ?? last.FromQuantity) + 1,
  // Descuento = last.Discount + Incremento %, Hasta = nextFrom + Incremento Hasta.
  test('answering Sí pre-fills the next tier from the previous one', async ({ adminPage: page }) => {
    const productos = list(page, 'productos');
    await productos.open();

    const modal = await productos.edit(NAME.product.sinDescuento);
    await modal.tab(TAB.descuentos);

    await modal.root.locator('#Discount-list-add').click();
    const tier = tierModal(page, /Agregar Descuento/i);
    await expect(tier).toBeVisible();

    await fields.fillNumber(tier, 'Desde', 1);
    await fields.fillNumber(tier, 'Hasta', 5);
    await fields.fillNumber(tier, '% Descuento', 10);
    await page.locator('#Discount-modal-save').click();

    // Sí keeps it open with the next tier already filled in: 6, 6+10=16, 10%+1%=11%.
    const si = page.locator('#Discount-modal-si');
    await expect(si).toBeVisible({ timeout: 10_000 });
    await si.click();

    await expect(async () => {
      expect(money(await fields.formItem(tier, 'Desde').locator('input').first().inputValue())).toBe(6);
      expect(money(await fields.formItem(tier, 'Hasta').locator('input').first().inputValue())).toBe(16);
      expect(money(await fields.formItem(tier, '% Descuento').locator('input').first().inputValue()))
        .toBeCloseTo(11, 1);
    }).toPass({ timeout: 10_000 });

    await page.locator('#Discount-modal-cancel').click();
    await modal.cancel();
  });

  test('tiers are kept sorted by Desde, whatever order they are entered', async ({ adminPage: page }) => {
    const productos = list(page, 'productos');
    await productos.open();

    const modal = await productos.edit(NAME.product.sinDescuento);
    const pane = await modal.tab(TAB.descuentos);

    // Deliberately out of order: the high tier first.
    await addTier(page, modal, { from: 50, to: 80, discount: 20 });
    await addTier(page, modal, { from: 1, to: 10, discount: 5 });

    await expect(async () => {
      const desde = (await pane.locator('tr.ant-table-row').allInnerTexts())
        .map(t => Number(t.split('\t')[0].replace(/[^\d]/g, '')));
      expect(desde).toEqual([...desde].sort((a, b) => a - b));
      expect(desde[0]).toBe(1);
    }).toPass({ timeout: 10_000 });

    // Abandoned, so storage keeps the product tier-less for the rest of the suite.
    await modal.cancel();
    await productos.refresh();
    const reopened = await productos.edit(NAME.product.sinDescuento);
    const cleanPane = await reopened.tab(TAB.descuentos);
    await expect(cleanPane.locator('tr.ant-table-row')).toHaveCount(0);
    await reopened.cancel();
  });

  test('a tier with no upper limit closes the dialog instead of offering another', async ({ adminPage: page }) => {
    const productos = list(page, 'productos');
    await productos.open();

    const modal = await productos.edit(NAME.product.sinDescuento);
    await modal.tab(TAB.descuentos);

    await modal.root.locator('#Discount-list-add').click();
    const tier = tierModal(page, /Agregar Descuento/i);
    await expect(tier).toBeVisible();

    await fields.fillNumber(tier, 'Desde', 1);
    await fields.setCheckbox(tier, 'Tiene límite superior', false);
    await fields.fillNumber(tier, '% Descuento', 8);
    await page.locator('#Discount-modal-save').click();

    // An open-ended tier is the last one there can be, so there is nothing to add after it.
    // Hidden, not absent: SaveDiscountAsync calls Close() on the modal, but BaseModal has already
    // set _askAnother, so the Sí/No footer is still in the DOM behind the closed modal.
    await expect(tier).toBeHidden({ timeout: 10_000 });
    await expect(page.locator('#Discount-modal-si')).toBeHidden();

    await modal.cancel();
  });

  test('tier prices follow the unit price when Ganancia changes', async ({ adminPage: page }) => {
    const productos = list(page, 'productos');
    await productos.open();

    const modal = await productos.edit(NAME.product.guantes);
    const before = money(await stat(modal, 'Precio unitario').innerText());

    const pane = await modal.tab(TAB.descuentos);
    const tierPrice = async () => {
      const cells = (await pane.locator('tr.ant-table-row').nth(1).innerText()).split('\t');
      return money(cells[cells.length - 1]);
    };
    const priceBefore = await tierPrice();
    expect(priceBefore).toBeCloseTo(ceil(before * 0.95, 2), 0);

    // Raising the margin raises the unit price, and every tier price is recomputed off it.
    await modal.number('Ganancia:', 60);

    await expect(async () => {
      const unit = money(await stat(modal, 'Precio unitario').innerText());
      expect(unit).toBeGreaterThan(before);
      expect(await tierPrice()).toBeCloseTo(ceil(unit * 0.95, 2), 0);
    }).toPass({ timeout: 15_000 });

    await modal.cancel();
    // Discarded: the stored margin is untouched.
    expect((await readTable('productos')).find(p => p.Id === ID.product.guantes).Revenue)
      .toBeCloseTo(0.25, 5);
  });
});


test('a product needs a supplier before it can be saved', async ({ adminPage: page }) => {
  const productos = list(page, 'productos');
  await productos.open();

  const modal = await productos.new(/Agregar Producto/i);
  await modal.text('Nombre', 'QA Producto Sin Proveedor');
  await modal.number('Precio Bruto:', 2500);
  await modal.number('Cantidad:', 10);

  const errors = (await modal.saveExpectingErrors()).join(' ');
  expect(errors).toMatch(/al menos un proveedor/i);

  await modal.cancel();
  await expect(productos.rows().filter({ hasText: 'QA Producto Sin Proveedor' })).toHaveCount(0);
});

test('a Viewer can read prices but cannot change them', async ({ viewerPage: page }) => {
  const productos = list(page, 'productos');
  await productos.open();

  expect(await productos.availableActions()).toEqual(['refresh', 'export']);
  expect(money(await productos.cell(NAME.product.guantes, 'Precio Venta'))).toBeGreaterThan(0);
});
