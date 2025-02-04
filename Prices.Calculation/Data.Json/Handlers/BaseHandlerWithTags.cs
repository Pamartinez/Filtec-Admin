using Data.Interface;
using Data.Interface.Handlers;
using Data.Json.Dependency;
using Models.BaseItems;

namespace Data.Json.Handlers;

internal abstract class BaseHandlerWithTags<T> : BaseHandler<T>, IHandlerWitTags<T> where T : BaseItemWithTags
{

    protected BaseHandlerWithTags(FolderJson confFolderJson, string jsonFileName) : base(confFolderJson, jsonFileName)
    {
       
    }

    public List<Guid> GetAllTags()
    {
        var items = Repo.s.DistinctBy(p => p.SearchTagId).Select(p => p.SearchTagId).ToList();
        return items;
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
//internal abstract class BaseHandlerWithTags<T> : BaseHandler<T>, IHandlerWitTags<T> where T : BaseItemWithTags
//{
//    private IBaseSearchTagsFormulasHandler _baseSearchTagsFormulasHandler;

//    protected BaseHandlerWithTags(IBaseSearchTagsFormulasHandler baseSearchTagsFormulasHandler, FolderJson confFolderJson, string jsonFileName) : base(confFolderJson, jsonFileName)
//    {
//        _baseSearchTagsFormulasHandler = baseSearchTagsFormulasHandler;
//    }

//    public override T Get(Guid id)
//    {
//        var item= base.Get(id);
//        if(item != null)
//        {
//            item.SearchTagsIds = _baseSearchTagsFormulasHandler.GetAllById(item.Id);
//        }
//        return item;
//    }

//    public override bool Add(T item)
//    {
//        return base.Add(item) && _baseSearchTagsFormulasHandler.Add(item.Id, item.SearchTagsIds);
//    }

//    public override bool Update(T item)
//    {
//        return base.Update(item) && _baseSearchTagsFormulasHandler.Add(item.Id, item.SearchTagsIds);
//    }

//    public override bool Remove(Guid id)
//    {
//        return base.Remove(id) && _baseSearchTagsFormulasHandler.Remove(id);
//    }

//    public List<Guid> GetAllTags()
//    {
//        var items = _baseSearchTagsFormulasHandler.GetList().DistinctBy(p => p.SearchTagId).Select(p => p.SearchTagId).ToList();
//        return items;
//    }

//    public virtual List<T> GetList(List<Guid> searchTagIds)
//    {
//        if (searchTagIds.Any())
//        {
//            var searchTags = _baseSearchTagsFormulasHandler.GetAll(searchTagIds);
//            var results = from tags in searchTags
//                join r in Repo on tags.Id equals r.Id
//                orderby r.Name
//                select r;
//            return results.ToList();
//        }

//        return GetList();
//    }
//}