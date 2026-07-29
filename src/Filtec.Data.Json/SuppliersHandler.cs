using Filtec.Data.Interface;
using Filtec.Data.Json.Dependency;
using Filtec.Data.Json.Handlers;
using Filtec.Models;

namespace Filtec.Data.Json;

internal class SuppliersHandler(FolderJson confFolderJson) :
    HandlerWitTags<Supplier>(confFolderJson, "suppliers.json"), ISuppliersHandler
{
    protected override bool Update(Supplier item)
    {
        item.SupplierContact.ForEach(c =>
        {
            // A contact added while editing an existing supplier has never been stamped.
            if (c.CreateDateTime == default) c.CreateDateTime = DateTime.UtcNow;
            if (c.IsUpdate || c.UpdateDateTime == default) c.UpdateDateTime = DateTime.UtcNow;
        });
        return base.Update(item);
    }

    protected override bool Add(Supplier item)
    {
        // Every contact on a brand-new supplier is new, so all of them get stamped. This used to be
        // guarded by `if (c.IsUpdate)` — the Update path's condition — which is false for a new
        // contact, so they were all persisted with default(DateTime).
        item.SupplierContact.ForEach(c => c.CreateDateTime = c.UpdateDateTime = DateTime.UtcNow);
        return base.Add(item);
    }

    public Task<List<Supplier>> GetByIdsAsync(List<Guid> ids)
        => Task.FromResult(GetList().Where(c => ids.Contains(c.Id)).ToList());
}
