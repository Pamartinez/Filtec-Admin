// Fórmulas — the module that owned the app's highest-severity known defect (now fixed).
//
// The delete guard's polarity was inverted: "if the formula is NOT used, refuse to delete", so
//   * an unused formula could never be deleted, and the user was told it belonged to a presentación
//   * a formula that WAS in a presentación deleted freely, orphaning Presentaciones.FormulaId
//
// The two tests below encode the CORRECT behaviour, and were written to fail against the broken code
// before the fix landed. Keep them: the guard has since moved twice — into the service, then into
// FormulasHandler.SqlCanBeDeleted — and each move is another chance to flip the sign. Nothing else
// checks the SQL statement itself, since no unit test constructs a SQL handler.
import { test, expect, list, NAME, UNUSED, IN_USE } from '../support/fixtures.mjs';

test.describe('Fórmulas list', () => {
  test('shows the seeded formulas with their columns', async ({ adminPage: page }) => {
    const formulas = list(page, 'formulas');
    await formulas.open();

    // A person reads the table before touching it.
    expect(await formulas.headers()).toEqual(['Nombre', 'Cantidad', 'Costo', 'Creado', 'Actualización']);
    await expect(formulas.row(NAME.formula.desengrasante)).toBeVisible();
    await expect(formulas.row(NAME.formula.multiuso)).toBeVisible();
    await expect(formulas.row(NAME.formula.unused)).toBeVisible();

    // Cost is derived from the ingredients, so it must not read as empty or zero.
    const cost = await formulas.cell(NAME.formula.desengrasante, 'Costo');
    expect(cost).not.toBe('—');
    expect(cost.replace(/[^\d]/g, '')).not.toBe('');
  });

  test('Cantidad shows the amount with its unit', async ({ adminPage: page }) => {
    const formulas = list(page, 'formulas');
    await formulas.open();
    // Desengrasante Industrial is 200 L.
    expect(await formulas.cell(NAME.formula.desengrasante, 'Cantidad')).toMatch(/200/);
  });
});

test.describe('deleting a formula', () => {
  test('refuses to delete one that a presentación depends on', async ({ adminPage: page }) => {
    const formulas = list(page, 'formulas');
    await formulas.open();

    // Desengrasante Industrial is the formula behind the "Desengrasante 20 L" presentación.
    // One pass: read the confirmation, confirm, then check the refusal.
    const message = await formulas.askDelete(IN_USE.formula);
    expect(message).toContain(IN_USE.formula);

    await formulas.confirmDelete();
    const error = await formulas.expectDeleteRefused(IN_USE.formula);
    expect(error).toMatch(/no se puede eliminar/i);
    expect(error).toMatch(/presentaci/i);
  });

  test('deletes one that nothing depends on', async ({ adminPage: page }) => {
    const formulas = list(page, 'formulas');
    await formulas.open();

    // "Fórmula Sin Uso" is referenced by no presentación, so a person must be able to remove it.
    await expect(formulas.row(UNUSED.formula)).toBeVisible();
    await formulas.delete(UNUSED.formula);

    // And it stays gone after a reload from the service.
    await formulas.refresh();
    await expect(formulas.rows().filter({ hasText: UNUSED.formula })).toHaveCount(0);
  });

  test('backing out of the confirmation leaves the formula alone', async ({ adminPage: page }) => {
    const formulas = list(page, 'formulas');
    await formulas.open();

    await formulas.askDelete(NAME.formula.multiuso);
    await formulas.cancelDelete();
    await expect(formulas.row(NAME.formula.multiuso)).toBeVisible();

    await formulas.refresh();
    await expect(formulas.row(NAME.formula.multiuso)).toBeVisible();
  });
});

test.describe('the formula modal', () => {
  test('opens on double-click and shows the stored ingredients', async ({ adminPage: page }) => {
    const formulas = list(page, 'formulas');
    await formulas.open();

    // Double-click is wired in BaseTable.razor:304-314 and no test had ever used it.
    const modal = await formulas.editByDoubleClick(NAME.formula.desengrasante);
    await expect(modal.heading()).toContainText(/Actualizar/i);
    expect(await modal.value('Nombre')).toBe(NAME.formula.desengrasante);

    const ingredients = await modal.tab('Materiales');
    await expect(ingredients.locator('tr.ant-table-row').filter({ hasText: NAME.material.sosa })).toBeVisible();
    await expect(ingredients.locator('tr.ant-table-row').filter({ hasText: NAME.material.detergente })).toBeVisible();

    await modal.cancel();
  });

  test('refuses to save a formula with no ingredients', async ({ adminPage: page }) => {
    const formulas = list(page, 'formulas');
    await formulas.open();

    const modal = await formulas.new(/Agregar Fórmula/i);
    await modal.text('Nombre', 'QA Fórmula Sin Ingredientes');
    await modal.number('Cantidad:', 10);

    const errors = await modal.saveExpectingErrors();
    expect(errors.join(' ')).toMatch(/al menos un ingrediente/i);

    await modal.cancel();
    await expect(formulas.rows().filter({ hasText: 'QA Fórmula Sin Ingredientes' })).toHaveCount(0);
  });

  test('refuses to save an empty form', async ({ adminPage: page }) => {
    const formulas = list(page, 'formulas');
    await formulas.open();

    const modal = await formulas.new(/Agregar Fórmula/i);
    const errors = await modal.saveExpectingErrors();
    expect(errors.join(' ')).toMatch(/nombre|cantidad|ingrediente/i);
    await modal.cancel();
  });

  test('discards edits when the user changes their mind', async ({ adminPage: page }) => {
    const formulas = list(page, 'formulas');
    await formulas.open();

    const original = await formulas.cell(NAME.formula.multiuso, 'Nombre');

    const modal = await formulas.edit(NAME.formula.multiuso);
    await modal.text('Nombre', 'QA Nombre Descartado');
    await modal.cancel();

    // Nothing changed in the list …
    await expect(formulas.row(original)).toBeVisible();
    await expect(formulas.rows().filter({ hasText: 'QA Nombre Descartado' })).toHaveCount(0);

    // … and reopening shows a clean form, not the abandoned text.
    const reopened = await formulas.edit(NAME.formula.multiuso);
    expect(await reopened.value('Nombre')).toBe(original);
    await reopened.cancel();
  });
});

// "Calcular Precio" — a preview-only tool with no persistence and no validation. Worth covering
// exactly because of that: it is easy to mistake for something that changes the formula's cost.
// PriceCalculatorModal is a BaseModal with ReadOnly=true, so its only footer button is Cerrar.
test.describe('the price calculator', () => {
  const money = s => Number(String(s).replace(/[^\d,.-]/g, '').replace(/\./g, '').replace(',', '.'));

  const calcModal = page => page.locator('.ant-modal-wrap:visible').filter({
    has: page.locator('.ant-modal-title', { hasText: /Calcular Precio/i }),
  }).first();

  const stat = modal => modal.locator('.price-stat').first().locator('.price-stat-value');

  test('multiplies the formula cost by the factor, without saving anything', async ({ adminPage: page }) => {
    const formulas = list(page, 'formulas');
    await formulas.open();

    const costBefore = await formulas.cell(NAME.formula.desengrasante, 'Costo');

    await formulas.select(NAME.formula.desengrasante);
    await formulas.button('calc-price').click();

    const modal = calcModal(page);
    await expect(modal).toBeVisible();
    await expect(modal).toContainText(NAME.formula.desengrasante);

    const base = money(await modal.locator('.calc-base-cost-value').innerText());
    expect(base).toBeGreaterThan(0);

    // FormulaHelper.ApplyFactor is a plain multiply — no rounding, no margin, no tax.
    const { fillNumber } = await import('../support/ui/fields.mjs');
    await fillNumber(modal, 'Factor', 2);
    await modal.locator('#FormulaPrecio-calcular').click();

    await expect(async () => {
      expect(money(await stat(modal).innerText())).toBeCloseTo(base * 2, 0);
    }).toPass({ timeout: 10_000 });

    // ReadOnly=true, so Cerrar is the only footer button — there is no Salvar to press.
    await expect(page.locator('#FormulaPrecio-modal-save')).toHaveCount(0);
    await page.locator('#FormulaPrecio-modal-close').click();
    await expect(modal).toBeHidden();

    // The formula's own Costo is untouched: nothing here is ever persisted.
    expect(await formulas.cell(NAME.formula.desengrasante, 'Costo')).toBe(costBefore);
  });

  // Was "accepts a factor of 0 and reports 0, since it has no validation at all" — it asserted the bug.
  // A factor of 0 prices every fórmula at nothing, and the modal is ReadOnly so there is no Guardar to
  // run the annotation; Calcular has to validate instead.
  test('refuses a factor of 0 and leaves the price alone', async ({ adminPage: page }) => {
    const formulas = list(page, 'formulas');
    await formulas.open();

    await formulas.select(NAME.formula.desengrasante);
    await formulas.button('calc-price').click();

    const modal = calcModal(page);
    await expect(modal).toBeVisible();

    const priceBefore = await stat(modal).innerText();

    const { fillNumber } = await import('../support/ui/fields.mjs');
    await fillNumber(modal, 'Factor', 0);
    await modal.locator('#FormulaPrecio-calcular').click();

    // BaseInput surfaces a failed annotation as `.has-error` plus a tooltip icon carrying the message —
    // there is no inline error text to match on. Nuevo Precio must not move.
    await expect(modal.locator('.base-input.has-error').first()).toBeVisible({ timeout: 10_000 });
    await expect(modal.locator('.input-error-icon').first()).toBeVisible();
    expect(await stat(modal).innerText()).toBe(priceBefore);

    await page.locator('#FormulaPrecio-modal-close').click();
  });

  test('the button needs a selection', async ({ adminPage: page }) => {
    const formulas = list(page, 'formulas');
    await formulas.open();

    await formulas.select(NAME.formula.desengrasante);
    await formulas.deselect(NAME.formula.desengrasante);
    await expect(formulas.button('calc-price')).toBeDisabled();
  });
});
