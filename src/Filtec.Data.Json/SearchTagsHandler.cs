using Filtec.Data.Interface;
using Filtec.Data.Interface.Handlers;
using Filtec.Data.Json.Dependency;
using Filtec.Data.Json.Handlers;
using Filtec.Models;
using Filtec.Models.BaseItems;

namespace Filtec.Data.Json;

internal class SearchTagsHandler(
    FolderJson             confFolderJson,
    IMaterialsHandler      materials,
    ISuppliersHandler      suppliers,
    IFormulasHandler       formulas,
    IProductsHandler       products,
    IPackingHandler        packings,
    IPresentacionesHandler presentaciones)
    : Handler<SearchTag>(confFolderJson, "searchtags.json"), ISearchTagsHandler
{
    public Task<List<SearchTag>> GetListAsync(List<Guid> ids)
        => Task.FromResult(Repo.Where(item => ids.Contains(item.Id)).OrderBy(p => p.Name).ToList());

    // Mirrors the SQL cascade in Filtec.Data.Sql/SearchTagsHandler.SqlDelete: the tag id must not
    // survive in any module's SearchTagsIds.
    public override async Task<bool> RemoveAsync(Guid id)
    {
        await Unlink(materials, id);
        await Unlink(suppliers, id);
        await Unlink(formulas, id);
        await Unlink(products, id);
        await Unlink(packings, id);
        await Unlink(presentaciones, id);

        return await base.RemoveAsync(id);
    }

    private static async Task Unlink<T>(IHandlerWitTags<T> handler, Guid tagId) where T : BaseItemWithTags
    {
        var tagged = (await handler.GetListAsync()).Where(i => i.SearchTagsIds.Contains(tagId));

        foreach (var item in tagged)
        {
            item.SearchTagsIds.Remove(tagId);
            await handler.UpdateAsync(item);
        }
    }
}
