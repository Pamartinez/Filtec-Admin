// Empaques — the containers a Presentación is costed into.
//
// Nearly a twin of Materiales (same modal shape, same SupplierLinker + TagSelector tabs), so this
// spec deliberately covers what is NOT shared: the Tipo→Medida cascade, the Capacidad column, and
// the unit family that Presentaciones now filters on. Cross-module rules live with the module that
// owns them — "a packing in use cannot be deleted" is in presentaciones.spec.mjs, and the workbook
// download is in exports.spec.mjs.
import { test, expect, list, NAME, fields } from '../support/fixtures.mjs';
import { TAB } from '../support/ui/modules.mjs';

const num = s => Number(String(s).replace(/[^\d,.-]/g, '').replace(/\./g, '').replace(',', '.'));

test.describe('the list', () => {
  test('shows every seeded packing with its columns', async ({ adminPage: page }) => {
    const empaques = list(page, 'empaques');
    await empaques.open();

    expect(await empaques.headers()).toEqual([
      'Nombre', 'Tipo', 'Capacidad', 'Precio', 'Proveedoras', 'Creado', 'Actualización',
    ]);

    for (const name of Object.values(NAME.packing)) {
      await expect(empaques.row(name)).toBeVisible();
    }
  });

  test('Capacidad carries its unit and Tipo is the unit family, not the symbol', async ({ adminPage: page }) => {
    const empaques = list(page, 'empaques');
    await empaques.open();

    // Bidón 20 L is Volume/L; the cell shows the amount with its symbol.
    expect(await empaques.cell(NAME.packing.bidon, 'Capacidad')).toMatch(/20/);
    expect(await empaques.cell(NAME.packing.bidon, 'Capacidad')).toContain('L');

    // Tipo renders the family's display name from IUnitOfTypesService, not the raw "Volume".
    const tipo = await empaques.cell(NAME.packing.bidon, 'Tipo');
    expect(tipo).not.toBe('—');
    expect(tipo).not.toBe('Volume');

    expect(num(await empaques.cell(NAME.packing.bidon, 'Precio'))).toBe(2500);
    expect(num(await empaques.cell(NAME.packing.saco, 'Precio'))).toBe(800);
  });

  test('Capacidad sorts by number, not by its formatted string', async ({ adminPage: page }) => {
    const empaques = list(page, 'empaques');
    await empaques.open();

    // The seeded capacities are 20, 25, 5 and 5. Sorted as text, "20.000 L" would precede "5.000 L";
    // the column is bound via Property with a CustomCell for display, so it sorts numerically.
    await empaques.sortBy('Capacidad');
    const values = (await empaques.column('Capacidad')).map(num);
    expect(values).toEqual([...values].sort((a, b) => a - b));
  });
});

test.describe('the modal', () => {
  test('is pre-filled from the stored packing, tabs included', async ({ adminPage: page }) => {
    const empaques = list(page, 'empaques');
    await empaques.open();

    const modal = await empaques.edit(NAME.packing.bidon);
    expect(await modal.value('Nombre')).toBe(NAME.packing.bidon);
    expect(num(await modal.value('Capacidad'))).toBe(20);
    expect(num(await modal.value('Precio'))).toBe(2500);

    const proveedores = await modal.tab(TAB.proveedores);
    await expect(proveedores.getByText(NAME.supplier.envases)).toBeVisible();

    const etiquetas = await modal.tab(TAB.searchTags);
    await expect(etiquetas.locator('.ant-tag').filter({ hasText: NAME.tag.granel })).toBeVisible();

    await modal.cancel();
  });

  test('changing Tipo resets Medida, because the symbols belong to the family', async ({ adminPage: page }) => {
    const empaques = list(page, 'empaques');
    await empaques.open();

    const modal = await empaques.edit(NAME.packing.bidon);
    const before = await modal.readSelect('Medida');
    expect(before).not.toBe('');

    // Pick whichever unit family is not the current one and confirm the symbol did not survive it.
    const currentTipo = await modal.readSelect('Tipo');
    const tipos = await modal.selectOptions('Tipo');
    const other = tipos.find(t => t !== currentTipo);
    expect(other).toBeTruthy();
    await modal.select('Tipo', other);

    await expect(async () => {
      expect(await modal.readSelect('Medida')).not.toBe(before);
    }).toPass({ timeout: 10_000 });

    await modal.cancel();
    // Abandoned, so the stored packing is untouched.
    expect(await empaques.cell(NAME.packing.bidon, 'Capacidad')).toContain('L');
  });

  test('refuses an empty form', async ({ adminPage: page }) => {
    const empaques = list(page, 'empaques');
    await empaques.open();

    const modal = await empaques.new(/Agregar Empaque/i);
    const errors = (await modal.saveExpectingErrors()).join(' ');
    expect(errors).toMatch(/nombre es requerido/i);

    await modal.cancel();
  });

  test('refuses a packing with no supplier', async ({ adminPage: page }) => {
    const empaques = list(page, 'empaques');
    await empaques.open();

    const modal = await empaques.new(/Agregar Empaque/i);
    await modal.text('Nombre', 'QA Empaque Sin Proveedor');
    await modal.number('Capacidad', 10);
    await modal.number('Precio', 500);

    const errors = (await modal.saveExpectingErrors()).join(' ');
    expect(errors).toMatch(/al menos un proveedor/i);

    await modal.cancel();
    await expect(empaques.rows().filter({ hasText: 'QA Empaque Sin Proveedor' })).toHaveCount(0);
  });
});

test('creating a packing with a supplier and a tag, then removing both', async ({ adminPage: page }) => {
  const empaques = list(page, 'empaques');
  await empaques.open();

  const name = 'QA Cubeta 10 L';
  const tag = 'QA Etiqueta Empaque';

  const modal = await empaques.new(/Agregar Empaque/i);
  await modal.text('Nombre', name);
  await modal.description('Cubeta plástica para pruebas.');
  await modal.number('Capacidad', 10);
  await modal.number('Precio', 950);

  const proveedores = await modal.tab(TAB.proveedores);
  await fields.linkSupplier(proveedores, NAME.supplier.envases);

  const etiquetas = await modal.tab(TAB.searchTags);
  await fields.addTag(etiquetas, tag);

  await modal.saveAndAnswer(false);

  // Persisted, and the supplier count column reflects the link.
  await expect(empaques.row(name)).toBeVisible();
  await empaques.refresh();
  await expect(empaques.row(name)).toBeVisible();
  expect(num(await empaques.cell(name, 'Proveedoras'))).toBe(1);

  // Reopening reads it all back from storage rather than from the form that created it.
  const reopened = await empaques.edit(name);
  expect(num(await reopened.value('Precio'))).toBe(950);
  const savedProv = await reopened.tab(TAB.proveedores);
  await expect(savedProv.getByText(NAME.supplier.envases)).toBeVisible();
  const savedTags = await reopened.tab(TAB.searchTags);
  await expect(savedTags.locator('.ant-tag').filter({ hasText: tag })).toBeVisible();

  // Now take the tag off again and confirm the removal persists too.
  await fields.removeTag(savedTags, tag);
  await reopened.saveAndClose();

  const afterRemoval = await empaques.edit(name);
  const emptyTags = await afterRemoval.tab(TAB.searchTags);
  await expect(emptyTags.locator('.ant-tag').filter({ hasText: tag })).toHaveCount(0);
  await afterRemoval.cancel();

  // Nothing references it, so it deletes cleanly.
  await empaques.delete(name);
});

test('a Viewer can read packings but not change them', async ({ viewerPage: page }) => {
  const empaques = list(page, 'empaques');
  await empaques.open();

  expect(await empaques.availableActions()).toEqual(['refresh', 'export']);
  expect(num(await empaques.cell(NAME.packing.bidon, 'Precio'))).toBe(2500);
});
