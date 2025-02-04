using Data.Interface;
using Data.Interface.Handlers;
using Data.Json.Dependency;
using Models;

namespace Data.Json.Handlers;

internal abstract class BaseHandlerWithTags<T> : BaseHandler<T>, IHandlerWitTags<T> where T : BaseItem
{
    private IBaseSearchTagsFormulasHandler _baseSearchTagsFormulasHandler;

    protected BaseHandlerWithTags(IBaseSearchTagsFormulasHandler baseSearchTagsFormulasHandler, FolderJson confFolderJson, string jsonFileName) : base(confFolderJson, jsonFileName)
    {
        _baseSearchTagsFormulasHandler = baseSearchTagsFormulasHandler;
    }

    public bool Add(T item, List<Guid> searchTagIds)
    {
        return Add(item) && _baseSearchTagsFormulasHandler.Add(item.Id, searchTagIds);
    }

    public bool Update(T item, List<Guid> searchTagIds)
    {
        return Update(item) && _baseSearchTagsFormulasHandler.Add(item.Id, searchTagIds);
    }

    public override bool Remove(Guid id)
    {
        return base.Remove(id) && _baseSearchTagsFormulasHandler.Remove(id);
    }

    public virtual List<T> GetList(List<Guid> searchTagIds)
    {
        if (searchTagIds.Any())
        {
            var searchTags = _baseSearchTagsFormulasHandler.GetAll(searchTagIds);
            var results = from tags in searchTags
                join r in Repo on tags.Id equals r.Id
                orderby r.Name
                select r;
            return results.ToList();
        }

        return GetList();
    }
}