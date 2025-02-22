using Data.Interface;
using Data.Json.Dependency;
using Data.Json.Handlers;
using Filtec.Data.Interface;
using Filtec.Models;
using Prices.Calculation.Models;

namespace Filtec.Data.Json
{
    internal class MaterialsWithSuppliersHandler(FolderJson confFolderJson, IFormulasHandler formulasHandler)
        : HandlerWitTags<Material>(confFolderJson, "materialesWithSuppliers.json"), IMaterialsHandler
    {
        public bool CanByDeleted(Guid materialId)
        {
            var results = formulasHandler.GetList().Any(p => p.Materials.Any(f => f.MaterialId == materialId));
            return results;
        }

        public override bool Update(Material item)
        {
            item.LogicalIdNumber = GetList().Max(p => p.LogicalIdNumber) + 1;
            item.LogicalId = $"FT{item.LogicalIdNumber}";
            return base.Update(item);
        }
    }

    internal class SuppliersHandler(FolderJson confFolderJson) : HandlerWitTags<Supplier>(confFolderJson, "suppliers.json"), ISuppliersHandler
    {
        public override bool Update(Supplier item)
        {
            item.SupplierContact.ForEach(c =>
            {
                if (c.IsUpdate)
                {
                    c.UpdateDateTime =DateTime.UtcNow;
                }
            });
            return base.Update(item);
        }
    }
}