using Filtec.Data.Interface;
using Filtec.Data.Json.Dependency;
using Filtec.Data.Json.Handlers;
using Filtec.Models;

namespace Filtec.Data.Json;

internal class PresentacionesHandler(FolderJson confFolderJson)
    : HandlerWitTags<Presentacion>(confFolderJson, "presentaciones.json"), IPresentacionesHandler
{
    public Task<bool> IsPackingUsedAsync(Guid packingId)
        => Task.FromResult(Repo.Any(p => p.PackingId == packingId));

    public Task<bool> IsFormulaUsedAsync(Guid formulaId)
        => Task.FromResult(Repo.Any(p => p.FormulaId == formulaId));
}
