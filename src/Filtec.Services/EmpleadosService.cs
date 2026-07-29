using Filtec.Data.Interface;
using Filtec.Models;
using Filtec.Services.Interface;

namespace Filtec.Services;

internal class EmpleadosService(
    IEmployeesHandler employees,
    IUserAccountsHandler accounts,
    IAusenciasHandler ausencias,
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
        if (await ausencias.IsEmployeeUsedAsync(id))
            return ServiceResult.Fail("El empleado no se puede eliminar porque tiene ausencias registradas.");

        // The linked account is cascaded inside the handler's delete transaction.
        return await employees.RemoveAsync(id)
            ? ServiceResult.Ok()
            : ServiceResult.Fail("No se pudo eliminar el empleado.");
    }

    /// <summary>
    /// Cédula is the identity check for an employee, not the name — two people genuinely share a
    /// name, but not a cédula. Compared on digits only so "1-0479-0037" and "104790037" clash.
    /// </summary>
    private async Task<ServiceResult?> DuplicateCedulaAsync(Employee employee)
    {
        var cedula = Digits(employee.Cedula);
        if (cedula.Length == 0) return null;

        var clash = (await employees.GetListAsync() ?? [])
            .Any(other => other.Id != employee.Id && Digits(other.Cedula) == cedula);

        return clash ? ServiceResult.Fail("Ya existe un empleado con esa cédula.") : null;
    }

    /// <summary>
    /// UserName has no UNIQUE constraint in either backend, and <c>GetByUserNameAsync</c> returns
    /// whichever row it finds first — so two employees sharing a login makes sign-in ambiguous.
    /// </summary>
    private async Task<ServiceResult?> DuplicateUserNameAsync(Guid employeeId, UserAccount? account)
    {
        var userName = account?.UserName?.Trim() ?? "";
        if (userName.Length == 0) return null;

        var clash = (await accounts.GetListAsync() ?? [])
            .Any(other => other.EmployeeId != employeeId
                && string.Equals(other.UserName?.Trim(), userName, StringComparison.OrdinalIgnoreCase));

        return clash ? ServiceResult.Fail("Ese nombre de usuario ya está en uso.") : null;
    }

    private static string Digits(string? value)
        => new((value ?? "").Where(char.IsDigit).ToArray());
}
