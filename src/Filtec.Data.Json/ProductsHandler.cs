using Filtec.Data.Interface;
using Filtec.Data.Json.Dependency;
using Filtec.Data.Json.Handlers;
using Filtec.Models;

namespace Filtec.Data.Json;

internal class ProductsHandler(FolderJson confFolderJson, ISuppliersHandler suppliersHandler)
    : HandlerWitTags<Product>(confFolderJson, "productos.json"), IProductsHandler
{
    public Task<bool> IsSupplierUsedAsync(Guid supplierId)
        => Task.FromResult(Repo.Any(p => p.Suppliers.Contains(supplierId)));

    public async Task<List<SupplierInfo>> GetSuppliersAsync()
    {
        var products  = GetList();
        var suppliers = await suppliersHandler.GetListAsync();

        return (from product  in products
                from supplier in suppliers
                where product.Suppliers.Contains(supplier.Id)
                orderby product.Name, supplier.Name
                select new SupplierInfo
                {
                    Id           = product.Id,
                    Name         = product.Name,
                    SupplierName = supplier.Name
                }).ToList();
    }
}
