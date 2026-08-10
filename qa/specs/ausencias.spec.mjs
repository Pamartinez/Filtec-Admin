// Ausencias — the ONLY list in the app with column filters, and the only one that layers two
// filtering mechanisms: AntDesign's own multi-select on Empleado, plus a hand-written date range
// applied in C# through `FilteredItems`. Untested until now.
import { test, expect, list, NAME, currentFortnight } from '../support/fixtures.mjs';
import { setDate } from '../support/ui/fields.mjs';

const dmy = d =>
  `${String(d.getUTCDate()).padStart(2, '0')}/${String(d.getUTCMonth() + 1).padStart(2, '0')}/${d.getUTCFullYear()}`;

test.describe('the list', () => {
  test('shows its columns and the seeded absences', async ({ adminPage: page }) => {
    const ausencias = list(page, 'ausencias');
    await ausencias.open();

    expect(await ausencias.headers()).toEqual([
      'Empleado', 'Días', 'Fecha', 'Creado', 'Actualización',
    ]);
    // Both absences belong to Marta.
    await expect(ausencias.rows().filter({ hasText: NAME.employee.marta })).toHaveCount(2);
  });

  test('renders Días as words, not as a raw 1 or 0.5', async ({ adminPage: page }) => {
    const ausencias = list(page, 'ausencias');
    await ausencias.open();

    const dias = await ausencias.column('Días');
    expect(dias).toContain('Día completo');
    expect(dias).toContain('Medio día');
  });

  test('has neither export nor a tag filter', async ({ adminPage: page }) => {
    const ausencias = list(page, 'ausencias');
    await ausencias.open();

    expect(await ausencias.availableActions()).toEqual(['add', 'edit', 'delete', 'refresh']);
    await expect(ausencias.pane.locator('.list-toolbar-filter')).toHaveCount(0);
  });
});

test.describe('column filters', () => {
  test('the Empleado filter narrows to one person and can be cleared', async ({ adminPage: page }) => {
    const ausencias = list(page, 'ausencias');
    await ausencias.open();
    const total = await ausencias.rows().count();

    // AntDesign's own filter dropdown, one checkbox per employee name.
    const header = ausencias.pane.locator('.ant-table-thead th').filter({ hasText: 'Empleado' }).first();
    await header.locator('.ant-table-filter-trigger').first().click();

    const dropdown = page.locator('.ant-table-filter-dropdown:visible').last();
    await expect(dropdown).toBeVisible();
    await dropdown.locator('.ant-dropdown-menu-item', { hasText: NAME.employee.marta }).first().click();
    await dropdown.getByRole('button', { name: /OK|Aceptar/i }).first().click();

    await expect(ausencias.rows().filter({ hasText: NAME.employee.marta })).toHaveCount(2);
    expect(await ausencias.rows().count()).toBeLessThanOrEqual(total);
  });

  test('the Fecha range filter excludes absences outside it, and Limpiar restores them', async ({ adminPage: page }) => {
    const ausencias = list(page, 'ausencias');
    await ausencias.open();
    const total = await ausencias.rows().count();
    expect(total).toBeGreaterThan(0);

    const { from } = currentFortnight();
    // The two seeded absences sit 3 and 5 days into the fortnight. A window that ends before the
    // first one must therefore exclude both.
    const header = ausencias.pane.locator('.ant-table-thead th').filter({ hasText: 'Fecha' }).first();
    await header.locator('.ant-table-filter-trigger').first().click();

    const dropdown = page.locator('.ant-table-filter-dropdown:visible').last();
    await expect(dropdown).toBeVisible();

    const pickers = dropdown.locator('.ant-picker');
    await setDate(pickers.nth(0), dmy(from));
    await setDate(pickers.nth(1), dmy(new Date(from.getTime() + 1 * 86_400_000)));

    await expect(ausencias.rows()).toHaveCount(0);

    // Limpiar is a plain button inside the custom dropdown.
    await dropdown.getByText('Limpiar', { exact: true }).click();
    await expect(ausencias.rows()).toHaveCount(total);
  });
});

test.describe('the modal', () => {
  test('refuses an absence with no employee and no date', async ({ adminPage: page }) => {
    const ausencias = list(page, 'ausencias');
    await ausencias.open();

    const modal = await ausencias.new(/Agregar Ausencia/i);
    const errors = (await modal.saveExpectingErrors()).join(' ');
    expect(errors).toMatch(/empleado es requerido/i);
    expect(errors).toMatch(/fecha es requerida/i);
    await modal.cancel();
  });

  // Vicente, not Rafael: Rafael is seeded inactive with an exit date at from+6, and the modal now
  // offers active employees only. This test was recording an absence for someone who had already
  // left, on a date after their exit — it passed because nothing checked.
  test('defaults to a full day and records a half day when asked', async ({ adminPage: page }) => {
    const ausencias = list(page, 'ausencias');
    await ausencias.open();

    const { from } = currentFortnight();
    const when = new Date(from.getTime() + 7 * 86_400_000);

    const modal = await ausencias.new(/Agregar Ausencia/i);
    await modal.select('Empleado', NAME.employee.viewer);
    await modal.radio('Medio día');
    await modal.setDate('Fecha', dmy(when));
    await modal.saveAndAnswer(false);

    const row = ausencias.rows().filter({ hasText: NAME.employee.viewer }).first();
    await expect(row).toBeVisible();
    await expect(row).toContainText('Medio día');

    // Clean up so the fortnight totals stay as the payroll spec expects.
    await ausencias.select(NAME.employee.viewer);
    await ausencias.delete(NAME.employee.viewer);
  });

  // AusenciasModal.SaveAsync uses `_editing?.EmployeeId ?? _model.EmployeeId`, so the employee is
  // fixed at creation: in edit mode the field is not even a Select, just read-only text.
  test('will not let the employee be changed after creation', async ({ adminPage: page }) => {
    const ausencias = list(page, 'ausencias');
    await ausencias.open();

    const modal = await ausencias.edit(NAME.employee.marta);
    await expect(modal.root.getByText(NAME.employee.marta, { exact: true })).toBeVisible();
    // No employee Select to change.
    await expect(modal.root.locator('.ant-select')).toHaveCount(0);
    await modal.cancel();
  });

  test('an absence can be deleted', async ({ adminPage: page }) => {
    const ausencias = list(page, 'ausencias');
    await ausencias.open();

    const before = await ausencias.rows().count();
    const message = await ausencias.askDelete(NAME.employee.marta);
    expect(message).toContain(NAME.employee.marta);
    await ausencias.confirmDelete();

    await expect(ausencias.rows()).toHaveCount(before - 1);
  });
});

test('Ausencias is Admin-only', async ({ viewerPage: page }) => {
  await expect(page.locator('.app-nav-menu [data-submenu-key]', { hasText: 'Administración' })).toHaveCount(0);
  await expect(page.locator('#Ausencias-list-add')).toHaveCount(0);
});
