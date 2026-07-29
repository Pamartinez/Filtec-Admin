// Empleados — the most heavily validated modal in the app (cédula format, conditional exit date, a
// whole access block gated behind a checkbox) and, until now, entirely untested through the UI.
//
// Admin-only: AccessPolicy confines the Administración area to AccessLevel.Admin.
import { test, expect, list, NAME, ROLES, readTable } from '../support/fixtures.mjs';

const CEDULA_HINT = /formato válido/i;

test.describe('the list', () => {
  test('shows all twelve columns', async ({ adminPage: page }) => {
    const empleados = list(page, 'empleados');
    await empleados.open();

    expect(await empleados.headers()).toEqual([
      'Nombre', 'Cédula', 'Celular', 'Salario', 'Estado', 'Fecha de ingreso', 'Fecha de salida',
      'Acceso', 'Usuario', 'Nivel', 'Creado', 'Actualización',
    ]);
  });

  test('reports access, user and level for accounts, and dashes for those without', async ({ adminPage: page }) => {
    const empleados = list(page, 'empleados');
    await empleados.open();

    // The four QA accounts each map to one employee.
    expect(await empleados.cell(NAME.employee.admin, 'Acceso')).toBe('Sí');
    expect(await empleados.cell(NAME.employee.admin, 'Usuario')).toBe(ROLES.admin.user);
    expect(await empleados.cell(NAME.employee.admin, 'Nivel')).toBe('Admin');
    expect(await empleados.cell(NAME.employee.viewer, 'Nivel')).toBe('Viewer');
    // AccessLevel.Catalogo is displayed with its accent, unlike the enum name.
    expect(await empleados.cell(NAME.employee.catalogo, 'Nivel')).toBe('Catálogo');

    // Marta has no account at all.
    expect(await empleados.cell(NAME.employee.marta, 'Acceso')).toBe('No');
    expect(await empleados.cell(NAME.employee.marta, 'Usuario')).toBe('—');
    expect(await empleados.cell(NAME.employee.marta, 'Nivel')).toBe('—');
  });

  test('shows Estado, and only an inactive employee has an exit date', async ({ adminPage: page }) => {
    const empleados = list(page, 'empleados');
    await empleados.open();

    expect(await empleados.cell(NAME.employee.marta, 'Estado')).toBe('Activo');
    expect(await empleados.cell(NAME.employee.marta, 'Fecha de salida')).toBe('—');

    expect(await empleados.cell(NAME.employee.rafael, 'Estado')).toBe('Inactivo');
    expect(await empleados.cell(NAME.employee.rafael, 'Fecha de salida')).not.toBe('—');
  });

  test('has no export button', async ({ adminPage: page }) => {
    const empleados = list(page, 'empleados');
    await empleados.open();
    // Payroll leaves via the Planilla modal instead; the toolbar itself offers no Exportar.
    expect(await empleados.availableActions()).toEqual(['add', 'edit', 'delete', 'refresh']);
    await expect(page.locator('#Empleados-list-planilla')).toBeVisible();
  });
});

test.describe('validation', () => {
  test('an empty form reports every required field', async ({ adminPage: page }) => {
    const empleados = list(page, 'empleados');
    await empleados.open();

    const modal = await empleados.new(/Agregar Empleado/i);
    const errors = (await modal.saveExpectingErrors()).join(' ');

    expect(errors).toMatch(/nombre/i);
    expect(errors).toMatch(/apellido/i);
    expect(errors).toMatch(/cédula/i);
    expect(errors).toMatch(/celular/i);
    expect(errors).toMatch(/salario/i);
    expect(errors).toMatch(/fecha de ingreso/i);

    await modal.cancel();
  });

  test('rejects a malformed cédula and accepts both national and DIMEX shapes', async ({ adminPage: page }) => {
    const empleados = list(page, 'empleados');
    await empleados.open();

    const modal = await empleados.new(/Agregar Empleado/i);
    // Celular is left blank on purpose, so the save is always refused and the modal stays open. That
    // isolates the rule under test: a successful save would close the modal and create a record,
    // which is not what "the cédula is now acceptable" should mean.
    await modal.fill({
      Nombre: 'QA', 'Primer Apellido': 'Prueba', 'Segundo Apellido': 'Cédula', Salario: 500000,
    });
    await modal.setDate('Fecha de ingreso', '01/02/2024');

    // Too short / wrong shape.
    await modal.cedula('12345');
    let errors = (await modal.saveExpectingErrors()).join(' ');
    expect(errors).toMatch(CEDULA_HINT);
    expect(errors).toMatch(/celular/i);          // the deliberate blocker is also reported

    // A valid national id clears that particular complaint, while Celular still blocks the save.
    await modal.cedula('1-0479-0037');
    errors = (await modal.saveExpectingErrors()).join(' ');
    expect(errors).not.toMatch(CEDULA_HINT);
    expect(errors).toMatch(/celular/i);

    // A DIMEX number is equally acceptable.
    await modal.cedula('155-815958029');
    errors = (await modal.saveExpectingErrors()).join(' ');
    expect(errors).not.toMatch(CEDULA_HINT);

    await modal.cancel();
  });

  test('an inactive employee must be given an exit date', async ({ adminPage: page }) => {
    const empleados = list(page, 'empleados');
    await empleados.open();

    const modal = await empleados.new(/Agregar Empleado/i);
    await modal.fill({
      Nombre: 'QA', 'Primer Apellido': 'Sin', 'Segundo Apellido': 'Salida',
      Celular: '8888-1111', Salario: 400000,
    });
    await modal.cedula('1-0479-0037');
    await modal.setDate('Fecha de ingreso', '01/02/2024');
    await modal.select('Estado', 'Inactivo');

    const errors = (await modal.saveExpectingErrors()).join(' ');
    expect(errors).toMatch(/fecha de salida es requerida/i);

    await modal.cancel();
  });

  test('the exit date is disabled while the employee is active', async ({ adminPage: page }) => {
    const empleados = list(page, 'empleados');
    await empleados.open();

    const modal = await empleados.new(/Agregar Empleado/i);
    const exit = modal.datePicker('Fecha de salida').locator('input').first();
    await expect(exit).toBeDisabled();

    await modal.select('Estado', 'Inactivo');
    await expect(exit).toBeEnabled();

    await modal.cancel();
  });

  test('the access block only demands credentials once it is enabled', async ({ adminPage: page }) => {
    const empleados = list(page, 'empleados');
    await empleados.open();

    const modal = await empleados.new(/Agregar Empleado/i);
    // Salario left blank on purpose so the save is always refused and the modal stays open — see the
    // cédula test for why proving absence of an error must not be done by letting the save succeed.
    await modal.fill({
      Nombre: 'QA', 'Primer Apellido': 'Con', 'Segundo Apellido': 'Acceso', Celular: '8888-2222',
    });
    await modal.cedula('1-0479-0037');
    await modal.setDate('Fecha de ingreso', '01/02/2024');

    // Disabled: the credential fields are not demanded, only the deliberate blocker.
    let errors = (await modal.saveExpectingErrors()).join(' ');
    expect(errors).toMatch(/salario/i);
    expect(errors).not.toMatch(/usuario es requerido|contraseña es requerida|acceso es requerido/i);

    // Enabled: now all of them are demanded.
    await modal.checkbox('Habilitar acceso a Filtec Admin', true);
    errors = (await modal.saveExpectingErrors()).join(' ');
    expect(errors).toMatch(/usuario es requerido/i);
    expect(errors).toMatch(/contraseña es requerida/i);
    expect(errors).toMatch(/acceso es requerido/i);

    await modal.cancel();
  });

  test('the two passwords must match', async ({ adminPage: page }) => {
    const empleados = list(page, 'empleados');
    await empleados.open();

    const modal = await empleados.new(/Agregar Empleado/i);
    await modal.fill({
      Nombre: 'QA', 'Primer Apellido': 'Pass', 'Segundo Apellido': 'Mismatch',
      Celular: '8888-3333', Salario: 600000,
    });
    await modal.cedula('1-0479-0037');
    await modal.setDate('Fecha de ingreso', '01/02/2024');
    await modal.checkbox('Habilitar acceso a Filtec Admin', true);
    await modal.text('Usuario', 'qa_mismatch');
    await modal.text('Contraseña', 'primera');
    await modal.text('Confirmar contraseña', 'segunda');
    await modal.select('Acceso', 'Viewer');

    const errors = (await modal.saveExpectingErrors()).join(' ');
    expect(errors).toMatch(/no coinciden/i);

    await modal.cancel();
  });
});

test.describe('editing', () => {
  test('pre-fills the stored values, including the composed name parts', async ({ adminPage: page }) => {
    const empleados = list(page, 'empleados');
    await empleados.open();

    const modal = await empleados.edit(NAME.employee.marta);
    expect(await modal.value('Nombre')).toBe('Marta');
    expect(await modal.value('Primer Apellido')).toBe('Delgado');
    expect(await modal.value('Segundo Apellido')).toBe('Pérez');
    expect(await modal.value('Cédula')).toBe('1-1005-0233');
    await modal.cancel();
  });

  // Documented product decision, asserted rather than left implicit: UserAccount.Password is stored
  // in plaintext and EmpleadosModal pre-fills it into both password fields on edit so the eye toggle
  // can reveal it. If that ever changes, this test is the reminder that a hashing migration is due.
  test('pre-fills the stored plaintext password on an account holder', async ({ adminPage: page }) => {
    const empleados = list(page, 'empleados');
    await empleados.open();

    const modal = await empleados.edit(NAME.employee.viewer);
    expect(await modal.value('Usuario')).toBe(ROLES.viewer.user);
    expect(await modal.value('Contraseña')).toBe(ROLES.viewer.password);
    expect(await modal.value('Confirmar contraseña')).toBe(ROLES.viewer.password);
    await modal.cancel();
  });

  test('going from inactive back to active clears the exit date', async ({ adminPage: page }) => {
    const empleados = list(page, 'empleados');
    await empleados.open();

    const modal = await empleados.edit(NAME.employee.rafael);
    const exit = modal.datePicker('Fecha de salida').locator('input').first();
    expect(await exit.inputValue()).not.toBe('');

    await modal.select('Estado', 'Activo');
    await expect(exit).toHaveValue('');
    await expect(exit).toBeDisabled();

    await modal.cancel();
  });

  test('abandoning an edit changes nothing', async ({ adminPage: page }) => {
    const empleados = list(page, 'empleados');
    await empleados.open();

    const modal = await empleados.edit(NAME.employee.marta);
    await modal.text('Nombre', 'QA Descartado');
    await modal.cancel();

    await expect(empleados.row(NAME.employee.marta)).toBeVisible();
    await expect(empleados.rows().filter({ hasText: 'QA Descartado' })).toHaveCount(0);
  });
});

test('creating an employee without access, then deleting them', async ({ adminPage: page }) => {
  const empleados = list(page, 'empleados');
  await empleados.open();

  const full = 'QA Nuevo Empleado Prueba';
  const modal = await empleados.new(/Agregar Empleado/i);
  await modal.fill({
    Nombre: 'QA', 'Primer Apellido': 'Nuevo', 'Segundo Apellido': 'Empleado Prueba',
    Celular: '8888-9999', Salario: 725000,
  });
  await modal.cedula('1-0479-0037');
  await modal.setDate('Fecha de ingreso', '15/03/2024');
  await modal.saveAndAnswer(false);

  // Name is composed from the three parts on save (Employee.ComposeName).
  await expect(empleados.row(full)).toBeVisible();
  expect(await empleados.cell(full, 'Acceso')).toBe('No');
  expect(await empleados.cell(full, 'Estado')).toBe('Activo');

  await empleados.refresh();
  await expect(empleados.row(full)).toBeVisible();

  await empleados.delete(full);
});

// The linked account is a child row: deleting the employee must take it with them, in one transaction.
// This moved out of EmpleadosService (which deleted the account first, before a delete that could still
// fail) and into the handler — EmployeesHandler.SqlDelete in SQL, an override of Remove in JSON.
test('deleting an employee takes their account with them', async ({ adminPage: page }) => {
  const empleados = list(page, 'empleados');
  await empleados.open();

  const full = 'QA Empleado Con Acceso';
  const user = 'qa_con_acceso';

  const modal = await empleados.new(/Agregar Empleado/i);
  await modal.fill({
    Nombre: 'QA', 'Primer Apellido': 'Empleado', 'Segundo Apellido': 'Con Acceso',
    Celular: '8888-1212', Salario: 690000,
  });
  await modal.cedula('1-0479-0037');
  await modal.setDate('Fecha de ingreso', '01/02/2024');
  await modal.checkbox('Habilitar acceso a Filtec Admin', true);
  await modal.text('Usuario', user);
  await modal.text('Contraseña', 'qa_con_acceso');
  await modal.text('Confirmar contraseña', 'qa_con_acceso');
  await modal.select('Acceso', 'Viewer');
  await modal.saveAndAnswer(false);

  await expect(empleados.row(full)).toBeVisible();
  expect(await empleados.cell(full, 'Usuario')).toBe(user);

  const employeeId = (await readTable('empleados')).find(e => e.Name === full)?.Id;
  expect((await readTable('useraccounts')).some(a => a.EmployeeId === employeeId)).toBe(true);

  await empleados.delete(full);

  // No orphan account left behind — that row would keep a working login for a deleted person.
  expect((await readTable('useraccounts')).some(a => a.EmployeeId === employeeId)).toBe(false);
});

// REGRESSION GUARD. Ausencias.EmployeeId FKs to Employees with no cascade, and RemoveAsync used to
// delete the employee's UserAccount *first* — so deleting an employee who had absences failed at the
// DB, reported a bare "No se pudo eliminar el empleado", and left the employee on screen with their
// login already destroyed. Marta carries two seeded absences.
test('an employee with absences cannot be deleted', async ({ adminPage: page }) => {
  const empleados = list(page, 'empleados');
  await empleados.open();

  const error = await empleados.deleteExpectingRefusal(NAME.employee.marta);
  expect(error).toMatch(/ausencias/i);

  // Still listed, and her absences are untouched. Not a fixed count: ausencias.spec.mjs deletes one
  // of her two seeded absences and runs before this file, so only "she still has some" is stable.
  await expect(empleados.row(NAME.employee.marta)).toBeVisible();

  const ausencias = list(page, 'ausencias');
  await ausencias.open();
  expect(await ausencias.rows().filter({ hasText: NAME.employee.marta }).count()).toBeGreaterThan(0);
});

test('Empleados is unreachable for every level except Admin', async ({ editorPage: page }) => {
  await expect(page.locator('.app-nav-menu [data-submenu-key]', { hasText: 'Administración' })).toHaveCount(0);
  await expect(page.locator('#Empleados-list-add')).toHaveCount(0);
});
