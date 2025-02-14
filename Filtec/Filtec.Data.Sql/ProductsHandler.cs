using System.Data;
using Dapper;
using Filtec.Data.Interface;
using Filtec.Data.Sql.Dependency;
using Filtec.Data.Sql.Handlers;
using Filtec.Models;
using Microsoft.Data.SqlClient;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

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
WHERE Id = @Id;";

    internal override string SqlDelete => "pr_Products_Formula";

    public override bool Add(Product item)
    {
        item.Id = Guid.NewGuid();
        item.CreateDateTime = item.UpdateDateTime = DateTime.Now;
        var result = Execute(connection=> AddProduct(connection, item));
        return result;
    }

    private bool AddProduct(SqlConnection connection, Product item)
    {
        using (var transaction = connection.BeginTransaction())
        {
            // Dapper
            var affectedRows1 = connection.Execute(SqlAdd, connection, transaction: transaction);

            // Dapper Transaction
            var affectedRows2 = transaction.Execute(sql, new { CustomerName = "Mark" });
            transaction.Commit();
        }

        return true;
    }
}