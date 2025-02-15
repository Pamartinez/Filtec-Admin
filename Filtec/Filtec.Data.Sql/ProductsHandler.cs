using Dapper;
using Dapper.Transaction;
using Filtec.Data.Interface;
using Filtec.Data.Sql.Dependency;
using Filtec.Data.Sql.Handlers;
using Filtec.Models;
using Library;
using log4net.Core;
using log4net.Repository.Hierarchy;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using Models;

namespace Filtec.Data.Sql;

internal class ProductsHandler(IApplicationDbContext applicationDbContex, ILogger<ProductsHandler> logger)
    : BaseHandlerWithTags<Product>(applicationDbContex), IProductsHandler
{
    #region Queries
    internal override string SqlSelectAll => "SELECT * FROM Products";
    internal override string SqlSelectSingle => "SELECT * FROM Products WHERE Id = @Id";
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

    internal override string SqlDelete => "DELETE FROM Products WHERE Id=@Id";
    #endregion

    //public override bool Add(Product item)
    //{
    //    item.Id = Guid.NewGuid();
    //    item.CreateDateTime = item.UpdateDateTime = DateTime.Now;
    //    var result = Execute(connection=> AddProduct(connection, item));
    //    return result;
    //}
    public override List<Product> GetList()
    {
        return GetListAsync().ConfigureAwait(false).GetAwaiter().GetResult();
    }

    public override async Task<Product> GetAsync(Guid id)
    {
        var result = await ExecuteAsync(connection => GetAsync(connection,id)).ConfigureAwait(false);
        return result;
    }

    public override async Task<List<Product>> GetListAsync()
    {
        var results = await ExecuteAsync(connection => GetListAsync(connection)).ConfigureAwait(false);
        return results;
    }

    public override bool Add( Product item)
    {
        //connection.Open();
        var result =  Execute(connection =>
        {
            item.Id = Guid.NewGuid();
            item.CreateDateTime = item.UpdateDateTime = DateTime.Now;
            try
            {
                using (var transaction = connection.BeginTransaction())
                {
                    // Dapper
                    var affectedRows = transaction.Execute(SqlAdd, item);

                    if (affectedRows == 1)
                    {
                        foreach (var discount in item.Discounts)
                        {
                            transaction.Execute("INSERT INTO Products_Discounts([ProductId],[From] ,[To] ,[Discount]) VALUES (@ProductId ,@From  ,@To, @Discount)",
                                new { ProductId = item.Id, discount.From, discount.To, discount.Discount });
                        }

                        foreach (var searchTagsId in item.SearchTagsIds)
                        {
                            transaction.Execute("INSERT INTO Products_Discounts([ProductId],[SearchTagId]) VALUES (@ProductId ,@SearchTagId)", new { ProductId = item.Id, SearchTagId = searchTagsId });
                        }

                        // Dapper Transaction
                        transaction.Commit();
                    }

                }
            }
            catch (Exception e)
            {
                return false;
            }

            return true;
        });

        return result;
    }

    public override bool Update(Product item)
    {
        var result = Execute(connection =>
        {
            item.UpdateDateTime = DateTime.Now;
            try
            {
                using (var transaction = connection.BeginTransaction())
                {
                    // Dapper
                    var affectedRows = transaction.Execute(SqlUpdate, item);

                    if (affectedRows == 1)
                    {
                        foreach (var discount in item.Discounts)
                        {
                            transaction.Execute("INSERT INTO Products_Discounts([ProductId],[From] ,[To] ,[Discount]) VALUES (@ProductId ,@From  ,@To, @Discount)",
                                new { ProductId = item.Id, discount.From, discount.To, discount.Discount });
                        }

                        foreach (var searchTagsId in item.SearchTagsIds)
                        {
                            transaction.Execute("INSERT INTO Products_Discounts([ProductId],[SearchTagId]) VALUES (@ProductId ,@SearchTagId)", new { ProductId = item.Id, SearchTagId = searchTagsId });
                        }

                        // Dapper Transaction
                        transaction.Commit();
                    }

                }
            }
            catch (Exception e)
            {
                return false;
            }

            return true;
        });

        return result;
    }

    public async Task<List<Product>> GetListAsync(SqlConnection connection)
    {
        logger.LogInformation("Application has started.");
        var products = base.GetList();

        var options = new ParallelOptions { MaxDegreeOfParallelism = 10};
        await Parallel.ForEachAsync(products, options, async (product, cancellationToken) =>
        {
            var productDiscountTask = connection.QueryAsync<DiscountItem>("SELECT * FROM Products_Discounts where ProductId = @Id", new { Id = product.Id }).ToListAsync();
            var productSearchTagsTask = connection.QueryAsync<Guid>("SELECT * FROM Products_SearchTags where ProductId = @Id", new { Id = product.Id }).ToListAsync();

            await Task.WhenAll(productDiscountTask, productSearchTagsTask).ConfigureAwait(false);
            product.Discounts = await productDiscountTask;
            product.SearchTagsIds = await productSearchTagsTask;
        });

        return products;
    }

    private async Task<Product> GetAsync(SqlConnection connection, Guid id)
    {
        var productTask = connection.QuerySingleAsync(SqlSelectSingle, new { Id = id });
        var productDiscountTask = connection.QueryAsync<DiscountItem>("SELECT * FROM Products_Discounts where ProductId = @Id", new { Id = id }).ToListAsync();
        var productSearchTagsTask = connection.QueryAsync<Guid>("SELECT * FROM Products_SearchTags where ProductId = @Id", new { Id = id }).ToListAsync();
       
        await Task.WhenAll(productTask, productDiscountTask, productSearchTagsTask).ConfigureAwait(false);

        var product = await productTask;
        product.Discounts = await productDiscountTask;
        product.SearchTagsIds = await productSearchTagsTask;

        return product;
    }

}