using Filtec.Data.Interface;
using Filtec.Data.Json.Dependency;
using Filtec.Data.Json.Handlers;
using Filtec.Models;

namespace Filtec.Data.Json;

internal class SearchTagsHandler(FolderJson confFolderJson)
    : Handler<SearchTag>(confFolderJson, "searchtags.json"), ISearchTagsHandler
{
    public List<SearchTag> GetList(List<Guid> ids)
    {
        return Repo.Where(item => ids.Contains(item.Id)).OrderBy(p => p.Name).ToList();
    }
}