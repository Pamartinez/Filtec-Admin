using Data.Interface;
using Data.Json.Dependency;
using Data.Json.Handlers;
using Prices.Calculation.Models;

namespace Data.Json
{
    internal class FormulasHandler(FolderJson confFolderJson)
        : BaseHandlerWithTags<Formula>( confFolderJson, "formulas.json"), IFormulasHandler
    {
        public List<Formula> GetByMaterialId(Guid materialId)
        {
            var results = Repo.Where(p => p.Materials.Any(f => f.MaterialId == materialId)).ToList();
            return results;
        }
    }
}