using Filtec.Data.Interface.Handlers;
using Filtec.Data.Json.Dependency;
using Filtec.Models.BaseItems;

namespace Filtec.Data.Json.Handlers;

public abstract class HandlerWitTags<T>(FolderJson confFolderJson, string jsonFileName) : Handler<T>(confFolderJson, jsonFileName), IHandlerWitTags<T>
    where T : BaseItemWithTags
{
    public virtual List<Guid> GetAllTags()
    {
        var items = GetList();
        var tags = items.SelectMany(item => item.SearchTagsIds).Distinct().OrderBy(p => p).ToList();
        return tags;
    }

    public virtual List<T> GetList(List<Guid> tags)
    {
        if (!tags.Any()) return GetList();

        var items = Repo.Where(item => item.SearchTagsIds.Any(tags.Contains)).OrderBy(p => p.Name).ToList();
        return items;

    }

}