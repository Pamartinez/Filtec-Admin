// Proveedores — the module with the most hand-written validation and the only nested contacts grid.
//
// Three things here exist nowhere else in the app:
//   * Working hours through a third-party TimePicker (TimepickerUI.Blazor) bridged via "hh:mm tt"
//     strings, because that picker binds strings rather than TimeSpan.
//   * A day-of-week checkbox set persisted as a CSV string of English day names.
//   * ContactModal's cross-field rule — a contact needs a phone OR an email, not necessarily both.
//
// Its Dias / De / Hasta columns are also the ones that used to sort as rendered text ("3 dias",
// "7:00 AM"); they are bound via Property with a CustomCell now, so they sort by value.
import { test, expect, list, NAME, IN_USE, fields } from '../support/fixtures.mjs';
import { TAB } from '../support/ui/modules.mjs';

const num = s => Number(String(s).replace(/[^\d,.-]/g, '').replace(/\./g, '').replace(',', '.'));

/** Minutes since midnight from a rendered "7:00 a. m." / "4:00 p. m." cell. */
function minutes(cell) {
  const [, h, m, mer] = /(\d{1,2}):(\d{2})\s*([ap])/i.exec(cell.replace(/ /g, ' ')) ?? [];
  let hour = Number(h) % 12;
  if (mer.toLowerCase() === 'p') hour += 12;
  return hour * 60 + Number(m);
}

test.describe('the list', () => {
  test('shows each supplier with its contact count, days and hours', async ({ adminPage: page }) => {
    const proveedores = list(page, 'proveedores');
    await proveedores.open();

    expect(await proveedores.headers()).toEqual([
      'Nombre', 'Contactos', 'Dias', 'De', 'Hasta', 'Creado', 'Actualización',
    ]);

    // Químicos del Valle has two contacts, Mon–Fri, 07:00–16:00.
    expect(num(await proveedores.cell(NAME.supplier.quimicos, 'Contactos'))).toBe(2);
    expect(await proveedores.cell(NAME.supplier.quimicos, 'Dias')).toMatch(/5/);
    expect(minutes(await proveedores.cell(NAME.supplier.quimicos, 'De'))).toBe(7 * 60);
    expect(minutes(await proveedores.cell(NAME.supplier.quimicos, 'Hasta'))).toBe(16 * 60);

    // Distribuidora Poás works two days only.
    expect(await proveedores.cell(NAME.supplier.distribuidora, 'Dias')).toMatch(/2/);
  });

  test('Dias sorts by count and De sorts chronologically', async ({ adminPage: page }) => {
    const proveedores = list(page, 'proveedores');
    await proveedores.open();

    // Day counts are 5, 6 and 2 — as text, "5 dias" would precede "6 dias" would precede "2 dias".
    await proveedores.sortBy('Dias');
    const dias = (await proveedores.column('Dias')).map(num);
    expect(dias).toEqual([...dias].sort((a, b) => a - b));

    // Start times are 07:00, 08:00 and 09:00 — all AM here, so text order would accidentally agree;
    // the end times (16:00, 17:00, 15:00) are the ones a string sort gets wrong.
    await proveedores.sortBy('Hasta');
    const hasta = (await proveedores.column('Hasta')).map(minutes);
    expect(hasta).toEqual([...hasta].sort((a, b) => a - b));
  });

  test('Refrescar keeps the active tag filter instead of silently showing everything', async ({ adminPage: page }) => {
    const proveedores = list(page, 'proveedores');
    await proveedores.open();

    // Only Químicos del Valle carries Industrial.
    await proveedores.filterByTags(NAME.tag.industrial);
    await expect(proveedores.row(NAME.supplier.quimicos)).toBeVisible();
    await expect(proveedores.rows().filter({ hasText: NAME.supplier.distribuidora })).toHaveCount(0);

    // ProveedoresList used to have two LoadData overloads, and Refrescar called the parameterless
    // one — which passed [] and quietly dropped the filter.
    await proveedores.refresh();
    await expect(proveedores.row(NAME.supplier.quimicos)).toBeVisible();
    await expect(proveedores.rows().filter({ hasText: NAME.supplier.distribuidora })).toHaveCount(0);

    await proveedores.clearTagFilter();
    await expect(proveedores.row(NAME.supplier.distribuidora)).toBeVisible();
  });
});

test.describe('validation', () => {
  test('an empty form is refused', async ({ adminPage: page }) => {
    const proveedores = list(page, 'proveedores');
    await proveedores.open();

    const modal = await proveedores.new(/Agregar Proveedor/i);
    const errors = (await modal.saveExpectingErrors()).join(' ');
    expect(errors).toMatch(/nombre es requerido/i);
    // Days default to Mon–Fri, so the missing piece is a contact, not a day.
    expect(errors).toMatch(/al menos un contacto/i);

    await modal.cancel();
  });

  test('a supplier needs at least one working day', async ({ adminPage: page }) => {
    const proveedores = list(page, 'proveedores');
    await proveedores.open();

    const modal = await proveedores.new(/Agregar Proveedor/i);
    await modal.text('Nombre', 'QA Proveedor Sin Días');

    // Uncheck the five defaults. The labels are localised, so drive the checkboxes positionally.
    const boxes = modal.root.locator('.ant-checkbox-wrapper');
    for (let i = 0; i < await boxes.count(); i++) {
      const box = boxes.nth(i);
      if (await box.locator('.ant-checkbox-checked').count()) await box.click();
    }

    const errors = (await modal.saveExpectingErrors()).join(' ');
    expect(errors).toMatch(/al menos un día/i);

    await modal.cancel();
  });

  // NOT COVERED YET, deliberately left out rather than faked: the "hora De debe ser menor que la
  // hora Hasta" rule (ProveedorModal:149-154) needs the working-hours pickers driven, and those are
  // TimepickerUI.Blazor — `tp-ui-input` fields whose panel renders into a native <dialog>. The
  // fields.setTime helper targets AntDesign's `.ant-picker-*` panel and can never match them, and
  // typing into the input does not fire ValueChanged, so the value never reaches the model. A first
  // draft of this test called setTime behind an `if (await de.count())` guard, which meant it
  // asserted nothing and passed — exactly the silent-pass the rewrite existed to remove. Covering it
  // properly needs a TimepickerUI-specific helper.
  test.fixme('the closing time must be later than the opening time', async () => {});
});

test.describe('contacts', () => {
  // REGRESSION GUARD. The grid used to bind RowKey = SupplierId, and every contact of one supplier
  // carries the same one — so AntDesign saw two rows under a single key and rendered only the last.
  // Químicos del Valle showed "Sofía Bermúdez" twice and never showed "Rodrigo Alfaro", i.e. a saved
  // contact was invisible in the only UI that can edit or delete it, while the list's own Contactos
  // column correctly read 2. Keyed on the row's own values now.
  test('both stored contacts are listed in the nested grid', async ({ adminPage: page }) => {
    const proveedores = list(page, 'proveedores');
    await proveedores.open();

    const modal = await proveedores.edit(NAME.supplier.quimicos);
    const contactos = await modal.tab(TAB.contactos);

    await expect(contactos.locator('tr.ant-table-row')).toHaveCount(2);
    await expect(contactos.locator('tr.ant-table-row').filter({ hasText: 'Rodrigo Alfaro' })).toHaveCount(1);
    await expect(contactos.locator('tr.ant-table-row').filter({ hasText: 'Sofía Bermúdez' })).toHaveCount(1);
  });

  test('a contact needs a phone or an email', async ({ adminPage: page }) => {
    const proveedores = list(page, 'proveedores');
    await proveedores.open();

    const modal = await proveedores.edit(NAME.supplier.quimicos);
    await modal.tab(TAB.contactos);

    // Neither phone nor email — ContactModal's cross-field rule fires.
    await modal.root.locator('#Contacto-list-add').click();
    const contactModal = page.locator('.ant-modal-wrap').filter({
      has: page.locator('.ant-modal-title', { hasText: /Agregar Contacto/i }),
    }).first();
    await expect(contactModal).toBeVisible();

    await fields.fillText(contactModal, 'Nombre', 'QA Contacto Incompleto');
    await page.locator('#Contacto-modal-save').click();

    const notice = page.locator('.ant-notification-notice').first();
    await expect(notice).toBeVisible({ timeout: 10_000 });
    await expect(notice).toContainText(/teléfono o correo/i);

    await page.locator('#Contacto-modal-cancel').click();
    await modal.cancel();
  });

  test('an invalid email is rejected even when a phone is present', async ({ adminPage: page }) => {
    const proveedores = list(page, 'proveedores');
    await proveedores.open();

    const modal = await proveedores.edit(NAME.supplier.envases);
    await modal.tab(TAB.contactos);

    await modal.root.locator('#Contacto-list-add').click();
    const contactModal = page.locator('.ant-modal-wrap').filter({
      has: page.locator('.ant-modal-title', { hasText: /Agregar Contacto/i }),
    }).first();
    await expect(contactModal).toBeVisible();

    await fields.fillText(contactModal, 'Nombre', 'QA Contacto Correo Malo');
    await fields.fillText(contactModal, 'Teléfono', '2222-3333');
    await fields.fillText(contactModal, 'Correo', 'no-es-un-correo');
    await page.locator('#Contacto-modal-save').click();

    const notice = page.locator('.ant-notification-notice').first();
    await expect(notice).toBeVisible({ timeout: 10_000 });
    await expect(notice).toContainText(/formato correcto/i);

    await page.locator('#Contacto-modal-cancel').click();
    await modal.cancel();
  });
});

test('creating a supplier with one contact, then deleting it', async ({ adminPage: page }) => {
  const proveedores = list(page, 'proveedores');
  await proveedores.open();

  const name = 'QA Insumos del Sur';

  const modal = await proveedores.new(/Agregar Proveedor/i);
  await modal.text('Nombre', name);
  // No Descripción here on purpose: fillTextArea presses Tab to commit, which moves focus onto the
  // "De" TimepickerUI field — and that opens its clock in a native <dialog> that covers the
  // Contactos tab, making Agregar unclickable. Not what this test is about.

  await modal.tab(TAB.contactos);
  await modal.root.locator('#Contacto-list-add').click();
  const contactModal = page.locator('.ant-modal-wrap').filter({
    has: page.locator('.ant-modal-title', { hasText: /Agregar Contacto/i }),
  }).first();
  await expect(contactModal).toBeVisible();
  await fields.fillText(contactModal, 'Nombre', 'Ana Vargas');
  await fields.fillText(contactModal, 'Teléfono', '2600-1234');
  await page.locator('#Contacto-modal-save').click();

  // ContactModal is a BaseModal with the default AutoReset=false, so a successful *add* does not
  // close it — the footer swaps to "¿Desea agregar otro?" and waits for Sí/No.
  const no = page.locator('#Contacto-modal-no');
  await expect(no).toBeVisible({ timeout: 10_000 });
  await no.click();
  await expect(contactModal).toBeHidden({ timeout: 10_000 });

  await modal.saveAndAnswer(false);

  await expect(proveedores.row(name)).toBeVisible();
  await proveedores.refresh();
  await expect(proveedores.row(name)).toBeVisible();
  expect(num(await proveedores.cell(name, 'Contactos'))).toBe(1);

  // Nothing references it, so it deletes.
  await proveedores.delete(name);
});

test('a supplier in use by a material cannot be deleted', async ({ adminPage: page }) => {
  const proveedores = list(page, 'proveedores');
  await proveedores.open();

  // Químicos del Valle supplies three materials.
  await proveedores.askDelete(IN_USE.supplier);
  await proveedores.confirmDelete();
  const error = await proveedores.expectDeleteRefused(IN_USE.supplier);
  expect(error).toMatch(/utilizado|no puede eliminarse/i);
});

test('a Viewer can read suppliers but not change them', async ({ viewerPage: page }) => {
  const proveedores = list(page, 'proveedores');
  await proveedores.open();

  expect(await proveedores.availableActions()).toEqual(['refresh', 'export']);
  await expect(proveedores.row(NAME.supplier.quimicos)).toBeVisible();
});
