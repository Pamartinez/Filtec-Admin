using Data.Interface;
using Data.Json.Dependency;
using Data.Json.Handlers;
using Prices.Calculation.Models;

namespace Data.Json;

internal class SearchTagsHandler(FolderJson confFolderJson)
    : BaseHandler<SearchTag>(confFolderJson, "searchtags.json"), ISearchTagsHandler
{
    public List<SearchTag> GetList(List<Guid> ids)
    {
        return Repo.Where(item => ids.Contains(item.Id)).OrderBy(p => p.Name).ToList();
    }
}