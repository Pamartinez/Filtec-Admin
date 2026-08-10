// Presentaciones — where the app's cost chain actually closes: a Fórmula and an Empaque are joined
// and costed into a sale price. It is also the only entity holding two real entity-to-entity FKs.
//
// PresentacionesService re-implements the margin/tax/round maths rather than reusing FormulaHelper
// (Presentacion does not implement IProduct), and the two implementations disagree in one respect:
// discounts here are computed off SalePrice, whereas a Producto computes them off UnitPrice.
import { test, expect, list, NAME, ID, UNUSED, IN_USE, readTable, fields } from '../support/fixtures.mjs';
import { TAB } from '../support/ui/modules.mjs';

const stat = (modal, label) => modal.root
  .locator('.price-stat')
  .filter({ has: modal.page.locator('.price-stat-label', { hasText: new RegExp(`^\\s*${label}\\s*$`) }) })
  .first()
  .locator('.price-stat-value');

const money = s => Number(String(s).replace(/[^\d,.-]/g, '').replace(/\./g, '').replace(',', '.'));
const ceil = (v, places) => Math.ceil(v * 10 ** places) / 10 ** places;

test.describe('the list', () => {
  test('shows which formula and packing each presentación is built from', async ({ adminPage: page }) => {
    const pres = list(page, 'presentaciones');
    await pres.open();

    expect(await pres.headers()).toEqual([
      'Nombre', 'Fórmula', 'Empaque', 'Costo Total', 'Precio Venta', 'Creado', 'Actualización',
    ]);

    const row = NAME.presentacion.desengrasante20;
    await expect(pres.row(row)).toBeVisible();
    // The FK columns are resolved to names, not left as ids or dashes.
    expect(await pres.cell(row, 'Fórmula')).toBe(NAME.formula.desengrasante);
    expect(await pres.cell(row, 'Empaque')).toContain(NAME.packing.bidon);
  });

  test('Costo Total and Precio Venta are computed, not stored', async ({ adminPage: page }) => {
    const pres = list(page, 'presentaciones');
    await pres.open();

    const row = NAME.presentacion.desengrasante20;
    const total = money(await pres.cell(row, 'Costo Total'));
    const sale = money(await pres.cell(row, 'Precio Venta'));

    expect(total).toBeGreaterThan(0);
    expect(sale).toBeGreaterThan(total);           // +30 % margin, +13 % tax

    // Neither is persisted — both are [JsonIgnore] and recomputed on every read.
    const stored = (await readTable('presentaciones')).find(p => p.Id === ID.presentacion.desengrasante20);
    expect(stored).not.toHaveProperty('CostoTotal');
    expect(stored).not.toHaveProperty('SalePrice');
  });
});

test.describe('the cost chain', () => {
  test('formula cost is converted into the packing capacity, then the packing price is added', async ({ adminPage: page }) => {
    const pres = list(page, 'presentaciones');
    await pres.open();

    const modal = await pres.edit(NAME.presentacion.desengrasante20);

    const costoFormula = money(await stat(modal, 'Costo Fórmula').innerText());
    const costoEmpaque = money(await stat(modal, 'Costo Empaque').innerText());
    const costoTotal   = money(await stat(modal, 'Costo Total').innerText());
    const salePrice    = money(await stat(modal, 'Precio Venta').innerText());

    // Costo Empaque is simply the packing's own price.
    expect(costoEmpaque).toBeCloseTo(2500, 1);

    // Costo Fórmula treats the formula as a virtual material: 20 L drawn from a 200 L batch, i.e. a
    // tenth of the batch cost.
    const formula = (await readTable('formulas')).find(f => f.Id === ID.formula.desengrasante);
    const materiales = await readTable('materiales');
    const batchCost = formula.Materials.reduce((sum, ing) => {
      const m = materiales.find(x => x.Id === ing.MaterialId);
      return sum + (m.Price / m.Amount) * ing.Amount;      // same unit, so no conversion factor
    }, 0);
    expect(costoFormula).toBeCloseTo(batchCost * (20 / 200), 0);

    // Total, then margin, then tax — each ceilinged.
    expect(costoTotal).toBeCloseTo(costoFormula + costoEmpaque, 1);
    expect(salePrice).toBeCloseTo(ceil(costoTotal * 1.3 * 1.13, 2), 0);

    await modal.cancel();
  });

  test('changing the packing re-costs the presentación live', async ({ adminPage: page }) => {
    const pres = list(page, 'presentaciones');
    await pres.open();

    const modal = await pres.edit(NAME.presentacion.desengrasante20);
    const before = money(await stat(modal, 'Costo Empaque').innerText());

    // Garrafa 5 L costs 1200 rather than the bidón's 2500. Both are Volume, which is what makes
    // them interchangeable here — see the unit-family tests below.
    await modal.select('Empaque', NAME.packing.garrafa);
    await expect(async () => {
      expect(money(await stat(modal, 'Costo Empaque').innerText())).toBeCloseTo(1200, 1);
    }).toPass({ timeout: 10_000 });
    expect(before).not.toBeCloseTo(1200, 1);

    await modal.cancel();
    // Nothing persisted.
    expect(await pres.cell(NAME.presentacion.desengrasante20, 'Empaque')).toContain(NAME.packing.bidon);
  });

});

// A Fórmula and an Empaque from different unit families cannot be costed against each other:
// ConverterService picks its converter from the FORMULA's UnitOf and then asks it to convert into
// the packing's symbol, and mass<->volume needs a density the model does not carry. It used to
// return a factor anyway — a Volume/L formula in a Saco 25 KG costed at 34 500 where the
// proportional cost is about 862 — so the fix is to stop offering the pairing at all.
test.describe('unit families', () => {
  test('the Empaque list only offers packings in the fórmula’s unit family', async ({ adminPage: page }) => {
    const pres = list(page, 'presentaciones');
    await pres.open();

    const modal = await pres.new(/Agregar Presentación/i);

    // Limpiador Multiuso is Volume/L, so both Volume packings are offered and the Mass one is not.
    await modal.select('Fórmula', NAME.formula.multiuso);
    const volume = (await modal.selectOptions('Empaque')).join(' | ');
    expect(volume).toContain(NAME.packing.bidon);
    expect(volume).toContain(NAME.packing.garrafa);
    expect(volume).not.toContain(NAME.packing.saco);

    // Jabón Abrasivo is Mass/KG — the same dropdown flips to the other side of the divide.
    await modal.select('Fórmula', NAME.formula.abrasivo);
    const mass = (await modal.selectOptions('Empaque')).join(' | ');
    expect(mass).toContain(NAME.packing.saco);
    expect(mass).not.toContain(NAME.packing.bidon);
    expect(mass).not.toContain(NAME.packing.garrafa);

    await modal.cancel();
  });

  test('Empaque is disabled until a fórmula is chosen', async ({ adminPage: page }) => {
    const pres = list(page, 'presentaciones');
    await pres.open();

    const modal = await pres.new(/Agregar Presentación/i);

    const empaque = modal.root.locator('.ant-form-item')
      .filter({ has: page.locator('.ant-form-item-label label', { hasText: /^\s*Empaque\s*:?\s*$/ }) })
      .first();
    await expect(empaque.locator('.ant-select-disabled')).toBeVisible();
    await expect(modal.root.locator('.pres-select-hint'))
      .toContainText(/elija una fórmula/i);

    await modal.select('Fórmula', NAME.formula.multiuso);
    await expect(empaque.locator('.ant-select-disabled')).toHaveCount(0);

    await modal.cancel();
  });

  test('switching to a fórmula of another family drops the packing and says so', async ({ adminPage: page }) => {
    const pres = list(page, 'presentaciones');
    await pres.open();

    const modal = await pres.new(/Agregar Presentación/i);
    await modal.select('Fórmula', NAME.formula.multiuso);   // Volume
    await modal.select('Empaque', NAME.packing.bidon);      // Volume
    expect(await modal.readSelect('Empaque')).toContain(NAME.packing.bidon);

    await modal.select('Fórmula', NAME.formula.abrasivo);   // Mass — bidón can no longer apply

    // Absence is asserted by count, not by readSelect(): reading a missing element auto-waits for
    // the full action timeout, which outlives any toPass budget wrapped around it.
    const empaque = modal.root.locator('.ant-form-item')
      .filter({ has: page.locator('.ant-form-item-label label', { hasText: /^\s*Empaque\s*:?\s*$/ }) })
      .first();
    await expect(empaque.locator('.ant-select-selection-item')).toHaveCount(0);
    await expect(empaque.locator('.ant-select-selection-placeholder')).toBeVisible();
    await expect(modal.root.locator('.pres-select-hint.is-warning'))
      .toContainText(/se quitó el empaque anterior/i);

    // And with nothing to pack it in, the cost falls back to zero rather than a made-up number.
    expect(money(await stat(modal, 'Costo Empaque').innerText())).toBe(0);
    expect(money(await stat(modal, 'Costo Fórmula').innerText())).toBe(0);

    await modal.cancel();
  });

  // The mirror of the test above: the Empaque Select is remounted on every fórmula change (its @key
  // is bumped), so it has to re-seat itself from _model.PackingId. If it didn't, a user swapping
  // between two Volume fórmulas would silently lose a packing that is still perfectly valid.
  test('switching to a fórmula of the SAME family keeps the packing', async ({ adminPage: page }) => {
    const pres = list(page, 'presentaciones');
    await pres.open();

    const modal = await pres.new(/Agregar Presentación/i);
    await modal.select('Fórmula', NAME.formula.multiuso);        // Volume
    await modal.select('Empaque', NAME.packing.garrafa);         // Volume, ₡1200
    await modal.select('Fórmula', NAME.formula.desengrasante);   // also Volume

    expect(await modal.readSelect('Empaque')).toContain(NAME.packing.garrafa);
    await expect(modal.root.locator('.pres-select-hint.is-warning')).toHaveCount(0);

    // Still costed, and the packing price is still the garrafa's.
    await expect(async () => {
      expect(money(await stat(modal, 'Costo Empaque').innerText())).toBeCloseTo(1200, 1);
      expect(money(await stat(modal, 'Costo Fórmula').innerText())).toBeGreaterThan(0);
    }).toPass({ timeout: 10_000 });

    await modal.cancel();
  });

  test.describe('a grandfathered cross-family record', () => {
    /** The `.ant-form-item` for a labelled Select inside the modal. */
    const item = (modal, label) => modal.root.locator('.ant-form-item')
      .filter({
        has: modal.page.locator('.ant-form-item-label label',
          { hasText: new RegExp(`^\\s*${label}\\s*:?\\s*$`) }),
      })
      .first();

    test('keeps its packing on open, and warns instead of rewriting it', async ({ adminPage: page }) => {
      const pres = list(page, 'presentaciones');
      await pres.open();

      const modal = await pres.edit(NAME.presentacion.mixta);

      // The stored Mass packing is still shown even though the fórmula is Volume — an edit that only
      // meant to change the name must not silently drop it.
      expect(await modal.readSelect('Empaque')).toContain(NAME.packing.saco);
      await expect(modal.root.locator('.pres-select-hint.is-warning'))
        .toContainText(/el empaque guardado es de tipo/i);

      // It is offered too, so re-picking it is possible — but nothing else from its family is.
      const options = (await modal.selectOptions('Empaque')).join(' | ');
      expect(options).toContain(NAME.packing.saco);
      expect(options).toContain(NAME.packing.bidon);      // the fórmula's own family
      expect(options).not.toContain(NAME.packing.unused); // the other Mass packing is not

      await modal.cancel();
    });

    // The bug this test exists for: `dropped` is true here while the fórmula's unit family does NOT
    // change (Volume → Volume). Keying the Select on the family would not remount it, so the stale
    // "Saco 25 KG" label would stay on screen while the model was already empty — and Guardar would
    // reject "El empaque es requerido" for a field that visibly has a value.
    test('drops the packing when the fórmula changes within the same family', async ({ adminPage: page }) => {
      const pres = list(page, 'presentaciones');
      await pres.open();

      const modal = await pres.edit(NAME.presentacion.mixta);
      expect(await modal.readSelect('Empaque')).toContain(NAME.packing.saco);

      // Limpiador Multiuso → Desengrasante Industrial: both Volume/L.
      await modal.select('Fórmula', NAME.formula.desengrasante);

      const empaque = item(modal, 'Empaque');
      await expect(empaque.locator('.ant-select-selection-item')).toHaveCount(0);
      await expect(empaque.locator('.ant-select-selection-placeholder')).toBeVisible();
      await expect(modal.root.locator('.pres-select-hint.is-warning'))
        .toContainText(/se quitó el empaque anterior/i);

      // The model agrees with the screen: saving now complains about Empaque, not about nothing.
      const errors = (await modal.saveExpectingErrors()).join(' ');
      expect(errors).toMatch(/empaque es requerido/i);

      await modal.cancel();
    });
  });

  test('long option labels wrap instead of being cut off', async ({ adminPage: page }) => {
    const pres = list(page, 'presentaciones');
    await pres.open();

    const modal = await pres.new(/Agregar Presentación/i);

    // The label is "<name> — <amount> <unit> · <cost>", which overflows the half-width field.
    // The name gets its own line, so it is readable in full rather than ellipsised.
    const selector = modal.root.locator('.ant-form-item')
      .filter({ has: page.locator('.ant-form-item-label label', { hasText: /^\s*Fórmula\s*:?\s*$/ }) })
      .first().locator('.ant-select-selector');
    await selector.click();

    const option = page.locator('.ant-select-dropdown:visible').last()
      .locator('.ant-select-item-option')
      .filter({ hasText: NAME.formula.desengrasante }).first();
    await expect(option).toBeVisible();

    const name = option.locator('.sel-option-name');
    await expect(name).toHaveText(NAME.formula.desengrasante);
    // Not clipped: the rendered box is at least as wide as the text it holds.
    const clipped = await name.evaluate(el => el.scrollWidth > el.clientWidth + 1);
    expect(clipped).toBe(false);

    await selector.click();
    await modal.cancel();
  });
});

test.describe('validation', () => {
  test('a formula and a packing are both required', async ({ adminPage: page }) => {
    const pres = list(page, 'presentaciones');
    await pres.open();

    const modal = await pres.new(/Agregar Presentación/i);
    await modal.text('Nombre', 'QA Presentación Incompleta');

    const errors = (await modal.saveExpectingErrors()).join(' ');
    expect(errors).toMatch(/fórmula es requerida/i);
    expect(errors).toMatch(/empaque es requerido/i);

    await modal.cancel();
    await expect(pres.rows().filter({ hasText: 'QA Presentación Incompleta' })).toHaveCount(0);
  });

  test('an empty form is refused', async ({ adminPage: page }) => {
    const pres = list(page, 'presentaciones');
    await pres.open();

    const modal = await pres.new(/Agregar Presentación/i);
    const errors = (await modal.saveExpectingErrors()).join(' ');
    expect(errors).toMatch(/nombre/i);
    await modal.cancel();
  });
});

test('creating a presentación from scratch, then deleting it', async ({ adminPage: page }) => {
  const pres = list(page, 'presentaciones');
  await pres.open();

  const name = 'QA Multiuso 20 L';
  const modal = await pres.new(/Agregar Presentación/i);
  await modal.text('Nombre', name);
  await modal.select('Fórmula', NAME.formula.multiuso);
  await modal.select('Empaque', NAME.packing.bidon);

  // The cost panel fills in before saving.
  await expect(async () => {
    expect(money(await stat(modal, 'Costo Total').innerText())).toBeGreaterThan(0);
  }).toPass({ timeout: 10_000 });

  await modal.saveAndAnswer(false);

  await expect(pres.row(name)).toBeVisible();
  await pres.refresh();
  await expect(pres.row(name)).toBeVisible();
  expect(await pres.cell(name, 'Fórmula')).toBe(NAME.formula.multiuso);

  // Presentaciones have no delete guard — nothing references them.
  await pres.delete(name);
});

// Regression guard for silent data loss on the tag-filtered list.
//
// The SQL handlers used to enrich child collections only in their own GetListAsync() override, so the
// tag-filtered query returned rows with empty Discounts/SearchTagsIds. Editing such a row seeded the
// modal from that stripped object, and saving ran AddRowsAsync — which deletes every child row and
// re-inserts whatever the model carries, i.e. nothing. The discounts and tags were destroyed with no
// error shown. Invisible on JSON, whose handlers hold whole objects in memory, so only a Sql run
// catches it; the assertions below hold on both.
//
// Nothing about this is presentación-specific — Productos, Fórmulas and Empaques shared the defect.
// Guarding it here because a presentación is the only entity with BOTH discounts and tags to lose.
test('editing a row reached through the tag filter keeps its discounts and tags', async ({ adminPage: page }) => {
  const pres = list(page, 'presentaciones');
  await pres.open();

  const name = NAME.presentacion.desengrasante20;

  const before = (await readTable('presentaciones')).find(p => p.Id === ID.presentacion.desengrasante20);
  expect(before.Discounts.length).toBeGreaterThan(0);
  expect(before.SearchTagsIds).toContain(ID.tag.industrial);

  // Reach the row through the filter, not the full list — that is the broken code path.
  await pres.filterByTags(NAME.tag.industrial);
  await expect(pres.row(name)).toBeVisible();

  // Open and save without touching anything: a no-op edit must not destroy children.
  const modal = await pres.edit(name);
  await modal.saveAndClose();

  const after = (await readTable('presentaciones')).find(p => p.Id === ID.presentacion.desengrasante20);
  expect(after.Discounts.length).toBe(before.Discounts.length);
  expect(after.SearchTagsIds).toEqual(before.SearchTagsIds);

  await pres.clearTagFilter();
});

test('a packing used by a presentación cannot be deleted', async ({ adminPage: page }) => {
  const empaques = list(page, 'empaques');
  await empaques.open();
  await empaques.askDelete(IN_USE.packing);
  await empaques.confirmDelete();
  expect(await empaques.expectDeleteRefused(IN_USE.packing)).toMatch(/no se puede eliminar|utilizado/i);
});

// Separate test, separate context: doing a refused delete and then a successful one in the same
// session left the second confirm unable to complete.
test('a packing nothing references deletes normally', async ({ adminPage: page }) => {
  const empaques = list(page, 'empaques');
  await empaques.open();
  await empaques.delete(UNUSED.packing);
});

test('a Viewer sees the costs but cannot edit them', async ({ viewerPage: page }) => {
  const pres = list(page, 'presentaciones');
  await pres.open();

  expect(await pres.availableActions()).toEqual(['refresh', 'export']);
  expect(money(await pres.cell(NAME.presentacion.desengrasante20, 'Precio Venta'))).toBeGreaterThan(0);
});

// Does the Presentación modal notice a Fórmula or Empaque created after the pane was first opened?
//
// PresentacionModal loads both lists in OnInitializedAsync — once per mount — and MainLayout keeps
// every module pane alive for the whole session behind a fake navigation. So the dropdowns can be
// showing what existed when you first visited Presentaciones, not what exists now.
test.describe('freshness of the Fórmula and Empaque dropdowns', () => {
  test('an empaque created after the pane opened is offered', async ({ adminPage: page }) => {
    const pres = list(page, 'presentaciones');
    await pres.open();                       // mounts the pane, loading both dropdowns

    const empaques = list(page, 'empaques');
    await empaques.open();
    const name = 'QA Empaque Recién Creado';
    const add = await empaques.new(/Agregar Empaque/i);
    await add.text('Nombre', name);
    await add.number('Capacidad', 8);
    await add.number('Precio', 1500);
    const prov = await add.tab(TAB.proveedores);
    await fields.linkSupplier(prov, NAME.supplier.envases);
    await add.saveAndAnswer(false);
    await expect(empaques.row(name)).toBeVisible();

    // Tipo/Medida were left at their defaults, which is the FIRST unit family — Mass — so pair it
    // with a Mass fórmula. Using a Volume one here would have the family filter exclude it for a
    // completely legitimate reason and prove nothing about freshness.
    await pres.open();
    const modal = await pres.new(/Agregar Presentación/i);
    await modal.select('Fórmula', NAME.formula.abrasivo);
    expect((await modal.selectOptions('Empaque')).join(' | ')).toContain(name);

    await modal.cancel();
    await empaques.open();
    await empaques.delete(name);
  });

  test('a fórmula created after the pane opened is offered', async ({ adminPage: page }) => {
    const pres = list(page, 'presentaciones');
    await pres.open();

    const formulas = list(page, 'formulas');
    await formulas.open();
    const name = 'QA Fórmula Recién Creada';
    const add = await formulas.new(/Agregar Fórmula/i);
    await add.text('Nombre', name);
    await add.number('Cantidad:', 100);

    await add.tab(TAB.materiales);
    await add.root.locator('#Ingrediente-list-add').click();
    const ing = page.locator('.ant-modal-wrap:visible').filter({
      has: page.locator('.ant-modal-title', { hasText: /Agregar Ingrediente/i }),
    }).first();
    await expect(ing).toBeVisible();
    await fields.chooseSelect(ing, 'Material', NAME.material.sosa);
    await fields.fillNumber(ing, 'Cantidad', 4);
    await page.locator('#Ingrediente-modal-save').click();
    // IngredientModal sets AutoReset=true, so a successful add clears the form and leaves the modal
    // open — there is no "¿Desea agregar otro?" to answer, and no automatic close either.
    await expect(ing.locator('.ant-select-selection-item').first()).toBeHidden({ timeout: 10_000 });
    await page.locator('#Ingrediente-modal-cancel').click();
    await expect(ing).toBeHidden({ timeout: 10_000 });

    await add.saveAndAnswer(false);
    await expect(formulas.row(name)).toBeVisible();

    await pres.open();
    const modal = await pres.new(/Agregar Presentación/i);
    expect((await modal.selectOptions('Fórmula')).join(' | ')).toContain(name);

    await modal.cancel();
    await formulas.open();
    await formulas.delete(name);
  });
});
