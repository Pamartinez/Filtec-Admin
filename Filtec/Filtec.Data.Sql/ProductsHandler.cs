using Dapper;
using Dapper.Transaction;
using Filtec.Data.Interface;
using Filtec.Data.Sql.Dependency;
using Filtec.Data.Sql.Handlers;
using Filtec.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using Models;

namespace Filtec.Data.Sql;

internal class ProductsHandler(IApplicationDbContext applicationDbContex, ILogger<ProductsHandler> logger)
    : BaseHandlerWithTags<Product>(applicationDbContex, logger), IProductsHandler
{
    #region Queries
    internal override string SqlSelectAll => "SELECT * FROM Products";

    internal override string SqlSelectSingle => @"
SELECT * FROM Products WHERE Id = @Id; 
SELECT * FROM Products_Discounts where ProductId = @Id;
SELECT * FROM Products_SearchTags where ProductId = @Id;";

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
    internal string SqlDeleteDiscountsAndSearchTags => @"
DELETE FROM Products_Discounts WHERE ProductId = @Id;
DELETE FROM Products_SearchTags WHERE ProductId = @Id;";

    internal override string SqlGetAllTags => "SELECT st.Id FROM SearchTags AS st INNER JOIN Products_SearchTags AS pst ON st.Id = pst.SearchTagId";
    internal override string SqlGetAllFilterByTags => "SELECT p.* FROM  Products_SearchTags AS pst INNER JOIN Products AS p ON pst.ProductId = p.Id WHERE pst.SearchTagId in @ids";

    #endregion

    public override List<Product> GetList()
    {
        return Execute(connection =>
        {
            var products = base.GetList();
            var options = new ParallelOptions { MaxDegreeOfParallelism = 10 };
            Parallel.ForEach(products, options, (product, cancellationToken) =>
            {
                string sql = @"
SELECT * FROM Products_Discounts where ProductId = @Id;
SELECT * FROM Products_SearchTags where ProductId = @Id;
";

                try
                {
                    using (var multi = connection.QueryMultiple(sql, new { Id = product.Id }))
                    {
                        product.Discounts = multi.Read<DiscountItem>().ToList();
                        product.SearchTagsIds = multi.Read<Guid>().ToList();
                    }
                }
                catch (Exception ex)
                {
                    Logger.LogError(ex, "Database error occurred");
                }
            });

            return products;
        });
    }

    public override Product Get(Guid id)
    {
        var result = Execute(connection =>
        {
            using (var multi = connection.QueryMultiple(SqlSelectSingle, new { Id = id }))
            {
                var product = multi.ReadFirst<Product>();
                product.Discounts = multi.Read<DiscountItem>().ToList();
                product.SearchTagsIds = multi.Read<Guid>().ToList();

                return product;
            }
        });
        return result;
    }

    public override bool Add( Product item)
    {
        var result = ExecuteTransaction(transaction =>
        {
            item.Id = Guid.NewGuid();
            item.CreateDateTime = item.UpdateDateTime = DateTime.Now;
            var affectedRows = transaction.Execute(SqlAdd, item);

            if (affectedRows == 1)
            {
                AddRows(item, transaction);
            }
            else
            {
                transaction.Rollback();
                throw new Exception($"Add fail for Product: {item.Id}");
            }
        });

        return result;
    }

    public override bool Update(Product item)
    {
        var result = ExecuteTransaction(transaction =>
        {
            item.UpdateDateTime = DateTime.Now;
            var affectedRows = transaction.Execute(SqlUpdate, item);

            if (affectedRows == 2)
            {
                transaction.Execute(SqlDeleteDiscountsAndSearchTags, new { Id = item.Id });
                AddRows(item, transaction);
            }
            else
            {
                transaction.Rollback();
                throw new Exception($"Update fail for Product: {item.Id}");
            }
        });

        return result;
    }

    public override bool Remove(Guid id)
    {
        var result = ExecuteTransaction(transaction =>
        {
            transaction.Execute(SqlDelete, new { Id = id });
        });

        return result;
    }

    private static void AddRows(Product item, SqlTransaction transaction)
    {
        var discounts = item.Discounts.Select(discount => new { ProductId = item.Id, discount.From, discount.To, discount.Discount });
        transaction.Execute("INSERT INTO Products_Discounts(ProductId,From,To,Discount) VALUES (@ProductId ,@From  ,@To, @Discount)", discounts);

        var searchTags = item.SearchTagsIds.Select(searchTagsId => new { ProductId = item.Id, SearchTagId = searchTagsId });
        transaction.Execute("INSERT INTO Products_SearchTags(ProductId,SearchTagId) VALUES (@ProductId ,@SearchTagId)", searchTags);
    }
}