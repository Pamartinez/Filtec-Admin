using Dapper;
using Filtec.Data.Interface.Handlers;
using Filtec.Data.Sql.Database;
using Filtec.Data.Sql.Dependency;
using Filtec.Models.BaseItems;
using Filtec.Library;
using Microsoft.Extensions.Logging;

namespace Filtec.Data.Sql.Handlers;

public abstract class HandlerWithTags<T>(IDbContext applicationDbContext, ILogger<Handler<T>> logger) : Handler<T>(applicationDbContext, logger), IHandlerWitTags<T>
    where T : BaseItemWithTags, new()
{
    internal abstract string SqlGetAllTags { get; }
    internal abstract string SqlGetAllFilterByTags { get; }

    public virtual async Task<List<Guid>> GetAllTagsAsync()
    {
        if (SqlGetAllTags.IsNullOrWhiteSpaceOrEmpty()) return [];
        return await ExecuteAsync(async connection =>
            (await connection.QueryAsync<Guid>(SqlGetAllTags)).ToList()) ?? [];
    }

    public virtual async Task<List<T>> GetListAsync(List<Guid> tags)
    {
        if (!tags.Any()) return await GetListAsync();
        if (SqlGetAllFilterByTags.IsNullOrWhiteSpaceOrEmpty()) return [];
        return await ExecuteAsync(async connection =>
            (await connection.QueryAsync<T>(SqlGetAllFilterByTags, new { ids = tags })).ToList()) ?? [];
    }

}