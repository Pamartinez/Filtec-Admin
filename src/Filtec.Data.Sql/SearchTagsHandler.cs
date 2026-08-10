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
    /// <summary>
    /// Resolves tags BY id — not "filter by tag", which is what the same signature means on every other
    /// handler. For SearchTag the two coincide (the ids being filtered on are its own), so this
    /// <c>override</c>s the inherited member rather than hiding it with <c>new</c>: hiding would leave two
    /// behaviours reachable depending on the reference type, the exact trap that once made a tag-filtered
    /// list return rows with empty child collections.
    /// </summary>
    public override async Task<List<SearchTag>> GetListAsync(List<Guid> ids)
    {
        return await ExecuteAsync(async connection =>
            (await connection.QueryAsync<SearchTag>("SELECT * FROM SearchTags WHERE Id in @ids ORDER BY Name", new { ids })).ToList()) ?? [];
    }

    internal override string SqlSelectAll => "SELECT * FROM SearchTags ORDER BY Name";

    internal override string SqlCanAddUpdate =>
        "SELECT COUNT(1) FROM SearchTags WHERE Name = @Name AND Id <> @Id;";

    // A tag is deletable whatever references it: SqlDelete below unlinks every junction table first.
    internal override string SqlCanBeDeleted => "";

    // Not tagged — SearchTag is what the tags ARE.
    internal override string SqlGetAllTags => "";
    internal override string SqlGetAllFilterByTags => "";
    internal override string SqlSelectSingle => "SELECT * FROM SearchTags WHERE Id= @Id";

    // Both timestamps are listed even though the columns carry DEFAULT GETUTCDATE(). Omitting them did
    // not fail — it silently let the SERVER clock win, while AddAsync had already stamped the object with
    // the APP clock, so the row and the instance handed back to the UI disagreed. Every other handler
    // persists what AddAsync set, and the JSON backend keeps the app value, so this was also the one
    // place where the two backends stored different times for the same action.
    internal override string SqlAdd =>
        "INSERT INTO SearchTags (Id,Name,CreateDateTime,UpdateDateTime) VALUES (@Id,@Name,@CreateDateTime,@UpdateDateTime)";

    // No `Id = @Id` in the SET list: assigning a primary key to itself is a no-op that reads like an
    // intent to allow re-keying.
    internal override string SqlUpdate => @"UPDATE SearchTags
   SET Name = @Name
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