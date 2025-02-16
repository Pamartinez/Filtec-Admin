using Dapper;
using Data.Interface.Handlers;
using Filtec.Data.Sql.Dependency;
using Microsoft.Extensions.Logging;
using Prices.Calculation.Models.BaseItems;

namespace Filtec.Data.Sql.Handlers;

public abstract class BaseHandlerWithTags<T>(IApplicationDbContext applicationDbContext, ILogger<BaseHandler<T>> logger) : BaseHandler<T>(applicationDbContext, logger), IHandlerWitTags<T>
    where T : BaseItemWithTags, new()
{
    internal abstract string SqlGetAllTags { get; }
    internal abstract string SqlGetAllFilterByTags { get; }

    public virtual List<Guid> GetAllTags()
    {
        var tags = Execute(connection => connection.Query<Guid>(SqlGetAllTags).ToList());
        return tags;
    }

    public virtual List<T> GetList(List<Guid> tags)
    {
        if (!tags.Any()) return GetList();

        var items = Execute(connection => connection.Query<T>(SqlGetAllFilterByTags, new { ids  = tags }).ToList());
        return items;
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