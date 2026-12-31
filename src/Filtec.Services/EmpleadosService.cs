using Filtec.Data.Interface;
using Filtec.Models;
using Filtec.Services.Interface;

namespace Filtec.Services;

internal class EmpleadosService(
    IEmployeesHandler employees,
    IUserAccountsHandler accounts,
    IAccessContext access) : IEmpleadosService
{
    // Empleados is Admin-only, and Editor satisfies CanCreate/CanEdit/CanDelete — so both halves of
    // the guard matter. This service does not inherit BaseService, so the checks are explicit.
    private const string Module = "empleados";

    public async Task<List<Employee>> GetListAsync()
    {
        var list = await employees.GetListAsync();
        var allAccounts = await accounts.GetListAsync();
        var byEmployee = allAccounts.ToDictionary(a => a.EmployeeId);

        foreach (var employee in list)
        {
            employee.ComposeName();                                   // Name is not stored — derive it
            employee.Account = byEmployee.GetValueOrDefault(employee.Id);
        }

        return list.OrderBy(e => e.Name).ToList();
    }

    public async Task<Employee?> GetAsync(Guid id)
    {
        var employee = await employees.GetAsync(id);
        if (employee is not null)
        {
            employee.ComposeName();
            employee.Account = await accounts.GetByEmployeeAsync(id);
        }
        return employee;
    }

    public async Task<ServiceResult> AddAsync(Employee employee, UserAccount? account, string? plainPassword)
    {
        var denied = await access.DenyCreateAsync(Module)
                  ?? await DuplicateCedulaAsync(employee)
                  ?? await DuplicateUserNameAsync(employee.Id, account);
        if (denied is not null) return denied;

        if (!await employees.AddAsync(employee))
            return ServiceResult.Fail("Error al guardar el empleado.");

        if (account is not null)
        {
            account.EmployeeId = employee.Id;
            account.Password = plainPassword;
            if (!await accounts.AddAsync(account))
                return ServiceResult.Fail("El empleado se guardó, pero falló la creación del acceso.");
        }

        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> UpdateAsync(Employee employee, UserAccount? account, string? plainPassword)
    {
        var denied = await access.DenyEditAsync(Module)
                  ?? await DuplicateCedulaAsync(employee)
                  ?? await DuplicateUserNameAsync(employee.Id, account);
        if (denied is not null) return denied;

        if (!await employees.UpdateAsync(employee))
            return ServiceResult.Fail("Error al actualizar el empleado.");

        var existing = await accounts.GetByEmployeeAsync(employee.Id);

        // Access disabled: drop any existing account.
        if (account is null)
        {
            if (existing is not null)
                await accounts.RemoveByEmployeeAsync(employee.Id);
            return ServiceResult.Ok();
        }

        account.EmployeeId = employee.Id;

        if (existing is null)
        {
            // Newly granted access.
            account.Password = plainPassword;
            return await accounts.AddAsync(account)
                ? ServiceResult.Ok()
                : ServiceResult.Fail("El empleado se actualizó, pero falló la creación del acceso.");
        }

        // Existing account: keep the current password unless a new one was provided.
        account.Id = existing.Id;
        account.CreateDateTime = existing.CreateDateTime;
        account.Password = string.IsNullOrEmpty(plainPassword) ? existing.Password : plainPassword;

        return await accounts.UpdateAsync(account)
            ? ServiceResult.Ok()
            : ServiceResult.Fail("El empleado se actualizó, pero falló la actualización del acceso.");
    }

    public async Task<ServiceResult> RemoveAsync(Guid id)
    {
        var denied = await access.DenyDeleteAsync(Module);
        if (denied is not null) return denied;

        // Ausencias FKs to Employees with no cascade, so the delete would fail at the DB — and the
        // old code had already deleted the account by then, leaving the employee unable to sign in.
        // This service does not derive from BaseService, so the guard is called by hand; the query
        // itself lives in EmployeesHandler like every other one.
        if (!await employees.CanBeDeletedAsync(id))
            return ServiceResult.Fail("El empleado no se puede eliminar porque tiene ausencias registradas.");

        // The linked account is cascaded inside the handler's delete transaction.
        return await employees.RemoveAsync(id)
            ? ServiceResult.Ok()
            : ServiceResult.Fail("No se pudo eliminar el empleado.");
    }

    /// <summary>
    /// Cédula is the identity check for an employee, not the name — two people genuinely share a
    /// name, but not a cédula. Compared on digits only so "1-0479-0037" and "104790037" clash, which
    /// <c>EmployeesHandler.SqlCanAddUpdate</c> does with nested REPLACEs.
    /// <para>
    /// This service is not a <c>BaseService</c> — its writes take an account and a password alongside
    /// the employee — so it calls the handler guard directly instead of overriding
    /// <c>CanAddUpdateAsync</c>.
    /// </para>
    /// </summary>
    private async Task<ServiceResult?> DuplicateCedulaAsync(Employee employee)
    {
        // A blank cédula is the form's rule, not this one: the guard's predicate would match every
        // other employee who also has none and report a clash for a field simply left empty.
        if (Digits(employee.Cedula).Length == 0) return null;

        return await employees.CanAddUpdateAsync(employee)
            ? null
            : ServiceResult.Fail("Ya existe un empleado con esa cédula.");
    }

    /// <summary>
    /// UserName has no UNIQUE constraint in the schema, so two employees sharing a login would make
    /// sign-in ambiguous — <c>doc/archive/30</c> item 14 still owns the constraint itself.
    /// <para>
    /// Reuses <c>GetByUserNameAsync</c> rather than scanning every account. On SQL that is a
    /// <c>QuerySingleOrDefault</c>, so it throws instead of answering if two rows ALREADY share a
    /// username; <c>BaseModal.HandleSave</c> turns that into a failed save with the exception logged.
    /// Failing closed is the safe direction, and this guard is what stops the state arising.
    /// </para>
    /// </summary>
    private async Task<ServiceResult?> DuplicateUserNameAsync(Guid employeeId, UserAccount? account)
    {
        var userName = account?.UserName?.Trim() ?? "";
        if (userName.Length == 0) return null;

        var existing = await accounts.GetByUserNameAsync(userName);

        // Its own account is not a clash — an employee keeping their username must still be saveable.
        return existing is not null && existing.EmployeeId != employeeId
            ? ServiceResult.Fail("Ese nombre de usuario ya está en uso.")
            : null;
    }

    private static string Digits(string? value)
        => new((value ?? "").Where(char.IsDigit).ToArray());
}
