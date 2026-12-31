using Filtec.Data.Interface;
using Filtec.Data.Json.Handlers;
using Filtec.Data.Json.Store;
using Filtec.Models;

namespace Filtec.Data.Json;

internal class PackingHandler(JsonStore store) : HandlerWithTags<Packing>(store), IPackingHandler
{
    public Task<List<SupplierInfo>> GetSuppliersAsync() => SupplierInfosAsync(p => p.Suppliers);

    protected override bool IsReferenced(JsonSession session, Guid id)
        => session.Table<Presentacion>().Any(p => p.PackingId == id);

    protected override void ArrangeChildren(Packing item)
    {
        base.ArrangeChildren(item);
        item.Suppliers.Sort();
    }
}
