using Filtec.Data.Interface;
using Filtec.Data.Json.Dependency;
using Filtec.Data.Json.Handlers;
using Filtec.Models;

namespace Filtec.Data.Json;

internal class AusenciasHandler(FolderJson confFolderJson)
    : Handler<Ausencia>(confFolderJson, "ausencias.json"), IAusenciasHandler
{
    public Task<bool> IsEmployeeUsedAsync(Guid employeeId)
        => Task.FromResult(Repo.Any(a => a.EmployeeId == employeeId));
}
