using Dapper;
using Filtec.Data.Interface;
using Filtec.Data.Sql.Database;
using Filtec.Data.Sql.Dependency;
using Filtec.Data.Sql.Handlers;
using Filtec.Models;
using Microsoft.Extensions.Logging;

namespace Filtec.Data.Sql;

internal class SearchTagsHandler(IDbContext applicationDbContext, ILogger<SearchTagsHandler> logger)
    : Handler<SearchTag>(applicationDbContext, logger), ISearchTagsHandler
{
    public async Task<List<SearchTag>> GetListAsync(List<Guid> ids)
    {
        return await ExecuteAsync(async connection =>
            (await connection.QueryAsync<SearchTag>("SELECT * FROM SearchTags WHERE Id in @ids", new { ids })).ToList()) ?? [];
    }

    internal override string SqlSelectAll => "SELECT * FROM SearchTags ORDER BY Name";
    internal override string SqlSelectSingle => "SELECT * FROM SearchTags WHERE Id= @Id";
    internal override string SqlAdd => "INSERT INTO SearchTags (Id,Name) VALUES (@Id, @Name)";
    internal override string SqlUpdate => @"UPDATE SearchTags 
	SET 
	   Id = @Id
      ,Name = @Name
      ,UpdateDateTime = @UpdateDateTime
 WHERE Id = @Id";

    // Every link table must be listed, or the final DELETE hits an FK violation.
    internal override string SqlDelete => @"
DELETE FROM Suppliers_SearchTags      WHERE SearchTagId= @Id;
DELETE FROM Materials_SearchTags      WHERE SearchTagId= @Id;
DELETE FROM Formulas_SearchTags       WHERE SearchTagId= @Id;
DELETE FROM Products_SearchTags       WHERE SearchTagId= @Id;
DELETE FROM Packings_SearchTags       WHERE SearchTagId= @Id;
DELETE FROM Presentaciones_SearchTags WHERE SearchTagId= @Id;
DELETE FROM SearchTags WHERE Id= @Id;
";

    internal override string SqlDeleteSubQueries { get; }
}