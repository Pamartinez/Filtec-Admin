// The guards that were previously decorative, exercised through the UI a person actually uses.
//
// Two different surfaces show a rejection, and the difference matters when reading these tests:
//   * Client-side validation (BaseModal.OnValidate) raises a sticky `.ant-notification-notice` —
//     that is what `saveExpectingErrors()` reads.
//   * A service refusal (ServiceResult.Fail) comes back through `_message.Error` as a transient
//     `.ant-message-notice`. Uniqueness lives in the service layer, so it lands there.
import { test, expect, list, NAME, fields } from '../support/fixtures.mjs';
import { TAB } from '../support/ui/modules.mjs';

/** The message toast a failed save produces, as opposed to the validation notification. */
const failureToast = page => page.locator('.ant-message-notice').first();

test.describe('name uniqueness', () => {
  // Nothing stopped a second "Cloro Concentrado" existing: no UNIQUE constraint in either backend and
  // no service check, and the lists show nothing that would tell the two apart.
  test('a new material cannot take a name already in use, whatever the casing', async ({ adminPage: page }) => {
    const materiales = list(page, 'materiales');
    await materiales.open();

    const modal = await materiales.new(/Agregar Material/i);
    await modal.text('Nombre', NAME.material.cloro.toUpperCase());
    await modal.number('Cantidad', 5);
    await modal.number('Precio', 1000);
    const proveedores = await modal.tab(TAB.proveedores);
    await fields.linkSupplier(proveedores, NAME.supplier.quimicos);

    await modal.saveButton().click();

    await expect(failureToast(page)).toContainText(/Ya existe un material con ese nombre/i);
    // The modal stays open on a failed save, so the typing is not lost.
    await expect(modal.heading()).toBeVisible();
    await modal.cancel();

    // And nothing was written.
    await materiales.refresh();
    await expect(materiales.rows().filter({ hasText: NAME.material.cloro })).toHaveCount(1);
  });

  test('an existing material can be saved under its own name', async ({ adminPage: page }) => {
    // The clash check has to exclude the row being edited, or no record could ever be re-saved.
    const materiales = list(page, 'materiales');
    await materiales.open();

    const modal = await materiales.edit(NAME.material.detergente);
    expect(await modal.value('Nombre')).toBe(NAME.material.detergente);
    await modal.saveAndClose();

    await expect(materiales.row(NAME.material.detergente)).toBeVisible();
  });

  test('an existing material cannot be renamed onto another one', async ({ adminPage: page }) => {
    const materiales = list(page, 'materiales');
    await materiales.open();

    const modal = await materiales.edit(NAME.material.detergente);
    await modal.text('Nombre', NAME.material.sosa);
    await modal.saveButton().click();

    await expect(failureToast(page)).toContainText(/Ya existe un material con ese nombre/i);
    await modal.cancel();

    // Both rows survived under their original names.
    await materiales.refresh();
    await expect(materiales.row(NAME.material.detergente)).toBeVisible();
    await expect(materiales.row(NAME.material.sosa)).toBeVisible();
  });

  test('an empleado cannot reuse a cédula, in any format', async ({ adminPage: page }) => {
    // Cédula is the identity check here, not the name — two people genuinely share a name. Compared on
    // digits only, so the dashed and undashed spellings of the same number collide.
    const empleados = list(page, 'empleados');
    await empleados.open();

    const existing = await empleados.edit(NAME.employee.marta, /Actualizar Empleado/i);
    const cedula = await existing.value('Cédula');
    await existing.cancel();

    const modal = await empleados.new(/Agregar Empleado/i);
    await modal.text('Nombre', 'Duplicada');
    await modal.text('Primer Apellido', 'Cédula');
    await modal.text('Segundo Apellido', 'Prueba');
    await modal.cedula(cedula.replace(/-/g, ''));
    await modal.text('Celular', '8888-9999');
    await modal.number('Salario', 400000);
    await modal.setDate('Fecha de ingreso', new Date());

    await modal.saveButton().click();

    await expect(failureToast(page)).toContainText(/Ya existe un empleado con esa cédula/i);
    await modal.cancel();

    await empleados.refresh();
    await expect(empleados.rows().filter({ hasText: 'Duplicada' })).toHaveCount(0);
  });
});

test.describe('absence guards', () => {
  // (EmployeeId, Date) is the identity of an absence — there is no Name, so BaseService's uniqueness
  // check returns early and never applied here. A date entered twice made the Planilla export count it
  // twice, with two identical-looking rows in the list.
  test('an employee cannot have two absences on the same date', async ({ adminPage: page }) => {
    const ausencias = list(page, 'ausencias');
    await ausencias.open();
    const before = await ausencias.rows().count();

    // Read the date off an absence that already exists instead of recomputing the seeded offset: the
    // suite runs serially over one shared database, and ausencias.spec.mjs deletes one of Marta's two
    // before this file runs. Same shape as the cédula test above.
    const existing = await ausencias.edit(NAME.employee.marta, /Actualizar Ausencia/i);
    const taken = await existing.value('Fecha');
    await existing.cancel();

    const modal = await ausencias.new(/Agregar Ausencia/i);
    await modal.select('Empleado', NAME.employee.marta);
    await modal.radio('Medio día');
    await modal.setDate('Fecha', taken);
    await modal.saveButton().click();

    await expect(failureToast(page)).toContainText(/Ya existe una ausencia/i);
    await expect(modal.heading()).toBeVisible();   // stays open, date not lost
    await modal.cancel();

    await ausencias.refresh();
    await expect(ausencias.rows()).toHaveCount(before);
  });

  test('an existing absence can be re-saved on its own date', async ({ adminPage: page }) => {
    // The clash check has to exclude the row being edited, or no absence could ever be re-saved.
    const ausencias = list(page, 'ausencias');
    await ausencias.open();

    // Counted rather than hard-coded: ausencias.spec.mjs deletes one of Marta's two seeded absences,
    // and the suite runs serially over one shared database with no re-seed between files.
    const mine = ausencias.rows().filter({ hasText: NAME.employee.marta });
    const before = await mine.count();
    expect(before).toBeGreaterThan(0);

    const modal = await ausencias.edit(NAME.employee.marta, /Actualizar Ausencia/i);
    await modal.saveAndClose();

    await ausencias.refresh();
    await expect(mine).toHaveCount(before);
  });

  // Rafael is seeded inactive with an exit date. The guard is the missing option rather than an error
  // after the fact; editing an absence for someone since deactivated still works, because edit mode
  // renders the employee as a label and not a Select.
  test('an inactive employee is not offered for a new absence', async ({ adminPage: page }) => {
    const ausencias = list(page, 'ausencias');
    await ausencias.open();

    const modal = await ausencias.new(/Agregar Ausencia/i);
    const options = await modal.selectOptions('Empleado');

    expect(options).toContain(NAME.employee.marta);
    expect(options).not.toContain(NAME.employee.rafael);

    await modal.cancel();
  });
});

test.describe('discount tiers', () => {
  /**
   * Open the Descuentos tab of the tier-less seeded product and return both modals.
   *
   * The parent title is given in full: a bare /Actualizar/ also matches "Actualizar Descuento", so
   * once a tier dialog has been opened the parent's own locator resolves to two wraps and every
   * assertion on it fails strict mode.
   */
  async function openTierDialog(page) {
    const productos = list(page, 'productos');
    await productos.open();

    const modal = await productos.edit(NAME.product.sinDescuento, /Actualizar Producto/i);
    await modal.tab(TAB.descuentos);
    await modal.root.locator('#Discount-list-add').click();

    const tier = page.locator('.ant-modal-wrap:visible').filter({
      has: page.locator('.ant-modal-title', { hasText: /Agregar Descuento/i }),
    }).first();
    await expect(tier).toBeVisible();

    return { productos, modal, tier };
  }

  // A 0 % tier is legitimate — the first band is normally the undiscounted one, which is exactly how
  // the seeded Guantes product is shaped (1–10 at 0 %, then 11–50 at 5 %). Asserted so nobody
  // "tightens" the rule into rejecting real data again.
  test('a tier at 0 % is accepted, because the base band carries no discount', async ({ adminPage: page }) => {
    const { productos, modal, tier } = await openTierDialog(page);

    await fields.fillNumber(tier, 'Desde', 1);
    await fields.fillNumber(tier, 'Hasta', 10);
    // % Descuento is left at its default 0.
    await page.locator('#Discount-modal-save').click();

    const no = page.locator('#Discount-modal-no');
    await expect(no).toBeVisible({ timeout: 10_000 });
    await no.click();
    await expect(tier).toBeHidden({ timeout: 10_000 });

    // Abandoned, so the product stays tier-less for the rest of the suite.
    await modal.cancel();
    await productos.refresh();
  });

  // REGRESSION GUARD. Desde and % Descuento carried a Required asterisk, but DiscountModel had no
  // attributes at all and Hasta was bound to a component *field* — which short-circuits BaseInput's
  // reflection entirely. So three marked-required fields validated nothing, and the only working rule
  // in the dialog was the hand-written Hasta > Desde check.
  test('Desde must be at least 1', async ({ adminPage: page }) => {
    const { modal, tier } = await openTierDialog(page);

    await fields.fillNumber(tier, 'Desde', 0);
    await fields.fillNumber(tier, '% Descuento', 10);
    await page.locator('#Discount-modal-save').click();

    const notice = page.locator('.ant-notification-notice').first();
    await expect(notice).toBeVisible({ timeout: 10_000 });
    await expect(notice).toContainText(/"Desde" debe ser mayor o igual a 1|es requerida/i);

    await page.locator('#Discount-modal-cancel').click();
    await expect(tier).toBeHidden({ timeout: 10_000 });
    await modal.cancel();
  });

  test('a tier cannot overlap one that already exists', async ({ adminPage: page }) => {
    // Nothing in the app resolves "for an order of N, which tier applies", so two tiers covering the
    // same quantity have no defined answer at all.
    const { modal, tier } = await openTierDialog(page);

    await fields.fillNumber(tier, 'Desde', 1);
    await fields.fillNumber(tier, 'Hasta', 10);
    await fields.fillNumber(tier, '% Descuento', 5);
    await page.locator('#Discount-modal-save').click();

    // Answer Sí to stay in the dialog for the second attempt.
    const si = page.locator('#Discount-modal-si');
    await expect(si).toBeVisible({ timeout: 10_000 });
    await si.click();

    // 5–20 straddles the 1–10 tier just saved.
    await fields.fillNumber(tier, 'Desde', 5);
    await fields.fillNumber(tier, 'Hasta', 20);
    await fields.fillNumber(tier, '% Descuento', 8);
    await page.locator('#Discount-modal-save').click();

    const notice = page.locator('.ant-notification-notice').first();
    await expect(notice).toBeVisible({ timeout: 10_000 });
    await expect(notice).toContainText(/se traslapa/i);

    await page.locator('#Discount-modal-cancel').click();
    await expect(tier).toBeHidden({ timeout: 10_000 });

    // Abandoned, so the product stays tier-less for the rest of the suite.
    await modal.cancel();
  });

  test('an existing tier can be re-saved without colliding with itself', async ({ adminPage: page }) => {
    const productos = list(page, 'productos');
    await productos.open();

    const modal = await productos.edit(NAME.product.guantes, /Actualizar Producto/i);
    const pane = await modal.tab(TAB.descuentos);

    // The seeded product has tiers; edit the first and save it unchanged.
    await pane.locator('tr.ant-table-row').first().click();
    await page.locator('#Discount-list-edit').click();

    const tier = page.locator('.ant-modal-wrap:visible').filter({
      has: page.locator('.ant-modal-title', { hasText: /Actualizar Descuento/i }),
    }).first();
    await expect(tier).toBeVisible();

    await page.locator('#Discount-modal-save').click();
    await expect(tier).toBeHidden({ timeout: 10_000 });

    await modal.cancel();
  });
});

test.describe('pricing field bounds', () => {
  test('a tax above 100 % is refused on a presentación', async ({ adminPage: page }) => {
    // Ganancia, Impuesto and Redondeo have no @ref, so per-input reflection never saw them and any
    // value was accepted. PresentacionModal now runs whole-object validation, which is what makes
    // their [Range] attributes real.
    //
    // Over 100 rather than negative: inputs.js filters keystrokes on [data-numeric-input], so a
    // leading "-" never reaches the field and a negative tax is already untypeable. The [Range] lower
    // bound still guards values arriving another way, but the upper bound is the half a person can hit.
    const presentaciones = list(page, 'presentaciones');
    await presentaciones.open();

    const modal = await presentaciones.edit(NAME.presentacion.desengrasante20, /Actualizar Presentación/i);
    await modal.number('Impuesto (%)', 150);

    const errors = (await modal.saveExpectingErrors()).join(' ');
    expect(errors).toMatch(/impuesto debe estar entre 0 % y 100 %/i);

    await modal.cancel();
  });

  test('a new presentación starts with no tax, like a new producto', async ({ adminPage: page }) => {
    // It used to default to 1, i.e. a 1 % tax silently pre-filled on every new presentación while a
    // new producto started at 0 — same field, same meaning, different answer.
    const presentaciones = list(page, 'presentaciones');
    await presentaciones.open();

    const modal = await presentaciones.new(/Agregar Presentación/i);
    expect(Number(await modal.value('Impuesto (%)'))).toBe(0);
    await modal.cancel();

    const productos = list(page, 'productos');
    await productos.open();
    const producto = await productos.new(/Agregar Producto/i);
    expect(Number(await producto.value('Impuesto (%):'))).toBe(0);
    await producto.cancel();
  });
});

// REGRESSION GUARD. BaseInput's MaxLength defaulted to 10 when unset. Every direct <BaseInput> declares
// one per CODE_STANDARDS, but NumberInput and PercentageInput do not — so the browser capped those
// fields at 10 characters and silently swallowed the rest as the user typed.
test('a numeric field is not capped at ten characters', async ({ adminPage: page }) => {
  const materiales = list(page, 'materiales');
  await materiales.open();

  const name  = 'QA Material Precio Largo';
  const price = 12345678901;   // 11 digits — one past the old cap

  const modal = await materiales.new(/Agregar Material/i);

  // The structural half of the fix: no 10-character limit on the rendered input.
  const priceInput = fields.formItem(modal.root, 'Precio').locator('input').first();
  expect(await priceInput.getAttribute('maxlength')).not.toBe('10');

  await modal.text('Nombre', name);
  await modal.number('Cantidad', 1);
  await modal.number('Precio', price);
  const proveedores = await modal.tab(TAB.proveedores);
  await fields.linkSupplier(proveedores, NAME.supplier.quimicos);
  await modal.saveAndAnswer(false);

  await expect(materiales.row(name)).toBeVisible();

  // And the behavioural half: every digit survived the round-trip. Under the old cap this came back
  // as 1234567890 — the last digit dropped on the way in.
  const reopened = await materiales.edit(name);
  const typed = await reopened.value('Precio');
  expect(Number(typed.replace(/[^\d]/g, ''))).toBe(price);
  await reopened.cancel();

  await materiales.delete(name);
});
