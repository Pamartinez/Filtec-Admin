// Search Tags — the smallest module, and the one whose Refrescar button does nothing.
//
// Two structural oddities to keep in mind while reading:
//   * Its BaseTable Id is "Tags", not its module key "etiquetas" (SearchTagsList.razor:6), so every
//     toolbar id is #Tags-list-*. The page object already knows; a hand-written selector would not.
//   * It is the only module with no service call behind the list. Rows come from the scoped
//     SearchTagsState singleton, seeded once per circuit by MainLayout.razor:181.
import { test, expect, list, ID, NAME, readTable } from '../support/fixtures.mjs';
import { storageStateFor } from '../support/env.mjs';
import { waitForApp } from '../support/auth.mjs';
import { BASE } from '../support/env.mjs';
import { TAB } from '../support/ui/modules.mjs';

test.describe('the list', () => {
  test('shows the seeded tags and nothing but the three timestamp columns', async ({ adminPage: page }) => {
    const tags = list(page, 'etiquetas');
    await tags.open();

    expect(await tags.headers()).toEqual(['Nombre', 'Creado', 'Actualización']);
    for (const name of Object.values(NAME.tag)) {
      await expect(tags.row(name)).toBeVisible();
    }
  });

  test('has no export and no tag filter of its own', async ({ adminPage: page }) => {
    const tags = list(page, 'etiquetas');
    await tags.open();

    // Filtering tags by tags would be circular, and there is no ExportTagsAsync on IExportService.
    // No Ver either — SearchTagsList wires OnEdit but not OnView, so ListToolbar omits the button.
    expect(await tags.availableActions()).toEqual(['add', 'edit', 'delete', 'refresh']);
    await expect(page.locator('#Tags-list-export')).toHaveCount(0);
  });

  test('a row toggles selection, which drives Actualizar and Borrar', async ({ adminPage: page }) => {
    const tags = list(page, 'etiquetas');
    await tags.open();

    await tags.select(NAME.tag.limpieza);
    expect(await tags.isSelected(NAME.tag.limpieza)).toBe(true);
    await expect(tags.button('edit')).toBeEnabled();
    await expect(tags.button('delete')).toBeEnabled();

    // Clicking the selected row deselects it — BaseTable.razor's OnRow toggles.
    await tags.deselect(NAME.tag.limpieza);
    expect(await tags.isSelected(NAME.tag.limpieza)).toBe(false);
    await expect(tags.button('edit')).toBeDisabled();
    await expect(tags.button('delete')).toBeDisabled();
  });
});

test.describe('creating a tag', () => {
  test('refuses an empty name', async ({ adminPage: page }) => {
    const tags = list(page, 'etiquetas');
    await tags.open();

    const modal = await tags.new(/Agregar Etiqueta/i);
    const errors = (await modal.saveExpectingErrors()).join(' ');
    // SearchTagFormModel's message has no trailing period, unlike every other model.
    expect(errors).toMatch(/el campo es requerido/i);

    await modal.cancel();
  });

  test('saves, offers to add another, and both answers behave', async ({ adminPage: page }) => {
    const tags = list(page, 'etiquetas');
    await tags.open();

    const first = 'QA Etiqueta Uno';
    const second = 'QA Etiqueta Dos';

    const modal = await tags.new(/Agregar Etiqueta/i);
    await modal.text('Nombre', first);

    // "Sí" keeps the modal open with a cleared form, so a second tag can be typed straight away.
    // Polled: saveAndAnswer returns as soon as it clicks Sí, and ResetForm lands a SignalR
    // round-trip later — reading the input straight away catches it mid-flight.
    await modal.saveAndAnswer(true);
    await expect(async () => {
      expect(await modal.value('Nombre')).toBe('');
    }).toPass({ timeout: 10_000 });

    await modal.text('Nombre', second);
    await modal.saveAndAnswer(false);

    await expect(tags.row(first)).toBeVisible();
    await expect(tags.row(second)).toBeVisible();

    await tags.delete(first);
    await tags.delete(second);
  });
});

test('renaming a tag persists', async ({ adminPage: page }) => {
  const tags = list(page, 'etiquetas');
  await tags.open();

  const original = 'QA Etiqueta Original';
  const renamed = 'QA Etiqueta Renombrada';

  const add = await tags.new(/Agregar Etiqueta/i);
  await add.text('Nombre', original);
  await add.saveAndAnswer(false);
  await expect(tags.row(original)).toBeVisible();

  const edit = await tags.edit(original);
  expect(await edit.value('Nombre')).toBe(original);
  await edit.text('Nombre', renamed);
  await edit.saveAndClose();

  await expect(tags.row(renamed)).toBeVisible();
  await expect(tags.rows().filter({ hasText: original })).toHaveCount(0);

  // Reopening reads back the stored value rather than a cached form.
  const reopened = await tags.edit(renamed);
  expect(await reopened.value('Nombre')).toBe(renamed);
  await reopened.cancel();

  await tags.delete(renamed);
});

test('backing out of the delete confirmation leaves the tag alone', async ({ adminPage: page }) => {
  const tags = list(page, 'etiquetas');
  await tags.open();

  const message = await tags.askDelete(NAME.tag.granel);
  expect(message).toContain(NAME.tag.granel);

  await tags.cancelDelete();
  await expect(tags.row(NAME.tag.granel)).toBeVisible();
});

// REGRESSION GUARD. Deleting a tag has to unlink it from every module that carried it.
//
// SQL: SearchTagsHandler.SqlDelete listed only four of the six link tables — Packings_SearchTags and
// Presentaciones_SearchTags arrived with the newer modules and were never added — so deleting a tag
// held by an empaque or a presentación raised an FK violation that ExecuteTransactionAsync swallowed
// into a bare "Error al eliminar el registro."
//
// JSON (what this suite runs on) has no FKs, so the same gap failed differently and more quietly:
// the tag row vanished and every item kept a dangling id in SearchTagsIds.
//
// The unlink is asserted against the persisted JSON, not against the modals' chips: TagSelector keeps
// its `_selected` list across opens (BaseModal renders ChildContent unconditionally, so the component
// is never disposed, and OnParametersSet only fills `_selected` when it is empty). Reopening the modal
// therefore shows the chips of whatever was edited last, which says nothing about what is stored.
test('deleting a tag unlinks it from the empaque and the presentación that carried it', async ({ adminPage: page }) => {
  const tag = 'QA Etiqueta Compartida';

  const tags = list(page, 'etiquetas');
  await tags.open();
  if (await tags.rows().filter({ hasText: tag }).count()) await tags.delete(tag);

  const add = await tags.new(/Agregar Etiqueta/i);
  await add.text('Nombre', tag);
  await add.saveAndAnswer(false);

  const tagId = (await readTable('searchtags')).find(t => t.Name === tag)?.Id;
  expect(tagId, 'the new tag should have been persisted').toBeTruthy();

  // Attach it to an empaque (Packings_SearchTags) …
  const empaques = list(page, 'empaques');
  await empaques.open();
  const empaque = await empaques.edit(NAME.packing.garrafa, /Actualizar Empaque/i);
  await empaque.tab(TAB.searchTags);
  await empaque.addTag(tag);
  await empaque.saveAndClose();

  // … and to a presentación (Presentaciones_SearchTags), alongside the tag it already had.
  const presentaciones = list(page, 'presentaciones');
  await presentaciones.open();
  const presentacion = await presentaciones.edit(NAME.presentacion.desengrasante20, /Actualizar Presentación/i);
  await presentacion.tab(TAB.searchTags);
  await presentacion.addTag(tag);
  await presentacion.saveAndClose();

  // Precondition, not decoration: if the links never landed, the cascade below proves nothing.
  const empaqueBefore = (await readTable('empaques')).find(p => p.Name === NAME.packing.garrafa);
  const presentacionBefore = (await readTable('presentaciones'))
    .find(p => p.Name === NAME.presentacion.desengrasante20);
  expect(empaqueBefore.SearchTagsIds).toContain(tagId);
  expect(presentacionBefore.SearchTagsIds).toContain(tagId);

  // The delete itself must succeed — no "Error al eliminar el registro."
  await tags.open();
  await tags.delete(tag);

  // And the id has to be gone from both, with the presentación's own tag left untouched.
  const empaqueAfter = (await readTable('empaques')).find(p => p.Name === NAME.packing.garrafa);
  const presentacionAfter = (await readTable('presentaciones'))
    .find(p => p.Name === NAME.presentacion.desengrasante20);
  expect(empaqueAfter.SearchTagsIds).not.toContain(tagId);
  expect(presentacionAfter.SearchTagsIds).not.toContain(tagId);
  expect(presentacionAfter.SearchTagsIds).toContain(ID.tag.industrial);
});

// REGRESSION GUARD. SearchTagsList's LoadData used to have its reload commented out, so Refrescar
// spun the skeleton and re-selected the first row without ever re-reading the service. Because
// SearchTagsState is scoped per circuit and seeded once by MainLayout, a tag created in another
// session stayed invisible until a full page reload.
//
// Two contexts are the only way to see this: within one circuit, adding a tag updates the state
// directly, which masks a missing reload entirely.
test('Refrescar picks up a tag created in another session', async ({ browser, adminPage: page }) => {
  const tags = list(page, 'etiquetas');
  await tags.open();

  const outOfBand = 'QA Etiqueta Externa';

  // A second, independent session creates the tag.
  const other = await browser.newContext({ storageState: storageStateFor('admin') });
  try {
    const otherPage = await other.newPage();
    await otherPage.goto(BASE, { waitUntil: 'domcontentloaded' });
    await waitForApp(otherPage);

    const otherTags = list(otherPage, 'etiquetas');
    await otherTags.open();
    const modal = await otherTags.new(/Agregar Etiqueta/i);
    await modal.text('Nombre', outOfBand);
    await modal.saveAndAnswer(false);
    await expect(otherTags.row(outOfBand)).toBeVisible();

    // Back in the first session: Refrescar re-reads the service and surfaces it.
    await tags.refresh();
    await expect(tags.row(outOfBand)).toBeVisible({ timeout: 10_000 });
  } finally {
    await other.close();
  }

  // Clean up: this tag is really persisted now, and the rest of the suite expects the seeded three.
  await tags.delete(outOfBand);
});
