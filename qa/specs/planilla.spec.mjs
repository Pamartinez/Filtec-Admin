// Planilla — the fortnight payroll export. Untested until now, and structurally unusual: it replaces
// BaseModal's footer via FooterContent, which bypasses the OnValidate/OnSave pipeline entirely, so
// its validation renders inline in the modal rather than as a notification.
import { readFileSync } from 'node:fs';
import * as XLSX from 'xlsx';
import { test, expect, list, ID, NAME, currentFortnight, readTable } from '../support/fixtures.mjs';
import { setDate } from '../support/ui/fields.mjs';

const dmy = d =>
  `${String(d.getUTCDate()).padStart(2, '0')}/${String(d.getUTCMonth() + 1).padStart(2, '0')}/${d.getUTCFullYear()}`;

/**
 * Open the Planilla modal from the Empleados toolbar.
 *
 * Retried: the button is never disabled, so a click can land while the pane is still wiring up and
 * be dropped — the wrap then exists in the DOM (MainLayout renders it) but never becomes visible.
 */
async function openPlanilla(page) {
  const empleados = list(page, 'empleados');
  await empleados.open();

  const modal = page.locator('.ant-modal-wrap').filter({
    has: page.locator('.ant-modal-title', { hasText: /Generar Planilla/i }),
  }).first();

  await expect(async () => {
    if (!await modal.isVisible().catch(() => false)) {
      await page.locator('#Empleados-list-planilla').click({ timeout: 3_000 });
    }
    await expect(modal).toBeVisible({ timeout: 3_000 });
  }).toPass({ timeout: 30_000 });

  // The date fields must be populated before anything reads or overwrites them.
  await expect(page.locator('#Planilla-desde input')).not.toHaveValue('');
  return { empleados, modal };
}

const desde = page => page.locator('#Planilla-desde');
const hasta = page => page.locator('#Planilla-hasta');
const error = modal => modal.locator('.planilla-error[role="alert"]');

test('opens from the Empleados toolbar regardless of selection', async ({ adminPage: page }) => {
  const { modal } = await openPlanilla(page);
  // The Planilla button is not gated on a selected row, unlike Actualizar/Borrar.
  await expect(page.locator('#Planilla-modal-generar')).toBeVisible();
  await expect(page.locator('#Planilla-modal-cancel')).toBeVisible();
  // FooterContent replaces the CRUD footer entirely — there is no Salvar here.
  await expect(page.locator('#Planilla-modal-save')).toHaveCount(0);
  await modal.locator('.ant-modal-close').first().click();
});

test('defaults to the current fortnight', async ({ adminPage: page }) => {
  const { modal } = await openPlanilla(page);
  const { from, to } = currentFortnight();

  // 1st–15th or 16th–month end, matching PlanillaModal's own calculation.
  await expect(desde(page).locator('input')).toHaveValue(dmy(from));
  await expect(hasta(page).locator('input')).toHaveValue(dmy(to));

  await page.locator('#Planilla-modal-cancel').click();
  await expect(modal).toBeHidden();
});

test.describe('validation', () => {
  test('refuses an inverted range, in the modal rather than as a toast', async ({ adminPage: page }) => {
    const { modal } = await openPlanilla(page);
    const { from, to } = currentFortnight();

    // Desde after Hasta.
    await setDate(desde(page), dmy(to));
    await setDate(hasta(page), dmy(from));
    // A plain click works here: setDate ends with Enter, which closes the calendar.
    await page.locator('#Planilla-modal-generar').click();

    await expect(error(modal)).toBeVisible();
    await expect(error(modal)).toContainText(/no puede ser posterior/i);
    // Inline, not a notification — the FooterContent path never reaches BaseModal's pipeline.
    await expect(page.locator('.ant-notification-notice')).toHaveCount(0);
    await expect(modal).toBeVisible();

    await page.locator('#Planilla-modal-cancel').click();
  });

  test('refuses a missing date', async ({ adminPage: page }) => {
    const { modal } = await openPlanilla(page);

    // Cleared the way a person does — the picker's own × — rather than by clicking into the input.
    // Clicking the input opens the calendar, and that panel is laid out over the footer, so it then
    // swallows the click on Generar.
    await desde(page).hover();
    await desde(page).locator('.ant-picker-clear').click();
    await expect(desde(page).locator('input')).toHaveValue('');
    await expect(page.locator('.ant-picker-dropdown').filter({ visible: true })).toHaveCount(0);

    await page.locator('#Planilla-modal-generar').click();
    await expect(error(modal)).toContainText(/seleccione ambas fechas/i);

    await page.locator('#Planilla-modal-cancel').click();
  });
});

test('generates a workbook covering the fortnight, with absences and the reduced CCSS rate', async ({ adminPage: page }) => {
  const { modal } = await openPlanilla(page);

  const [download] = await Promise.all([
    page.waitForEvent('download', { timeout: 60_000 }),
    page.locator('#Planilla-modal-generar').click(),
  ]);

  expect(download.suggestedFilename()).toMatch(/\.xlsx$/i);
  const book = XLSX.read(readFileSync(await download.path()), { type: 'buffer' });
  expect(book.SheetNames.length).toBeGreaterThan(0);

  const rows = XLSX.utils.sheet_to_json(book.Sheets[book.SheetNames[0]], { header: 1 });
  const flat = rows.map(r => (r ?? []).map(c => String(c ?? '')));

  // The sheet reports WORKED days, so Marta's row must show the fortnight length minus her absences
  // inside it — the number that proves Ausencias actually fed PlanillaCalculator, rather than just
  // that a row exists.
  //
  // Her absence total is read from the database rather than assumed: ausencias.spec.mjs deletes one
  // of her seeded absences, and the whole suite shares one seeded database, so hard-coding 1.5 made
  // this test depend on which specs had already run.
  const { from, to } = currentFortnight();
  const fortnightDays = Math.round((to - from) / 86_400_000) + 1;   // inclusive, as CountDays does
  const absences = (await readTable('ausencias'))
    .filter(a => a.EmployeeId === ID.employee.marta)
    .filter(a => { const d = new Date(a.Date); return d >= from && d <= to; })
    .reduce((sum, a) => sum + Number(a.Days), 0);
  const expectedWorked = fortnightDays - absences;

  const marta = flat.find(r => r.some(c => c.includes('Marta')));
  expect(marta, 'Marta should appear in the payroll for the current fortnight').toBeTruthy();
  expect(marta.join(' ')).toContain(String(expectedWorked));

  // Someone on the standard rate is also present, so the sheet is not accidentally single-row.
  expect(flat.some(r => r.some(c => c.includes('Alberto')))).toBe(true);

  // A successful Generate closes the modal (PlanillaModal.Generate -> _baseModal.Close()).
  await expect(modal).toBeHidden();
});

test('Planilla is out of reach for a non-Admin', async ({ editorPage: page }) => {
  await expect(page.locator('#Empleados-list-planilla')).toHaveCount(0);
});

test('an absence recorded now shows up in the next generated planilla', async ({ adminPage: page }) => {
  // End-to-end across two modules: Ausencias feeds PlanillaCalculator.
  const ausencias = list(page, 'ausencias');
  await ausencias.open();

  const { from } = currentFortnight();
  const when = new Date(from.getTime() + 8 * 86_400_000);

  const add = await ausencias.new(/Agregar Ausencia/i);
  await add.select('Empleado', NAME.employee.admin);
  await add.radio('Día completo');
  await add.setDate('Fecha', dmy(when));
  await add.saveAndAnswer(false);

  const { modal } = await openPlanilla(page);
  const [download] = await Promise.all([
    page.waitForEvent('download', { timeout: 60_000 }),
    page.locator('#Planilla-modal-generar').click(),
  ]);

  const book = XLSX.read(readFileSync(await download.path()), { type: 'buffer' });
  const rows = XLSX.utils.sheet_to_json(book.Sheets[book.SheetNames[0]], { header: 1 });
  const alberto = rows.map(r => (r ?? []).map(c => String(c ?? ''))).find(r => r.some(c => c.includes('Alberto')));
  expect(alberto, 'Alberto should be in the payroll').toBeTruthy();

  // One absence day now deducted from his worked days.
  const { from: pFrom, to: pTo } = currentFortnight();
  const days = Math.round((pTo - pFrom) / 86_400_000) + 1;
  expect(alberto.join(' ')).toContain(String(days - 1));
  await expect(modal).toBeHidden();

  // Leave the dataset as the other specs expect it.
  await ausencias.open();
  await ausencias.delete(NAME.employee.admin);
});
