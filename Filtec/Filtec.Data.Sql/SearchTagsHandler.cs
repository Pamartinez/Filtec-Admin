using Dapper;
using Data.Interface;
using Filtec.Data.Sql.Dependency;
using Filtec.Data.Sql.Handlers;
using Microsoft.Extensions.Logging;
using Prices.Calculation.Models;

namespace Filtec.Data.Sql;

internal class SearchTagsHandler(IApplicationDbContext applicationDbContext, ILogger<SearchTagsHandler> logger)
    : Handler<SearchTag>(applicationDbContext, logger), ISearchTagsHandler
{
    public List<SearchTag> GetList(List<Guid> ids)
    {
        var items = Execute(connection => connection.Query<SearchTag>("SELECT * FROM SearchTags WHERE Id in @ids", new { ids }).ToList());
        return items;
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

    internal override string SqlDelete => @"
DELETE FROM Suppliers_SearchTags WHERE SearchTagId= @Id;
DELETE FROM Materials_SearchTags WHERE SearchTagId= @Id;
DELETE FROM Formula_SearchTags WHERE SearchTagId= @Id;
DELETE FROM Products_SearchTags WHERE SearchTagId= @Id;
DELETE FROM SearchTags WHERE Id= @Id;
";

    internal override string SqlDeleteDiscountsAndSearchTags { get; }
}