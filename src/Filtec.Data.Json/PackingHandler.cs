using Filtec.Data.Interface;
using Filtec.Data.Json.Dependency;
using Filtec.Data.Json.Handlers;
using Filtec.Models;

namespace Filtec.Data.Json;

internal class PackingHandler(
    FolderJson              confFolderJson,
    ISuppliersHandler       suppliersHandler,
    IPresentacionesHandler  presentacionesHandler)
    : HandlerWitTags<Packing>(confFolderJson, "empaques.json"), IPackingHandler
{
    // Matches the SQL side, which counts Presentaciones rows using this packing.
    public async Task<bool> CanBeDeletedAsync(Guid packingId)
        => !await presentacionesHandler.IsPackingUsedAsync(packingId);

    public Task<bool> IsSupplierUsedAsync(Guid supplierId)
        => Task.FromResult(Repo.Any(p => p.Suppliers.Contains(supplierId)));

    public async Task<List<SupplierInfo>> GetSuppliersAsync()
    {
        var packings  = GetList();
        var suppliers = await suppliersHandler.GetListAsync();

        return (from packing  in packings
                from supplier in suppliers
                where packing.Suppliers.Contains(supplier.Id)
                orderby packing.Name, supplier.Name
                select new SupplierInfo
                {
                    Id           = packing.Id,
                    Name         = packing.Name,
                    SupplierName = supplier.Name
                }).ToList();
    }
}
