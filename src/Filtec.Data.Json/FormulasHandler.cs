using Filtec.Data.Interface;
using Filtec.Data.Json.Dependency;
using Filtec.Data.Json.Handlers;
using Filtec.Models;

namespace Filtec.Data.Json;

internal class FormulasHandler(FolderJson confFolderJson)
    : HandlerWitTags<Formula>( confFolderJson, "formulas.json"), IFormulasHandler
{
    public Task<List<Formula>> GetByMaterialIdAsync(Guid materialId)
        => Task.FromResult(Repo.Where(p => p.Materials.Any(f => f.MaterialId == materialId)).ToList());
}
