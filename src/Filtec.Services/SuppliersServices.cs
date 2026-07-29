using Filtec.Data.Interface;
using Filtec.Models;
using Filtec.Services.BaseServices;
using Filtec.Services.Interface;

namespace Filtec.Services;

internal class SuppliersServices(
    ISuppliersHandler handler,
    IMaterialsHandler materialsHandler,
    IPackingHandler   packingHandler,
    IProductsHandler  productsHandler,
    IAccessContext    access)
    : BaseServiceWitTags<Supplier, ISuppliersHandler>(handler, access), ISuppliersServices
{
    public async Task<List<Supplier>> GetByIdsAsync(List<Guid> ids) => !ids.Any() ? [] : await Handler.GetByIdsAsync(ids);

    // Blocked while a material, an empaque or a producto lists the supplier — one link table each,
    // so the check spans three handlers instead of a single query.
    public override async Task<bool> CanByDeletedAsync(Guid id)
    {
        var results = await Task.WhenAll(
            materialsHandler.IsSupplierUsedAsync(id),
            packingHandler.IsSupplierUsedAsync(id),
            productsHandler.IsSupplierUsedAsync(id));
        return !results.Any(r => r);
    }

    public override string CanDeleteMessage => "El proveedor está siendo utilizado y no puede eliminarse.";

    protected override string DuplicateNameMessage => "Ya existe un proveedor con ese nombre.";
}
