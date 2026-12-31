using Filtec.Data.Interface.Handlers;
using Filtec.Data.Json.Store;
using Filtec.Models;
using Filtec.Models.BaseItems;

namespace Filtec.Data.Json.Handlers;

internal abstract class HandlerWithTags<T>(JsonStore store) : Handler<T>(store), IHandlerWitTags<T>
    where T : BaseItemWithTags
{
    public Task<List<Guid>> GetAllTagsAsync()
        => Task.FromResult(Store.Load<T>().SelectMany(item => item.SearchTagsIds).Distinct().Order().ToList());

    public Task<List<T>> GetListAsync(List<Guid> tags)
        => tags.Count == 0
            ? GetListAsync()
            : Task.FromResult(Arranged(Store.Load<T>().Where(item => item.SearchTagsIds.Any(tags.Contains))));

    protected override void ArrangeChildren(T item) => item.SearchTagsIds.Sort();

    /// <summary>One row per (item, supplier) pair, for the entities that link to suppliers.</summary>
    protected Task<List<SupplierInfo>> SupplierInfosAsync(Func<T, List<Guid>> supplierIds)
        => Task.FromResult(Store.Read(session => (
            from item in session.Table<T>()
            from supplier in session.Table<Supplier>()
            where supplierIds(item).Contains(supplier.Id)
            select new SupplierInfo { Id = item.Id, Name = item.Name, SupplierName = supplier.Name })
            .OrderBy(info => info.Name, NameComparer)
            .ThenBy(info => info.SupplierName, NameComparer)
            .ToList()));
}
