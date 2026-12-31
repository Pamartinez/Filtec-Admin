using Filtec.Data.Interface;
using Filtec.Data.Json.Handlers;
using Filtec.Data.Json.Store;
using Filtec.Models;

namespace Filtec.Data.Json;

internal class SuppliersHandler(JsonStore store) : HandlerWithTags<Supplier>(store), ISuppliersHandler
{
    public Task<List<Supplier>> GetByIdsAsync(List<Guid> ids)
        => Task.FromResult(Arranged(Store.Load<Supplier>().Where(supplier => ids.Contains(supplier.Id))));

    protected override bool IsReferenced(JsonSession session, Guid id)
        => session.Table<Material>().Any(m => m.Suppliers.Contains(id))
        || session.Table<Packing>().Any(p => p.Suppliers.Contains(id))
        || session.Table<Product>().Any(p => p.Suppliers.Contains(id));

    protected override void Cascade(JsonSession session, Guid id)
    {
        session.Modify<Material>().ForEach(m => m.Suppliers.Remove(id));
        session.Modify<Packing>().ForEach(p => p.Suppliers.Remove(id));
        session.Modify<Product>().ForEach(p => p.Suppliers.Remove(id));
    }

    protected override void Prepare(Supplier item)
    {
        var now = DateTime.UtcNow;
        item.SupplierContact.ForEach(contact =>
        {
            contact.SupplierId = item.Id;
            if (!contact.IsUpdate) contact.CreateDateTime = now;
            contact.UpdateDateTime = now;
        });
    }

    protected override void ArrangeChildren(Supplier item)
    {
        base.ArrangeChildren(item);
        item.SupplierContact = item.SupplierContact.OrderBy(c => c.Name, NameComparer).ToList();
    }
}
