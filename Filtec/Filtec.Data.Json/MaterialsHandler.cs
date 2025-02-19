using Data.Interface;
using Data.Json.Dependency;
using Data.Json.Handlers;
using Prices.Calculation.Models;

namespace Filtec.Data.Json
{
    internal class MaterialsWithSuppliersHandler(FolderJson confFolderJson)
        : HandlerWitTags<Material>(confFolderJson, "materialesWithSuppliers.json"), IMaterialsHandler
    {
        public bool CanByDeleted(Guid materialId)
        {
            //var results = formulasHandler.GetList().Any(p => p.Suppliers.Any(f => f.MaterialId == materialId));
            //return results;
            return false;
        }
    }
}