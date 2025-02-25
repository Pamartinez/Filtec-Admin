using Filtec.Data.Interface;
using Filtec.Data.Json.Dependency;
using Filtec.Data.Json.Handlers;
using Filtec.Models;

namespace Filtec.Data.Json;

internal class SuppliersHandler(FolderJson confFolderJson) : 
    HandlerWitTags<Supplier>(confFolderJson, "suppliers.json"), ISuppliersHandler
{
    public override bool Update(Supplier item)
    {
        item.SupplierContact.ForEach(c =>
        {
            if (c.IsUpdate)
            {
                c.UpdateDateTime = DateTime.UtcNow;
            }
        });
        return base.Update(item);
    }

    public override bool Add(Supplier item)
    {
        item.SupplierContact.ForEach(c =>
        {
            if (c.IsUpdate)
            {
               c.CreateDateTime = c.UpdateDateTime = DateTime.UtcNow;
            }
        });
        return base.Add(item);
    }

    public List<Supplier> GeList(List<Guid> ids)
    {
        var results = GetList().Where(c => ids.Contains(c.Id)).ToList();
        return results;
    }
}