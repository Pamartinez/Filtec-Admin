// One continuous session: an Admin onboards an employee, records an absence, and runs the payroll.
//
// This is the only chain that touches Administración, and the only one where the output is arithmetic
// nobody can see on screen — PlanillaCalculator prorates the pay period, subtracts absences and
// applies one of two CCSS rates, and the result exists only inside a downloaded workbook. The module
// specs check the screens; this checks that the numbers survive the whole way through.
import { test, expect, list, NAME, currentFortnight } from '../../support/fixtures.mjs';

test.describe.configure({ timeout: 6 * 60_000 });

const CCSS_STANDARD = 0.1083;
const CCSS_REDUCED  = 0.065;

/**
 * The Planilla sheet, addressed by its own column headers.
 *
 * The header is on row 5, not row 1 — rows 1-3 carry the title and the two editable CCSS rate
 * parameters that every deduction cell references. Reading by header name rather than by index keeps
 * this test honest if a column is inserted.
 */
async function planillaSheet(download) {
  const { readFileSync } = await import('node:fs');
  const XLSX = await import('xlsx');
  const book = XLSX.read(readFileSync(await download.path()), { type: 'buffer' });
  const rows = XLSX.utils.sheet_to_json(book.Sheets['Planilla'], { header: 1 })
    .map(r => (r ?? []).map(c => (typeof c === 'number' ? c : String(c ?? '').trim())));

  const headerIndex = rows.findIndex(r => r.includes('Nombre') && r.includes('Salario Mensual'));
  expect(headerIndex, 'the Planilla sheet should have a header row').toBeGreaterThanOrEqual(0);
  const header = rows[headerIndex];

  /** One employee's row as { columnName: value }. */
  const rowFor = who => {
    const row = rows.slice(headerIndex + 1).find(r => r.some(c => String(c).includes(who)));
    if (!row) return null;
    return Object.fromEntries(header.map((h, i) => [h, row[i]]).filter(([h]) => h));
  };

  return { rows, header, rowFor, all: rows.flat().map(String).join(' | ') };
}

test('an Admin hires someone, records a half day, and runs the fortnight payroll', async ({ adminPage: page }) => {
  const NAME_FIRST = 'Rosa';
  const LAST_1     = 'Quesada';
  const LAST_2     = 'Vargas';
  const FULL       = `${NAME_FIRST} ${LAST_1} ${LAST_2}`;
  const SALARY     = 480000;

  const empleados = list(page, 'empleados');
  const ausencias = list(page, 'ausencias');

  const { from } = currentFortnight();
  // Hired at the very start of the pay period so the whole fortnight is worked — no proration to
  // reason about on top of the absence.
  const hireDate = new Date(from.getTime());

  // ── 1. Hire her, with reduced CCSS so the payroll has to pick the 6.5 % rate ───────────────────
  await empleados.open();
  const add = await empleados.new(/Agregar Empleado/i);
  await add.text('Nombre', NAME_FIRST);
  await add.text('Primer Apellido', LAST_1);
  await add.text('Segundo Apellido', LAST_2);
  await add.cedula('1-0479-0037');
  await add.text('Celular', '8888-7777');
  await add.number('Salario', SALARY);
  await add.setDate('Fecha de ingreso', hireDate);
  await add.checkbox('CCSS reducida (6.5%)', true);
  await add.saveAndAnswer(false);

  await expect(empleados.row(FULL)).toBeVisible();
  // No access was enabled, so she has no login — the Acceso column says so.
  expect(await empleados.cell(FULL, 'Acceso')).toBe('No');
  expect(await empleados.cell(FULL, 'Estado')).toBe('Activo');

  // ── 2. Record a half day inside the current fortnight ─────────────────────────────────────────
  await ausencias.open();
  const absence = await ausencias.new(/Agregar Ausencia/i);
  await absence.select('Empleado', FULL);
  await absence.radio('Medio día');
  const absenceDate = new Date(from.getTime() + 2 * 86_400_000);
  await absence.setDate('Fecha', absenceDate);
  await absence.saveAndAnswer(false);

  await expect(ausencias.row(FULL)).toBeVisible();
  expect(await ausencias.cell(FULL, 'Días')).toMatch(/medio día/i);

  // ── 3. Run the payroll for the fortnight that contains both ───────────────────────────────────
  await empleados.open();
  await empleados.button('planilla').click();

  const planilla = page.locator('.ant-modal-wrap:visible').filter({
    has: page.locator('.ant-modal-title', { hasText: /Planilla/i }),
  }).first();
  await expect(planilla).toBeVisible();

  // The dates default to the current fortnight, which is exactly the window we placed things in.
  const [download] = await Promise.all([
    page.waitForEvent('download', { timeout: 90_000 }),
    page.locator('#Planilla-modal-generar').click(),
  ]);
  expect(download.suggestedFilename()).toMatch(/\.xlsx$/i);

  // FooterContent replaces the CRUD footer, and Generate() closes the modal itself on success.
  await expect(planilla).toBeHidden({ timeout: 15_000 });

  // ── 4. What the workbook actually carries ─────────────────────────────────────────────────────
  //
  // Only two numeric columns are literal values: Salario Mensual and Días laborados. Every derived
  // money column — Salario diario, Subtotal, Deducciones, Salario quincenal a pagar — is written as an
  // Excel formula referencing the editable CCSS rate cells in rows 2-3, and the file carries no
  // computed result for them. So the payroll arithmetic is NOT verifiable from the export; only Excel
  // resolves it. Días laborados is therefore the one number that proves the absence reached the
  // calculation, and it is the one this test leans on.
  const { all, rowFor, rows } = await planillaSheet(download);
  expect(all).toContain(FULL);

  const row = rowFor(FULL);
  expect(row, 'the new employee should have a payroll row').toBeTruthy();
  expect(row['Salario Mensual']).toBeCloseTo(SALARY, 0);
  expect(String(row['Celular'])).toContain('8888-7777');

  // The seeded staff worked the whole period; Rosa was hired on day one and lost half a day, so she
  // is exactly 0.5 short of whatever the fortnight holds.
  const fullPeriod = Number(rowFor(NAME.employee.admin)['Días laborados']);
  expect(fullPeriod).toBeGreaterThan(0);
  expect(Number(row['Días laborados'])).toBeCloseTo(fullPeriod - 0.5, 5);

  // Both CCSS rates are offered as sheet parameters, which is what the formulas point at. Stored
  // negative because they are deductions.
  const params = rows.slice(0, 5).flat().filter(c => typeof c === 'number');
  expect(params).toContainEqual(-CCSS_STANDARD);
  expect(params).toContainEqual(-CCSS_REDUCED);

  // ── 5. Clean up: the absence first, since it points at her ────────────────────────────────────
  await ausencias.open();
  await ausencias.delete(FULL);
  await empleados.open();
  await empleados.delete(FULL);
});
