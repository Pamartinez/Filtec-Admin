// REGRESSION GUARD — a modal must edit a copy of its child rows, never the list's own objects.
//
// Three modals hold a nested grid whose rows come from the entity the list handed them, and each one
// applies an edit by mutating the row object in place:
//
//   ContactModal.SaveAsync:52-72        _editing.Name = _model.Name
//   IngredientModal (via FormulaModal)  the edited MaterialItem is updated, not replaced
//   DiscountTable.SaveDiscountAsync:225 _editingDiscount.Discount = _discountModel.Discount
//
// While the parent copied its list with a plain `.ToList()`, that new List still held the *same*
// element objects as the row behind the list — so the in-place write landed on the list's data, and
// pressing Cancelar reverted nothing. The list then showed edits that were never saved, and the next
// Guardar on any other field persisted them. Fixed by cloning each element on open:
// FormulaModal:159, ProveedorModal:136, ProductoModal:198, PresentacionModal:330.
//
// Each test here edits a child row, cancels the parent, and reopens **without Refrescar** — that is the
// whole point. A Refrescar re-fetches from SQL and would hide the bug, because the corruption is in the
// in-memory list the user is looking at. Nothing is ever saved, so these tests mutate no data.
import { test, expect, list, NAME, fields } from '../support/fixtures.mjs';
import { TAB } from '../support/ui/modules.mjs';

// The parent titles are spelled out because the default /Actualizar/i also matches the child dialog
// ("Actualizar Contacto", "Actualizar Ingrediente", "Actualizar Descuento") — and AntDesign leaves that
// child's .ant-modal-wrap in the DOM after it closes, so a loose match is a strict-mode violation.
const PARENT = {
  proveedor:    /Actualizar Proveedor/i,
  formula:      /Actualizar Fórmula/i,
  producto:     /Actualizar Producto/i,
  presentacion: /Actualizar Presentación/i,
};

/** A nested BaseTable's rows, scoped to the pane it lives in. */
const rows = pane => pane.locator('tr.ant-table-row');

/** Select a nested row by its text, then press that grid's Actualizar. */
async function editChildRow(page, modal, pane, tableId, text) {
  const row = rows(pane).filter({ hasText: text }).first();
  await expect(row).toBeVisible();
  await row.locator('td').first().evaluate(el => el.click());

  const edit = modal.root.locator(`#${tableId}-list-edit`);
  await expect(edit).toBeEnabled();
  await edit.click();
}

/** A child dialog by title. The ids are shared between modals, so the title is what disambiguates. */
const childModal = (page, title) => page.locator('.ant-modal-wrap:visible').filter({
  has: page.locator('.ant-modal-title', { hasText: title }),
}).first();

test('a cancelled Proveedor keeps the contact name it was opened with', async ({ adminPage: page }) => {
  const proveedores = list(page, 'proveedores');
  await proveedores.open();

  const modal = await proveedores.edit(NAME.supplier.quimicos, PARENT.proveedor);
  const contactos = await modal.tab(TAB.contactos);

  await editChildRow(page, modal, contactos, 'Contacto', 'Rodrigo Alfaro');

  const contact = childModal(page, /Actualizar Contacto/i);
  await expect(contact).toBeVisible();
  await fields.fillText(contact, 'Nombre', 'QA Contacto Descartado');
  await page.locator('#Contacto-modal-save').click();
  await expect(contact).toBeHidden({ timeout: 10_000 });

  // The edit is visible inside the modal — it is a legitimate pending change until Guardar or Cancelar.
  await expect(rows(contactos).filter({ hasText: 'QA Contacto Descartado' })).toHaveCount(1);

  await modal.cancel();

  // Reopened straight from the list's own object, with no Refrescar in between.
  const reopened = await proveedores.edit(NAME.supplier.quimicos, PARENT.proveedor);
  const again = await reopened.tab(TAB.contactos);
  await expect(rows(again).filter({ hasText: 'Rodrigo Alfaro' })).toHaveCount(1);
  await expect(rows(again).filter({ hasText: 'QA Contacto Descartado' })).toHaveCount(0);

  await reopened.cancel();
});

// FormulaModal's ingredient *edit* is not the aliasing path — HandleIngredientSaved:308 replaces the
// list slot (`_ingredients[idx] = ingredient`), which leaves the shared element untouched. The path that
// mutates is re-adding a material the formula already has at the same unit: HandleIngredientSaved:295
// merges with `existing.Amount += ingredient.Amount`, in place, on the object the list still holds.
// Verified by reverting the clone — an in-place edit through the dialog does NOT reproduce the bug, and
// this does.
test('a cancelled Fórmula keeps the ingredient amount it was opened with', async ({ adminPage: page }) => {
  const formulas = list(page, 'formulas');
  await formulas.open();

  // Limpiador Multiuso has exactly one ingredient — Cloro Concentrado, 15 L — so the row is unambiguous.
  const modal = await formulas.edit(NAME.formula.multiuso, PARENT.formula);
  const materiales = await modal.tab(TAB.materiales);

  const amounts = async pane => (await rows(pane).allInnerTexts()).join(' ');
  expect(await amounts(materiales)).toMatch(/15/);

  // Cloro is Volume, and IngredientModal defaults the unit to the material's first symbol — L — so this
  // lands on the existing row's (MaterialId, UnitSymbol) key and takes the merge branch.
  await modal.root.locator('#Ingrediente-list-add').click();
  const ingredient = childModal(page, /Agregar Ingrediente/i);
  await expect(ingredient).toBeVisible();
  await fields.chooseSelect(ingredient, 'Material', NAME.material.cloro);
  await fields.fillNumber(ingredient, 'Cantidad', 5);
  await page.locator('#Ingrediente-modal-save').click();
  // AutoReset clears the form for another ingredient rather than closing, so Cancelar closes it.
  await expect(ingredient.locator('.ant-select-selection-item').first()).toBeHidden({ timeout: 10_000 });
  await page.locator('#Ingrediente-modal-cancel').click();
  await expect(ingredient).toBeHidden({ timeout: 10_000 });

  // Merged, still one row, now 15 + 5.
  await expect(rows(materiales)).toHaveCount(1);
  expect(await amounts(materiales)).toMatch(/20/);

  await modal.cancel();

  const reopened = await formulas.edit(NAME.formula.multiuso, PARENT.formula);
  const again = await reopened.tab(TAB.materiales);
  await expect(rows(again)).toHaveCount(1);
  expect(await amounts(again)).toMatch(/15/);
  expect(await amounts(again)).not.toMatch(/20/);

  await reopened.cancel();
});

test('a cancelled Producto keeps the discount tier it was opened with', async ({ adminPage: page }) => {
  const productos = list(page, 'productos');
  await productos.open();

  // Guantes carries three tiers; the middle one is 11–50 at 5%.
  const modal = await productos.edit(NAME.product.guantes, PARENT.producto);
  const descuentos = await modal.tab(TAB.descuentos);

  await editChildRow(page, modal, descuentos, 'Discount', '11');

  const tier = childModal(page, /Actualizar Descuento/i);
  await expect(tier).toBeVisible();
  await fields.fillNumber(tier, '% Descuento', 42);
  await page.locator('#Discount-modal-save').click();
  await expect(tier).toBeHidden({ timeout: 10_000 });

  await expect(rows(descuentos).filter({ hasText: /42/ })).toHaveCount(1);

  await modal.cancel();

  const reopened = await productos.edit(NAME.product.guantes, PARENT.producto);
  const again = await reopened.tab(TAB.descuentos);
  await expect(rows(again).filter({ hasText: /42/ })).toHaveCount(0);
  // 5 % is back, so the tier the modal mutated was a copy.
  await expect(rows(again).filter({ hasText: /11/ })).toHaveCount(1);

  await reopened.cancel();
});

// The fourth clone site. PresentacionModal embeds the same DiscountTable as ProductoModal, so it shares
// the in-place mutation — and it had the same shallow copy.
test('a cancelled Presentación keeps the discount tier it was opened with', async ({ adminPage: page }) => {
  const presentaciones = list(page, 'presentaciones');
  await presentaciones.open();

  // Desengrasante 20 L carries a single open-ended tier at 0 %.
  const modal = await presentaciones.edit(NAME.presentacion.desengrasante20, PARENT.presentacion);
  const descuentos = await modal.tab(TAB.descuentos);

  await expect(rows(descuentos)).toHaveCount(1);
  await editChildRow(page, modal, descuentos, 'Discount', '1');

  const tier = childModal(page, /Actualizar Descuento/i);
  await expect(tier).toBeVisible();
  await fields.fillNumber(tier, '% Descuento', 37);
  await page.locator('#Discount-modal-save').click();
  await expect(tier).toBeHidden({ timeout: 10_000 });

  await expect(rows(descuentos).filter({ hasText: /37/ })).toHaveCount(1);

  await modal.cancel();

  const reopened = await presentaciones.edit(NAME.presentacion.desengrasante20, PARENT.presentacion);
  const again = await reopened.tab(TAB.descuentos);
  await expect(rows(again)).toHaveCount(1);
  await expect(rows(again).filter({ hasText: /37/ })).toHaveCount(0);

  await reopened.cancel();
});
