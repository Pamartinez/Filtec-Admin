using Filtec.Data.Interface;
using Filtec.Data.Json.Dependency;
using Filtec.Data.Json.Handlers;
using Filtec.Models;

namespace Filtec.Data.Json;

internal class MaterialsHandler(FolderJson confFolderJson, IFormulasHandler formulasHandler, ISuppliersHandler suppliersHandler)
    : HandlerWitTags<Material>(confFolderJson, "materiales.json"), IMaterialsHandler
{
    public async Task<bool> CanByDeletedAsync(Guid materialId)
        => !(await formulasHandler.GetListAsync()).Any(f => f.Materials.Any(m => m.MaterialId == materialId));

    public Task<bool> IsSupplierUsedAsync(Guid supplierId)
        => Task.FromResult(Repo.Any(m => m.Suppliers.Contains(supplierId)));

    public async Task<List<SupplierInfo>> GetSuppliersAsync()
    {
        var materials = GetList();
        var suppliers = await suppliersHandler.GetListAsync();

        return (from material in materials
                from supplier in suppliers
                where material.Suppliers.Contains(supplier.Id)
                orderby material.Name, supplier.Name
                select new SupplierInfo
                {
                    Id           = material.Id,
                    Name         = material.Name,
                    SupplierName = supplier.Name
                }).ToList();
    }
}
