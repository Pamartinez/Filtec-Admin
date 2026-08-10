using System.Data.Common;
using Dapper;
using Dapper.Transaction;
using Filtec.Data.Interface;
using Filtec.Data.Sql.Database;
using Filtec.Data.Sql.Dependency;
using Filtec.Data.Sql.Handlers;
using Filtec.Models;
using Microsoft.Extensions.Logging;

namespace Filtec.Data.Sql;

internal class ProductsHandler(IDbContext applicationDbContext, ILogger<ProductsHandler> logger)
    : Handler<Product>(applicationDbContext, logger), IProductsHandler
{
    #region Queries
    internal override string SqlSelectAll => "SELECT * FROM Products ORDER BY Name";

    internal override string SqlCanAddUpdate =>
        "SELECT COUNT(1) FROM Products WHERE Name = @Name AND Id <> @Id;";

    // Nothing references a producto — it is priced and sold on its own.
    internal override string SqlCanBeDeleted => "";

    internal override string SqlSelectSingle => $"SELECT * FROM Products WHERE Id = @Id;{SelectSubTables}";

    // Every child select is ordered. These tables are heaps, so without ORDER BY the row order is
    // whatever the access path happens to yield — and the discount tiers are semantically ordered by
    // quantity, so an unordered read renders the price bands out of sequence. The JSON backend
    // preserved insertion order for free, which is why this only shows up on SQL.
    private string SelectSubTables = @"
SELECT * FROM Products_Discounts where ProductId = @Id ORDER BY FromQuantity;
SELECT SearchTagId FROM Products_SearchTags where ProductId = @Id ORDER BY SearchTagId;
SELECT SupplierId FROM Products_Suppliers where ProductId = @Id ORDER BY SupplierId;
";

    internal override string SqlAdd => @"INSERT INTO Products
    (Id
    ,Name
    ,Description
    ,Round
    ,Revenue
    ,IsProfitPercentage
    ,Amount
    ,Tax
    ,UnitSymbol
    ,UnitOf
    ,GrossPrice
    ,CreateDateTime
    ,UpdateDateTime)
VALUES
    (@Id
    ,@Name
    ,@Description
    ,@Round
    ,@Revenue
    ,@IsProfitPercentage
    ,@Amount
    ,@Tax
    ,@UnitSymbol
    ,@UnitOf
    ,@GrossPrice
    ,@CreateDateTime
    ,@UpdateDateTime);
";

    internal override string SqlUpdate => @"UPDATE Products
   SET
       Name = @Name
      ,Description = @Description
      ,Round = @Round
      ,Revenue = @Revenue
      ,IsProfitPercentage = @IsProfitPercentage
      ,Amount = @Amount
      ,Tax = @Tax
      ,UnitSymbol = @UnitSymbol
      ,UnitOf = @UnitOf
      ,GrossPrice = @GrossPrice
      ,UpdateDateTime = @UpdateDateTime
 WHERE Id = @Id";

    internal override string SqlDelete => $"{SqlDeleteSubQueries}\r\nDELETE FROM Products WHERE Id=@Id;";
    internal override string SqlDeleteSubQueries => @"
DELETE FROM Products_Discounts WHERE ProductId = @Id;
DELETE FROM Products_SearchTags WHERE ProductId = @Id;
DELETE FROM Products_Suppliers WHERE ProductId = @Id;";

    internal override string SqlGetAllTags => "SELECT st.Id FROM SearchTags AS st INNER JOIN Products_SearchTags AS pst ON st.Id = pst.SearchTagId";
    internal override string SqlGetAllFilterByTags => "SELECT DISTINCT p.* FROM  Products_SearchTags AS pst INNER JOIN Products AS p ON pst.ProductId = p.Id WHERE pst.SearchTagId in @ids  ORDER BY p.Name";

    #endregion

    private const string SqlGetProductsSuppliers = @"SELECT p.Id, p.Name, s.Name AS SupplierName
FROM Products AS p
INNER JOIN Products_Suppliers AS ps ON p.Id = ps.ProductId
INNER JOIN Suppliers AS s ON ps.SupplierId = s.Id
ORDER BY p.Name, s.Name";

    public async Task<List<SupplierInfo>> GetSuppliersAsync()
    {
        return await ExecuteAsync(async connection =>
            (await connection.QueryAsync<SupplierInfo>(SqlGetProductsSuppliers)).ToList()) ?? [];
    }

    protected override Task EnrichAsync(List<Product> items) =>
        ParallelRequestAsync(items, async (connection, item) =>
        {
            await using var multi = await connection.QueryMultipleAsync(SelectSubTables, new { Id = item.Id });
            item.Discounts     = (await multi.ReadAsync<DiscountItem>()).ToList();
            item.SearchTagsIds = (await multi.ReadAsync<Guid>()).ToList();
            item.Suppliers     = (await multi.ReadAsync<Guid>()).ToList();
        });

    public override async Task<Product?> GetAsync(Guid id)
    {
        return await ExecuteAsync(async connection =>
        {
            await using var multi = await connection.QueryMultipleAsync(SqlSelectSingle, new { Id = id });
            var item           = await multi.ReadFirstOrDefaultAsync<Product>();
            if (item is null) return null;
            item.Discounts     = (await multi.ReadAsync<DiscountItem>()).ToList();
            item.SearchTagsIds = (await multi.ReadAsync<Guid>()).ToList();
            item.Suppliers     = (await multi.ReadAsync<Guid>()).ToList();
            return item;
        });
    }

    public override Task<bool> AddAsync(Product item) => base.AddAsync(item);

    public override async Task AddRowsAsync(Product item, DbTransaction transaction)
    {
        await transaction.ExecuteAsync(SqlDeleteSubQueries, new { item.Id });

        var suppliers  = item.Suppliers.Select(id => new { ProductId = item.Id, SupplierId = id });
        await transaction.ExecuteAsync("INSERT INTO Products_Suppliers(ProductId,SupplierId) VALUES (@ProductId,@SupplierId)", suppliers);

        var discounts  = item.Discounts.Select(d => new { ProductId = item.Id, d.FromQuantity, d.ToQuantity, d.Discount });
        await transaction.ExecuteAsync("INSERT INTO Products_Discounts(ProductId,FromQuantity,ToQuantity,Discount) VALUES (@ProductId,@FromQuantity,@ToQuantity,@Discount)", discounts);

        var searchTags = item.SearchTagsIds.Select(id => new { ProductId = item.Id, SearchTagId = id });
        await transaction.ExecuteAsync("INSERT INTO Products_SearchTags(ProductId,SearchTagId) VALUES (@ProductId,@SearchTagId)", searchTags);
    }
}