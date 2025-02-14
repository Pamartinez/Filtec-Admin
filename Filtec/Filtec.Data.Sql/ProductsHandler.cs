using Dapper;
using Filtec.Data.Interface;
using Filtec.Data.Sql.Dependency;
using Filtec.Data.Sql.Handlers;
using Filtec.Models;
using Library;
using Microsoft.Data.SqlClient;
using Models;

namespace Filtec.Data.Sql;

internal class ProductsHandler(IApplicationDbContext applicationDbContex)
    : BaseHandlerWithTags<Product>(applicationDbContex), IProductsHandler
{
    internal override string SqlSelectAll => "SELECT * FROM Formulas";
    internal override string SqlSelectSingle => "SELECT * FROM Formulas WHERE Id = @Id";
    internal override string SqlAdd => @"INSERT INTO Formulas (Id, Name, UpdateDateTime, Round, Revenue, IsProfitPercentage, Amount, UnitSymbol, UnitOf) VALUES (@Id, @Name, @UpdateDateTime, @Round, @Revenue, @IsProfitPercentage, @Amount, @UnitSymbol, @UnitOf);
";
    internal override string SqlUpdate => @"UPDATE Formulas
SET 
    Name = @Name,
    UpdateDateTime = @UpdateDateTime,
    Round = @Round,
    Revenue = @Revenue,
    IsProfitPercentage = @IsProfitPercentage,
    Amount = @Amount,
    UnitSymbol = @UnitSymbol,
    UnitOf = @UnitOf
    UpdateDateTime=@UpdateDateTime
WHERE Id = @Id;";

    internal override string SqlDelete => "pr_Products_Formula";

    //public override bool Add(Product item)
    //{
    //    item.Id = Guid.NewGuid();
    //    item.CreateDateTime = item.UpdateDateTime = DateTime.Now;
    //    var result = Execute(connection=> AddProduct(connection, item));
    //    return result;
    //}

    public async Task<Product> GetAsync(Guid id)
    {
        var result = await ExecuteAsync(connection => GetAsync(connection,id)).ConfigureAwait(false);
        return result;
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