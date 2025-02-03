using Data.Interface;
using Data.Json.Dependency;
using Models;

namespace Data.Json;

internal class SearchTagsHandler(FolderJson confFolderJson)
    : BaseHandler<SearchTags>(confFolderJson, "searchtags.json"), ISearchTagsHandler
{
    public List<SearchTags> GetList(List<Guid> ids)
    {
        return Repo.Where(item => ids.Contains(item.Id)).OrderBy(p => p.Name).ToList();
    }
}