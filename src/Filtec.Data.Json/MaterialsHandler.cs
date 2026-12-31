using Filtec.Data.Interface;
using Filtec.Data.Json.Handlers;
using Filtec.Data.Json.Store;
using Filtec.Models;

namespace Filtec.Data.Json;

internal class MaterialsHandler(JsonStore store) : HandlerWithTags<Material>(store), IMaterialsHandler
{
    public Task<List<SupplierInfo>> GetSuppliersAsync() => SupplierInfosAsync(m => m.Suppliers);

    protected override bool IsReferenced(JsonSession session, Guid id)
        => session.Table<Formula>().Any(f => f.Materials.Any(m => m.MaterialId == id));

    protected override void ArrangeChildren(Material item)
    {
        base.ArrangeChildren(item);
        item.Suppliers.Sort();
    }
}
