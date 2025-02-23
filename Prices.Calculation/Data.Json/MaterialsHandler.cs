using Data.Interface;
using Data.Json.Dependency;
using Data.Json.Handlers;
using Prices.Calculation.Models;

namespace Data.Json
{
    internal class MaterialsHandler(FolderJson confFolderJson, IFormulasHandler formulasHandler)
        : HandlerWitTags<Material>(confFolderJson, "materiales.json"), IMaterialsHandler
    {
        public bool CanByDeleted(Guid materialId)
        {
            var results = formulasHandler.GetList().Any(p => p.Materials.Any(f => f.MaterialId == materialId));
            return results;
        }

        public List<MaterialSupplier> GetMaterialsSuppliers()
        {
            return new List<MaterialSupplier>();
        }
    }
}