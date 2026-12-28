# Administración: Empleados, Ausencias, Planilla

**Menu:** Administración (visible to **Admin** only)

This area is separate from pricing. It manages the people who work at the company and produces the fortnight payroll.

## Empleados

One record per employee.

| Field | Notes |
|---|---|
| Nombre, Primer Apellido, Segundo Apellido | Required |
| Cédula | Required, validated against the Costa Rican formats |
| Celular | Required |
| Salario | Required |
| Estado | Active or inactive. An inactive employee needs an exit date |
| Fecha de ingreso | Hire date, required |
| Fecha de salida | Exit date, only for inactive employees |
| CCSS reducida (6.5%) | Tick when the employee pays the reduced social-security rate |
| Habilitar acceso a Filtec Admin | Creates a login. See [Roles and Access](Roles-and-Access) |

![The Empleados list (invented sample people)](images/empleados-list.png)

## Ausencias

A record per absence: the employee (active ones only), the date, and whether it was a **full day** or a **half day**. An employee can have only one absence per date. Future dates are allowed. The employee cannot be changed after the record is created.

![The Ausencias list](images/ausencias-list.png)

## Planilla (payroll)

On the Empleados list, **Planilla** asks for a date range, which defaults to the current fortnight (the 1st to the 15th, or the 16th to month end), and then **Generar** downloads a spreadsheet.

For each employee the calculation:

1. Includes everyone who was employed during any part of the range, including people who were hired or left in the middle of it. It uses the hire and exit dates, not just the active flag.
2. Counts the calendar days of the range inside the employment window (weekends included).
3. Sums the absences that fall in that window. Worked days are the window days minus the absence days.
4. Shows the social-security rate: **10.83 %** normally, **6.5 %** for employees marked *CCSS reducida*.
5. Skips inactive employees who have no exit date, because they cannot be placed in time.

Planilla reads Empleados and Ausencias. It does not touch anything else.
