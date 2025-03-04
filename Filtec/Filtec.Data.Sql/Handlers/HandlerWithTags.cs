using Dapper;
using Filtec.Data.Interface.Handlers;
using Filtec.Data.Sql.Dependency;
using Filtec.Models.BaseItems;
using Library;
using Microsoft.Extensions.Logging;

namespace Filtec.Data.Sql.Handlers;

public abstract class HandlerWithTags<T>(IApplicationDbContext applicationDbContext, ILogger<Handler<T>> logger) : Handler<T>(applicationDbContext, logger), IHandlerWitTags<T>
    where T : BaseItemWithTags, new()
{
    internal abstract string SqlGetAllTags { get; }
    internal abstract string SqlGetAllFilterByTags { get; }

    public virtual List<Guid> GetAllTags()
    {
        if (SqlGetAllTags.IsNullOrWhiteSpaceOrEmpty())
            return null;

        var tags = Execute(connection => connection.Query<Guid>(SqlGetAllTags).ToList());
        return tags;
    }

    public virtual List<T> GetList(List<Guid> tags)
    {
        if (!tags.Any()) return GetList();

        if (SqlGetAllFilterByTags.IsNullOrWhiteSpaceOrEmpty())
            return null;

        var items = Execute(connection => connection.Query<T>(SqlGetAllFilterByTags, new { ids  = tags }).ToList());
        return items;
    }

}