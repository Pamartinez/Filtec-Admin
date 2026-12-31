using Filtec.Data.Interface;
using Filtec.Data.Json.Handlers;
using Filtec.Data.Json.Store;
using Filtec.Models;
using Filtec.Models.BaseItems;

namespace Filtec.Data.Json;

internal class SearchTagsHandler(JsonStore store) : Handler<SearchTag>(store), ISearchTagsHandler
{
    public Task<List<SearchTag>> GetListAsync(List<Guid> ids)
        => Task.FromResult(Arranged(Store.Load<SearchTag>().Where(tag => ids.Contains(tag.Id))));

    protected override void Cascade(JsonSession session, Guid id)
    {
        Unlink<Supplier>(session, id);
        Unlink<Material>(session, id);
        Unlink<Formula>(session, id);
        Unlink<Product>(session, id);
        Unlink<Packing>(session, id);
        Unlink<Presentacion>(session, id);
    }

    private static void Unlink<T>(JsonSession session, Guid tagId) where T : BaseItemWithTags
    {
        foreach (var item in session.Modify<T>()) item.SearchTagsIds.Remove(tagId);
    }
}
