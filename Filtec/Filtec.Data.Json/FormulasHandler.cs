using Filtec.Data.Interface;
using Filtec.Data.Json.Dependency;
using Filtec.Data.Json.Handlers;
using Filtec.Models;

namespace Filtec.Data.Json;

internal class FormulasHandler(FolderJson confFolderJson)
    : HandlerWitTags<Formula>( confFolderJson, "formulas.json"), IFormulasHandler
{
    public List<Formula> GetByMaterialId(Guid materialId)
    {
        var results = Repo.Where(p => p.Materials.Any(f => f.MaterialId == materialId)).ToList();
        return results;
    }
}