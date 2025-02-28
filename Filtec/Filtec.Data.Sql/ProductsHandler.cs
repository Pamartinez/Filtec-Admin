using Dapper;
using Dapper.Transaction;
using Filtec.Data.Interface;
using Filtec.Data.Sql.Dependency;
using Filtec.Data.Sql.Handlers;
using Filtec.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;

namespace Filtec.Data.Sql;

internal class ProductsHandler(IApplicationDbContext applicationDbContext, ILogger<ProductsHandler> logger)
    : HandlerWithTags<Product>(applicationDbContext, logger), IProductsHandler
{
    #region Queries
    internal override string SqlSelectAll => "SELECT * FROM Products ORDER BY Name";

    internal override string SqlSelectSingle => $"SELECT * FROM Products WHERE Id = @Id;{SelectSubTables}";

    private string SelectSubTables = @"
SELECT * FROM Products_Discounts where ProductId = @Id;
SELECT SearchTagId FROM Products_SearchTags where ProductId = @Id;
SELECT SupplierId FROM Products_Suppliers where ProductId = @Id;
";

    internal override string SqlAdd => @"INSERT INTO Products
    (Id
    ,Name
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

    internal override string SqlDelete => $"{SqlDeleteDiscountsAndSearchTags}\r\nDELETE FROM Products WHERE Id=@Id;";
    internal override string SqlDeleteDiscountsAndSearchTags => @"
DELETE FROM Products_Discounts WHERE ProductId = @Id;
DELETE FROM Products_SearchTags WHERE ProductId = @Id;
DELETE FROM Products_Suppliers WHERE ProductId = @Id;";

    internal override string SqlGetAllTags => "SELECT st.Id FROM SearchTags AS st INNER JOIN Products_SearchTags AS pst ON st.Id = pst.SearchTagId";
    internal override string SqlGetAllFilterByTags => "SELECT p.* FROM  Products_SearchTags AS pst INNER JOIN Products AS p ON pst.ProductId = p.Id WHERE pst.SearchTagId in @ids  ORDER BY p.Name";

    #endregion

    public override bool Add(Product item)
    {
        var result = base.Add(item);
        if (result)
        {
            item.LogicalIdNumber = Execute(connection => connection.QuerySingle<int>("SELECT LogicalIdNumber FROM Products WHERE Id = @Id;", new { Id = item.Id }));
        }
        return result;
    }

    public override List<Product> GetList()
    {
        var items = base.GetList();
        ParallelRequest(items, (connection, item) =>
        {
            using (var multi = connection.QueryMultiple(SelectSubTables, new { Id = item.Id }))
            {
                item.Discounts = multi.Read<DiscountItem>().ToList();
                item.SearchTagsIds = multi.Read<Guid>().ToList();
                item.Suppliers = multi.Read<Guid>().ToList();
            }
        });

        return items;
    }

    public override Product Get(Guid id)
    {
        var result = Execute(connection =>
        {
            using (var multi = connection.QueryMultiple(SqlSelectSingle, new { Id = id }))
            {
                var item = multi.ReadFirst<Product>();
                item.Discounts = multi.Read<DiscountItem>().ToList();
                item.SearchTagsIds = multi.Read<Guid>().ToList();
                item.Suppliers = multi.Read<Guid>().ToList();

                return item;
            }
        });
        return result;
    }

    public override void AddRows(Product item, SqlTransaction transaction)
    {
        var suppliers = item.Suppliers.Select(id => new { ProductId = item.Id, SupplierId = id });
        transaction.Execute("INSERT INTO Products_Suppliers(ProductId,SupplierId) VALUES (@ProductId, @SupplierId)", suppliers);

        var discounts = item.Discounts.Select(discount => new { ProductId = item.Id, discount.From, discount.To, discount.Discount });
        transaction.Execute("INSERT INTO Products_Discounts(ProductId,[From],[To],Discount) VALUES (@ProductId, @From, @To, @Discount)", discounts);

        var searchTags = item.SearchTagsIds.Select(searchTagsId => new { ProductId = item.Id, SearchTagId = searchTagsId });
        transaction.Execute("INSERT INTO Products_SearchTags(ProductId,SearchTagId) VALUES (@ProductId, @SearchTagId)", searchTags);
    }

    private const string SqlGetMaterialsSuppliers = @"SELECT p.LogicalIdNumber, s.Name FROM dbo.Products AS p
INNER JOIN dbo.Products_Suppliers AS ps ON p.Id = ps.ProductId 
INNER JOIN dbo.Suppliers AS s ON ps.SupplierId = s.Id
Order BY p.LogicalIdNumber, s.Name";

    public List<ProductSupplier> GetSuppliers()
    {
        var results = Execute(connection => connection.Query<ProductSupplier>(SqlGetMaterialsSuppliers).ToList());
        return results;
    }
}