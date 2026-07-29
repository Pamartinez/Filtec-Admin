// Tag propagation — the one piece of cross-module state the app shares live.
//
// A tag typed into any modal's TagSelector does not exist yet. The parent's SaveAsync calls
// TagSelector.ResolveAsync() BEFORE building the entity, which creates the tag via
// ISearchTagsServices.ResolveTagsAsync and then refreshes SearchTagsState. That refresh is what makes
// the tag appear in every TagFilter dropdown and in the Search Tags module without a reload — and it
// is the only place in the app where saving one record changes what another module shows.
//
// Worth testing precisely because the coupling is invisible: nothing about MaterialModal suggests
// that saving it should alter the Proveedores filter.
import { test, expect, list, NAME, fields, clearOrphanOverlays, readTable } from '../support/fixtures.mjs';
import { TAB } from '../support/ui/modules.mjs';

/**
 * Remove a tag if a previous attempt left it behind.
 *
 * Playwright retries inside one run, but the JSON database is seeded once per run — so a test that
 * created a tag and then failed before cleaning up would poison its own retry at the very first
 * assertion. Cheap insurance, and it keeps the "does not exist yet" precondition a real assertion
 * rather than a hopeful one.
 */
async function dropTagIfPresent(page, name) {
  const tags = list(page, 'etiquetas');
  await tags.open();
  if (await tags.rows().filter({ hasText: name }).count()) await tags.delete(name);
}

/** Tag names the TagFilter dropdown currently offers, for a given module. */
async function filterOptions(module) {
  const page = module.page;
  const filter = module.pane.locator('.list-toolbar-filter').first();
  await filter.locator('.ant-select-selector').first().click();

  const dropdown = page.locator('.ant-select-dropdown:visible').last();
  await expect(dropdown.locator('.ant-select-item-option').first()).toBeVisible();
  const names = (await dropdown.locator('.ant-select-item-option').allInnerTexts())
    .map(t => t.trim());

  await filter.locator('.ant-select-selector').first().click();
  return names;
}

test('a tag invented in the Materiales modal reaches every other module at once', async ({ adminPage: page }) => {
  const tag = 'QA Propagada Material';

  await dropTagIfPresent(page, tag);

  const materiales = list(page, 'materiales');
  await materiales.open();

  // It does not exist anywhere yet.
  expect(await filterOptions(materiales)).not.toContain(tag);

  const modal = await materiales.new(/Agregar Material/i);
  await modal.text('Nombre', 'QA Material Con Etiqueta Nueva');
  await modal.number('Cantidad', 5);
  await modal.number('Precio', 4500);

  const proveedores = await modal.tab(TAB.proveedores);
  await fields.linkSupplier(proveedores, NAME.supplier.quimicos);

  // Typed, not picked — Enter creates it locally as a purple chip; it is only persisted on save.
  const etiquetas = await modal.tab(TAB.searchTags);
  await fields.addTag(etiquetas, tag);

  await modal.saveAndAnswer(false);
  await expect(materiales.row('QA Material Con Etiqueta Nueva')).toBeVisible();

  // 1. It is now offered by the filter on the module that created it …
  expect(await filterOptions(materiales)).toContain(tag);

  // 2. … and on a module that was never involved, because SearchTagsState is shared per circuit.
  const empaques = list(page, 'empaques');
  await empaques.open();
  expect(await filterOptions(empaques)).toContain(tag);

  // 3. … and it is a real row in the Search Tags module, not just a cached name.
  const tags = list(page, 'etiquetas');
  await tags.open();
  await expect(tags.row(tag)).toBeVisible();

  // And it actually filters: the new material carries it, the seeded ones do not.
  await materiales.open();
  await materiales.filterByTags(tag);
  await expect(materiales.row('QA Material Con Etiqueta Nueva')).toBeVisible();
  await expect(materiales.rows().filter({ hasText: NAME.material.sosa })).toHaveCount(0);
  await materiales.clearTagFilter();

  // Clean up both, so the rest of the suite sees the seeded dataset. The orphan clear between them
  // is required, not defensive: AntDesign leaves a content-less .ant-modal-wrap behind, and the
  // second "Confirmar eliminación" would otherwise resolve to the stale one from the first delete.
  await materiales.delete('QA Material Con Etiqueta Nueva');
  await clearOrphanOverlays(page);
  await tags.open();
  await tags.delete(tag);
});

test('the same flow through the Proveedores modal, which resolves tags on a different entity', async ({ adminPage: page }) => {
  const tag = 'QA Propagada Proveedor';

  await dropTagIfPresent(page, tag);

  const proveedores = list(page, 'proveedores');
  await proveedores.open();
  expect(await filterOptions(proveedores)).not.toContain(tag);

  const name = 'QA Proveedor Con Etiqueta Nueva';
  const modal = await proveedores.new(/Agregar Proveedor/i);
  await modal.text('Nombre', name);

  // A contact is required before the form will save.
  await modal.tab(TAB.contactos);
  await modal.root.locator('#Contacto-list-add').click();
  const contactModal = page.locator('.ant-modal-wrap').filter({
    has: page.locator('.ant-modal-title', { hasText: /Agregar Contacto/i }),
  }).first();
  await expect(contactModal).toBeVisible();
  await fields.fillText(contactModal, 'Nombre', 'Luis Mora');
  await fields.fillText(contactModal, 'Teléfono', '2777-8888');
  await page.locator('#Contacto-modal-save').click();
  const no = page.locator('#Contacto-modal-no');
  await expect(no).toBeVisible({ timeout: 10_000 });
  await no.click();
  await expect(contactModal).toBeHidden({ timeout: 10_000 });

  const etiquetas = await modal.tab(TAB.searchTags);
  await fields.addTag(etiquetas, tag);

  await modal.saveAndAnswer(false);
  await expect(proveedores.row(name)).toBeVisible();

  expect(await filterOptions(proveedores)).toContain(tag);

  const tags = list(page, 'etiquetas');
  await tags.open();
  await expect(tags.row(tag)).toBeVisible();

  await proveedores.open();
  await proveedores.delete(name);
  await clearOrphanOverlays(page);
  await tags.open();
  await tags.delete(tag);
});

// REGRESSION GUARD, and the nastiest bug this suite has caught: TagSelector used to keep its chips
// for the life of the circuit.
//
// BaseModal renders its ChildContent unconditionally — AntDesign's Modal only toggles Visible — so the
// TagSelector is never disposed, and its OnParametersSet only populated `_selected` when that list was
// EMPTY. Editing a tagged record left the chips behind; opening any other record then showed them, and
// saving that record WROTE them, because SaveAsync takes its ids from _tagSelector.ResolveAsync().
// Silent cross-contamination between records, in all six modals that embed a TagSelector.
test('a modal reopened on another record shows that record\'s tags, not the previous one\'s', async ({ adminPage: page }) => {
  const empaques = list(page, 'empaques');
  await empaques.open();

  // Bidón carries Granel; Garrafa carries nothing.
  const tagged = await empaques.edit(NAME.packing.bidon, /Actualizar Empaque/i);
  const taggedPane = await tagged.tab(TAB.searchTags);
  await expect(taggedPane.locator('.ant-tag').filter({ hasText: NAME.tag.granel })).toHaveCount(1);
  await tagged.cancel();

  const untagged = await empaques.edit(NAME.packing.garrafa, /Actualizar Empaque/i);
  const untaggedPane = await untagged.tab(TAB.searchTags);
  await expect(untaggedPane.locator('.ant-tag')).toHaveCount(0);

  // Saving must not hand Garrafa the tag it was merely displaying.
  await untagged.saveAndClose();
  const garrafa = (await readTable('empaques')).find(p => p.Name === NAME.packing.garrafa);
  expect(garrafa.SearchTagsIds).toEqual([]);

  // And the reverse direction: the tagged record keeps its tag after the untagged one was open.
  const reopened = await empaques.edit(NAME.packing.bidon, /Actualizar Empaque/i);
  const reopenedPane = await reopened.tab(TAB.searchTags);
  await expect(reopenedPane.locator('.ant-tag').filter({ hasText: NAME.tag.granel })).toHaveCount(1);
  await reopened.cancel();
});

test('an existing tag is reused rather than duplicated', async ({ adminPage: page }) => {
  const tags = list(page, 'etiquetas');
  await tags.open();
  const before = await tags.rows().count();

  // Typing the name of a tag that already exists must resolve to it, not create a second row.
  const empaques = list(page, 'empaques');
  await empaques.open();

  const name = 'QA Empaque Etiqueta Existente';
  const modal = await empaques.new(/Agregar Empaque/i);
  await modal.text('Nombre', name);
  await modal.number('Capacidad', 3);
  await modal.number('Precio', 400);

  const proveedores = await modal.tab(TAB.proveedores);
  await fields.linkSupplier(proveedores, NAME.supplier.envases);

  const etiquetas = await modal.tab(TAB.searchTags);
  await fields.addTag(etiquetas, NAME.tag.limpieza);

  await modal.saveAndAnswer(false);
  await expect(empaques.row(name)).toBeVisible();

  await tags.open();
  await tags.refresh();
  expect(await tags.rows().count()).toBe(before);
  await expect(tags.rows().filter({ hasText: NAME.tag.limpieza })).toHaveCount(1);

  await empaques.open();
  await empaques.delete(name);
});
