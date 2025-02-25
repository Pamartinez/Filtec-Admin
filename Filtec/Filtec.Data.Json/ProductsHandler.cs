using Filtec.Data.Interface;
using Filtec.Data.Json.Dependency;
using Filtec.Data.Json.Handlers;
using Filtec.Models;

namespace Filtec.Data.Json;

internal class ProductsHandler(FolderJson confFolderJson, ISuppliersHandler suppliersHandler)
    : HandlerWitTags<Product>(confFolderJson, "productos.json"), IProductsHandler
{
    public override bool Update(Product item)
    {
        item.LogicalIdNumber = GetList().Max(p => p.LogicalIdNumber) + 1;
        return base.Update(item);
    }

    public List<ProductSupplier> GetSuppliers()
    {
        var products = GetList();
        var suppliers = suppliersHandler.GetList();

        var materialSuppliers = from product in products
            from supplier in suppliers
            where product.Suppliers.Contains(supplier.Id)
            orderby product.LogicalIdNumber, supplier.Name
            select new ProductSupplier
            {
                Name = supplier.Name,
                LogicalIdNumber = product.LogicalIdNumber
            };

        var results = materialSuppliers.ToList();
        return results;
    }
}