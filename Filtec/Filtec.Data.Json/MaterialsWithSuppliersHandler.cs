using Data.Interface;
using Data.Json.Dependency;
using Data.Json.Handlers;
using Filtec.Data.Interface;
using Prices.Calculation.Models;

namespace Filtec.Data.Json
{
    internal class MaterialsWithSuppliersHandler(FolderJson confFolderJson, IFormulasHandler formulasHandler, ISuppliersHandler suppliersHandler)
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
            return base.Update(item);
        }

        public List<MaterialSupplier> GetMaterialsSuppliers()
        {
            var materials = GetList();
            var suppliers = suppliersHandler.GetList();

            var materialSuppliers = from material in materials
                from supplier in suppliers
                where material.Suppliers.Contains(supplier.Id)
                orderby material.LogicalIdNumber, supplier.Name
                select new MaterialSupplier
                {
                    Name = supplier.Name,
                    LogicalIdNumber = material.LogicalIdNumber
                };

            var results = materialSuppliers.ToList();
            return results;
        }
    }
}