using System.Data;
using Filtec.Data.Interface;
using Filtec.Data.Sql.Dependency;
using Filtec.Data.Sql.Handlers;
using Filtec.Models;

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

    internal override CommandType SqlDeleteCommandType => CommandType.StoredProcedure;
    internal override string SqlDelete => "pr_Products_Formula";

}