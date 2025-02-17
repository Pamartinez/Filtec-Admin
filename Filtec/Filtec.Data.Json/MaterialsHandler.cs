using Data.Json.Dependency;
using Data.Json.Handlers;
using Filtec.Data.Interface;
using Filtec.Models;

namespace Filtec.Data.Json
{
    internal class MaterialsWithSuppliersHandler(FolderJson confFolderJson)
        : HandlerWitTags<MaterialWithSuppliers>(confFolderJson, "materialesWithSuppliers.json"), IMaterialsWithSuppliersHandler
    {
        public bool CanByDeleted(Guid materialId)
        {
            //var results = formulasHandler.GetList().Any(p => p.Suppliers.Any(f => f.MaterialId == materialId));
            //return results;
            return null;
        }
    }
}