using System.Data.Common;
using Dapper;
using Dapper.Transaction;
using Filtec.Data.Interface;
using Filtec.Data.Sql.Database;
using Filtec.Data.Sql.Handlers;
using Filtec.Models;
using Microsoft.Extensions.Logging;

namespace Filtec.Data.Sql;

internal class PresentacionesHandler(IDbContext applicationDbContext, ILogger<PresentacionesHandler> logger)
    : Handler<Presentacion>(applicationDbContext, logger), IPresentacionesHandler
{
    #region Queries

    internal override string SqlSelectAll =>
        "SELECT * FROM Presentaciones ORDER BY Name;";

    internal override string SqlCanAddUpdate =>
        "SELECT COUNT(1) FROM Presentaciones WHERE Name = @Name AND Id <> @Id;";

    // Nothing references a presentación — it is the last link in the chain.
    internal override string SqlCanBeDeleted => "";

    internal override string SqlSelectSingle =>
        $"SELECT * FROM Presentaciones WHERE Id = @Id;{SelectSubTables}";

    // Ordered deliberately — see the note in ProductsHandler. Discount tiers are ordered by quantity;
    // on a heap with no ORDER BY they came back scrambled.
    private const string SelectSubTables = @"
SELECT FromQuantity, ToQuantity, Discount FROM Presentaciones_Discounts WHERE PresentacionId = @Id ORDER BY FromQuantity;
SELECT SearchTagId FROM Presentaciones_SearchTags WHERE PresentacionId = @Id ORDER BY SearchTagId;";

    internal override string SqlAdd => @"INSERT INTO Presentaciones
    (Id, Name, Description, FormulaId, PackingId,
     Revenue, IsProfitPercentage, Tax, Round,
     CreateDateTime, UpdateDateTime)
VALUES
    (@Id, @Name, @Description, @FormulaId, @PackingId,
     @Revenue, @IsProfitPercentage, @Tax, @Round,
     @CreateDateTime, @UpdateDateTime);";

    internal override string SqlUpdate => @"UPDATE Presentaciones SET
     Name=@Name, Description=@Description,
     FormulaId=@FormulaId, PackingId=@PackingId,
     Revenue=@Revenue, IsProfitPercentage=@IsProfitPercentage,
     Tax=@Tax, Round=@Round,
     UpdateDateTime=@UpdateDateTime
WHERE Id=@Id;";

    internal override string SqlDelete =>
        $"{SqlDeleteSubQueries}\r\nDELETE FROM Presentaciones WHERE Id=@Id;";

    internal override string SqlDeleteSubQueries => @"
DELETE FROM Presentaciones_Discounts  WHERE PresentacionId = @Id;
DELETE FROM Presentaciones_SearchTags WHERE PresentacionId = @Id;";

    internal override string SqlGetAllTags => @"SELECT st.Id FROM SearchTags AS st
INNER JOIN Presentaciones_SearchTags AS pst ON st.Id = pst.SearchTagId";

    internal override string SqlGetAllFilterByTags => @"SELECT DISTINCT p.* FROM Presentaciones AS p
INNER JOIN Presentaciones_SearchTags AS pst ON p.Id = pst.PresentacionId
WHERE pst.SearchTagId IN @ids ORDER BY p.Name";

    #endregion

    // The two questions this handler used to answer for others — "is this empaque / fórmula used by a
    // presentación?" — are now the SqlCanBeDeleted of PackingHandler and FormulasHandler, which read
    // Presentaciones directly. One query each instead of a member here plus an injected dependency there.

    protected override Task EnrichAsync(List<Presentacion> items) =>
        ParallelRequestAsync(items, async (connection, item) =>
        {
            await using var multi = await connection.QueryMultipleAsync(SelectSubTables, new { Id = item.Id });
            item.Discounts     = (await multi.ReadAsync<DiscountItem>()).ToList();
            item.SearchTagsIds = (await multi.ReadAsync<Guid>()).ToList();
        });

    public override async Task<Presentacion?> GetAsync(Guid id)
    {
        return await ExecuteAsync(async connection =>
        {
            await using var multi = await connection.QueryMultipleAsync(SqlSelectSingle, new { Id = id });
            var item           = await multi.ReadFirstOrDefaultAsync<Presentacion>();
            if (item is null) return null;
            item.Discounts     = (await multi.ReadAsync<DiscountItem>()).ToList();
            item.SearchTagsIds = (await multi.ReadAsync<Guid>()).ToList();
            return item;
        });
    }

    public override async Task AddRowsAsync(Presentacion item, DbTransaction transaction)
    {
        await transaction.ExecuteAsync(SqlDeleteSubQueries, new { item.Id });

        var discounts = item.Discounts.Select(d => new
        {
            PresentacionId = item.Id,
            d.FromQuantity,
            d.ToQuantity,
            d.Discount
        });
        await transaction.ExecuteAsync(
            "INSERT INTO Presentaciones_Discounts(PresentacionId,FromQuantity,ToQuantity,Discount) " +
            "VALUES (@PresentacionId,@FromQuantity,@ToQuantity,@Discount)", discounts);

        var tags = item.SearchTagsIds.Select(id => new { PresentacionId = item.Id, SearchTagId = id });
        await transaction.ExecuteAsync(
            "INSERT INTO Presentaciones_SearchTags(PresentacionId,SearchTagId) " +
            "VALUES (@PresentacionId,@SearchTagId)", tags);
    }
}
