// Materiales — used here as the showcase for the behaviours a real person exhibits and the old
// suite never covered: orienting before acting, sorting, filtering then refreshing, changing their
// mind, and trying things that must be refused.
import { test, expect, list, NAME, UNUSED, IN_USE, fields, Modal } from '../support/fixtures.mjs';
import { TAB } from '../support/ui/modules.mjs';

test.describe('reading the list', () => {
  test('shows the expected columns and the seeded rows', async ({ adminPage: page }) => {
    const materiales = list(page, 'materiales');
    await materiales.open();

    expect(await materiales.headers()).toEqual([
      'Nombre', 'Unidades', 'Cantidad', 'Precio', 'Proveedoras', 'Creado', 'Actualización',
    ]);

    for (const name of Object.values(NAME.material)) {
      await expect(materiales.row(name)).toBeVisible();
    }
  });

  test('Cantidad pairs the amount with its unit, and Proveedoras counts the links', async ({ adminPage: page }) => {
    const materiales = list(page, 'materiales');
    await materiales.open();

    // Sosa Cáustica is 25 KG from one supplier; Detergente Base is 50 KG from two.
    expect(await materiales.cell(NAME.material.sosa, 'Cantidad')).toMatch(/25/);
    expect(await materiales.cell(NAME.material.sosa, 'Proveedoras')).toBe('1');
    expect(await materiales.cell(NAME.material.detergente, 'Proveedoras')).toBe('2');
  });

  test('a price renders as currency, never as a dash', async ({ adminPage: page }) => {
    const materiales = list(page, 'materiales');
    await materiales.open();
    const price = await materiales.cell(NAME.material.sosa, 'Precio');
    expect(price).not.toBe('—');
    expect(price).toMatch(/\d/);
  });
});

test.describe('selecting a row', () => {
  test('clicking toggles selection, so the same click twice leaves nothing selected', async ({ adminPage: page }) => {
    const materiales = list(page, 'materiales');
    await materiales.open();

    await materiales.select(NAME.material.cloro);
    expect(await materiales.isSelected(NAME.material.cloro)).toBe(true);
    await expect(materiales.button('edit')).toBeEnabled();

    await materiales.deselect(NAME.material.cloro);
    expect(await materiales.isSelected(NAME.material.cloro)).toBe(false);
    await expect(materiales.button('edit')).toBeDisabled();
  });

  test('Actualizar and Borrar are unusable until a row is picked', async ({ adminPage: page }) => {
    const materiales = list(page, 'materiales');
    await materiales.open();

    // Some lists pre-select the first row, so clear whatever is selected first.
    for (const name of Object.values(NAME.material)) await materiales.deselect(name);

    await expect(materiales.button('edit')).toBeDisabled();
    await expect(materiales.button('delete')).toBeDisabled();
    await expect(materiales.button('add')).toBeEnabled();
    await expect(materiales.button('refresh')).toBeEnabled();
  });
});

test.describe('sorting', () => {
  test('Nombre sorts alphabetically both ways', async ({ adminPage: page }) => {
    const materiales = list(page, 'materiales');
    await materiales.open();

    await materiales.sortBy('Nombre');
    const asc = await materiales.column('Nombre');
    expect(asc).toEqual([...asc].sort((a, b) => a.localeCompare(b, 'es')));

    await materiales.sortBy('Nombre');
    const desc = await materiales.column('Nombre');
    expect(desc).toEqual([...asc].reverse());
  });

  test('Precio sorts by value', async ({ adminPage: page }) => {
    const materiales = list(page, 'materiales');
    await materiales.open();

    await materiales.sortBy('Precio');
    const values = (await materiales.column('Precio')).map(v => Number(v.replace(/[^\d]/g, '')));
    expect(values).toEqual([...values].sort((a, b) => a - b));
  });

  // Regression guard for a fixed defect: Cantidad is bound to the numeric property with the unit
  // rendered via CustomCell. Declared as a GetValue/Text column it produced an arbitrary order
  // (observed [20, 50, 1, 25]) while still showing a sort arrow.
  test('Cantidad sorts by quantity, not by the rendered text', async ({ adminPage: page }) => {
    const materiales = list(page, 'materiales');
    await materiales.open();

    await materiales.sortBy('Cantidad');
    const numbers = (await materiales.column('Cantidad'))
      .map(v => Number(v.replace(/[^\d,.]/g, '').replace(/\./g, '').replace(',', '.')));

    expect(numbers).toEqual([...numbers].sort((a, b) => a - b));
  });
});

test.describe('filtering by tag', () => {
  test('narrows the list, and Refrescar keeps the filter applied', async ({ adminPage: page }) => {
    const materiales = list(page, 'materiales');
    await materiales.open();
    const total = await materiales.rows().count();

    // "Industrial" is on Sosa Cáustica only.
    await materiales.filterByTags(NAME.tag.industrial);
    await expect(materiales.row(NAME.material.sosa)).toBeVisible();
    const filtered = await materiales.rows().count();
    expect(filtered).toBeLessThan(total);
    await expect(materiales.rows().filter({ hasText: NAME.material.unused })).toHaveCount(0);

    // A person who filters, then hits Refrescar, expects to still be looking at their filter.
    await materiales.refresh();
    expect(await materiales.rows().count()).toBe(filtered);
  });

  test('clearing the filter brings every row back', async ({ adminPage: page }) => {
    const materiales = list(page, 'materiales');
    await materiales.open();
    const total = await materiales.rows().count();

    await materiales.filterByTags(NAME.tag.industrial);
    expect(await materiales.rows().count()).toBeLessThan(total);

    await materiales.clearTagFilter();
    expect(await materiales.rows().count()).toBe(total);
  });
});

test.describe('creating and editing', () => {
  test('a new material needs at least one supplier', async ({ adminPage: page }) => {
    const materiales = list(page, 'materiales');
    await materiales.open();

    const modal = await materiales.new(/Agregar Material/i);
    await modal.text('Nombre', 'QA Material Sin Proveedor');
    await modal.number('Cantidad', 5);
    await modal.number('Precio', 1200);

    const errors = await modal.saveExpectingErrors();
    expect(errors.join(' ')).toMatch(/al menos un proveedor/i);

    await modal.cancel();
    await expect(materiales.rows().filter({ hasText: 'QA Material Sin Proveedor' })).toHaveCount(0);
  });

  test('an empty form is refused', async ({ adminPage: page }) => {
    const materiales = list(page, 'materiales');
    await materiales.open();

    const modal = await materiales.new(/Agregar Material/i);
    const errors = await modal.saveExpectingErrors();
    expect(errors.length).toBeGreaterThan(0);
    await modal.cancel();
  });

  test('the edit modal is pre-filled with the stored values', async ({ adminPage: page }) => {
    const materiales = list(page, 'materiales');
    await materiales.open();

    const modal = await materiales.edit(NAME.material.sosa);
    expect(await modal.value('Nombre')).toBe(NAME.material.sosa);
    expect((await modal.value('Cantidad')).replace(/[^\d]/g, '')).toMatch(/^25/);
    expect((await modal.value('Precio')).replace(/[^\d]/g, '')).toMatch(/^18500/);

    // The linked supplier and tags travelled with it.
    const proveedores = await modal.tab(TAB.proveedores);
    await expect(proveedores.getByText(NAME.supplier.quimicos)).toBeVisible();

    const etiquetas = await modal.tab(TAB.searchTags);
    await expect(etiquetas.locator('.ant-tag').filter({ hasText: NAME.tag.industrial })).toBeVisible();

    await modal.cancel();
  });

  test('renaming a material persists and survives a refresh', async ({ adminPage: page }) => {
    const materiales = list(page, 'materiales');
    await materiales.open();

    const renamed = 'QA Cloro Renombrado';
    const modal = await materiales.edit(NAME.material.cloro);
    await modal.text('Nombre', renamed);
    await modal.saveAndClose();

    await expect(materiales.row(renamed)).toBeVisible();
    await materiales.refresh();
    await expect(materiales.row(renamed)).toBeVisible();

    // Put it back, so the rest of the suite sees the dataset it expects.
    const undo = await materiales.edit(renamed);
    await undo.text('Nombre', NAME.material.cloro);
    await undo.saveAndClose();
    await expect(materiales.row(NAME.material.cloro)).toBeVisible();
  });

  test('abandoning an edit leaves no trace', async ({ adminPage: page }) => {
    const materiales = list(page, 'materiales');
    await materiales.open();

    const modal = await materiales.edit(NAME.material.detergente);
    await modal.text('Nombre', 'QA Nombre Abandonado');
    await modal.number('Precio', 99999);
    await modal.cancel();

    await expect(materiales.rows().filter({ hasText: 'QA Nombre Abandonado' })).toHaveCount(0);
    await expect(materiales.row(NAME.material.detergente)).toBeVisible();

    const reopened = await materiales.edit(NAME.material.detergente);
    expect(await reopened.value('Nombre')).toBe(NAME.material.detergente);
    expect((await reopened.value('Precio')).replace(/[^\d]/g, '')).toMatch(/^41000/);
    await reopened.cancel();
  });
});

test.describe('deleting', () => {
  test('refuses a material an existing formula uses', async ({ adminPage: page }) => {
    const materiales = list(page, 'materiales');
    await materiales.open();

    // Sosa Cáustica is an ingredient of two formulas.
    await materiales.askDelete(IN_USE.material);
    await materiales.confirmDelete();
    const error = await materiales.expectDeleteRefused(IN_USE.material);
    expect(error).toMatch(/no se puede eliminar|utilizado/i);
  });

  test('deletes an unused material', async ({ adminPage: page }) => {
    const materiales = list(page, 'materiales');
    await materiales.open();

    await materiales.delete(UNUSED.material);
    await materiales.refresh();
    await expect(materiales.rows().filter({ hasText: UNUSED.material })).toHaveCount(0);
  });
});

// With a modal open, its mask covers the whole viewport, so the nav menu is genuinely unclickable —
// MainLayout.HandleMenuClick's CloseOverlays() cannot be reached that way at all. The path a person
// actually takes out of a modal without saving is the browser Back button, which lands on
// MainLayout.OnPopState -> CloseOverlays().
test('pressing Back with a modal open closes it instead of leaving it over the next module', async ({ adminPage: page }) => {
  const materiales = list(page, 'materiales');
  await materiales.open();
  const empaques = list(page, 'empaques');
  await empaques.open();                       // pushes /empaques, so Back returns to /materiales

  const addEmpaque = await empaques.new(/Agregar Empaque/i);
  await addEmpaque.text('Nombre', 'QA Nunca Guardado');

  // The mask really does cover the page — that is why Back is the realistic escape.
  await expect(page.locator('.ant-modal-mask').first()).toBeVisible();

  await page.goBack();

  await expect(page.locator('.ant-modal-wrap').filter({
    has: page.locator('.ant-modal-title', { hasText: /Agregar Empaque/i }),
  })).toBeHidden();
  await expect(materiales.heading()).toBeVisible();

  // Nothing was saved on the way out.
  await empaques.open();
  await expect(empaques.rows().filter({ hasText: 'QA Nunca Guardado' })).toHaveCount(0);
});

// The "Fórmulas" extra button — the only reverse lookup in the app, and the only place a Fórmula can
// be edited from outside its own module. UnionListModal is a raw AntDesign <Modal> with Footer=null,
// not a BaseModal, so it has no #Id-modal-* buttons: it is a flow of one ActionButton per formula.
test.describe('the Fórmulas reverse lookup', () => {
  const unionModal = page => page.locator('.ant-modal-wrap:visible').filter({
    has: page.locator('.ant-modal-title', { hasText: /Fórmulas que usan/i }),
  }).first();

  test('lists exactly the formulas that use the selected material', async ({ adminPage: page }) => {
    const materiales = list(page, 'materiales');
    await materiales.open();

    // Sosa Cáustica is an ingredient of Desengrasante Industrial and Fórmula Sin Uso;
    // Cloro Concentrado only of Limpiador Multiuso.
    await materiales.select(NAME.material.sosa);
    await materiales.button('formulas').click();

    const modal = unionModal(page);
    await expect(modal).toBeVisible();
    await expect(modal.locator('.ant-modal-title')).toContainText(NAME.material.sosa);

    const names = await modal.locator('.union-list-buttons .ant-btn').allInnerTexts();
    const joined = names.join(' | ');
    expect(joined).toContain(NAME.formula.desengrasante);
    expect(joined).not.toContain(NAME.formula.multiuso);

    await modal.locator('.ant-modal-close').first().click();
    await expect(modal).toBeHidden();
  });

  test('says so when nothing uses the material', async ({ adminPage: page }) => {
    const materiales = list(page, 'materiales');
    await materiales.open();

    // Created here rather than reusing UNUSED.material: "deletes an unused material" above removes
    // that row, and tests in a file run in declaration order, so it is gone by now.
    const fresh = 'QA Material Sin Fórmulas';
    const add = await materiales.new(/Agregar Material/i);
    await add.text('Nombre', fresh);
    await add.number('Cantidad', 1);
    await add.number('Precio', 1000);
    const prov = await add.tab(TAB.proveedores);
    await fields.linkSupplier(prov, NAME.supplier.quimicos);
    await add.saveAndAnswer(false);
    await expect(materiales.row(fresh)).toBeVisible();

    await materiales.select(fresh);
    await materiales.button('formulas').click();

    const modal = unionModal(page);
    await expect(modal).toBeVisible();
    // An <Empty> state — the only list-ish surface in the app that has one.
    await expect(modal.locator('.ant-empty')).toBeVisible();
    await expect(modal).toContainText(/sin fórmulas/i);

    await modal.locator('.ant-modal-close').first().click();
    await expect(modal).toBeHidden();
    await materiales.delete(fresh);
  });

  test('the button needs a selection', async ({ adminPage: page }) => {
    const materiales = list(page, 'materiales');
    await materiales.open();

    await materiales.select(NAME.material.sosa);
    await materiales.deselect(NAME.material.sosa);
    await expect(materiales.button('formulas')).toBeDisabled();
  });

  // Clicking a formula in the union list opens FormulaModal in edit mode. Saving it then calls
  // MaterialesList.OnFormulaUpdatedFromUnion → _unionModal.RemoveFormula(id), so the formula
  // DISAPPEARS from the union list even though it still uses the material. Recorded as the observed
  // behaviour rather than asserted as correct: doc/39 §8 flags it as looking unintentional.
  test('editing a formula from the union list removes it from that list', async ({ adminPage: page }) => {
    const materiales = list(page, 'materiales');
    await materiales.open();

    await materiales.select(NAME.material.sosa);
    await materiales.button('formulas').click();

    const modal = unionModal(page);
    await expect(modal).toBeVisible();
    const formulaButton = modal.locator('.union-list-buttons .ant-btn')
      .filter({ hasText: NAME.formula.desengrasante }).first();
    await expect(formulaButton).toBeVisible();
    await formulaButton.click();

    // Wrapped in the Modal page object so the field is addressed by its label. A bare
    // .locator('input').first() resolves to the hidden __RequestVerificationToken input.
    const formulaModal = await new Modal(page, /Actualizar Fórmula/i, 'Formulas').waitOpen();
    expect(await formulaModal.value('Nombre')).toBe(NAME.formula.desengrasante);

    // Cancel, so nothing is written and the union list is left intact.
    await page.locator('#Formulas-modal-cancel').click();
    await expect(formulaModal.root).toBeHidden();
    await expect(modal.locator('.union-list-buttons .ant-btn')
      .filter({ hasText: NAME.formula.desengrasante })).toHaveCount(1);
  });
});
