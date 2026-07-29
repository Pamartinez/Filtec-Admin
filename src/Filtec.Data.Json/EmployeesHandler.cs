using Filtec.Data.Interface;
using Filtec.Data.Json.Dependency;
using Filtec.Data.Json.Handlers;
using Filtec.Models;

namespace Filtec.Data.Json;

internal class EmployeesHandler(FolderJson confFolderJson, IUserAccountsHandler accounts)
    : Handler<Employee>(confFolderJson, "empleados.json"), IEmployeesHandler
{
    // Mirrors the SQL cascade: the 1:1 account never outlives its employee.
    public override async Task<bool> RemoveAsync(Guid id)
    {
        await accounts.RemoveByEmployeeAsync(id);
        return await base.RemoveAsync(id);
    }
}
