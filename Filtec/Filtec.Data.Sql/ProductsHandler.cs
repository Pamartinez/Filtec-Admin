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

    internal override string SqlDelete => @"DECLARE @Result INT;
BEGIN TRANSACTION;

BEGIN TRY
    DELETE FROM Formula_SearchTags WHERE FormulaId = @Id;
    DELETE FROM Formula_Discounts WHERE FormulaId = @Id;
    DELETE FROM Formula_Materials WHERE FormulaId = @Id;
    DELETE FROM Formula WHERE Id = @Id;

    COMMIT TRANSACTION; 
    SET @Result = 1; -- Success
END TRY
BEGIN CATCH
    ROLLBACK TRANSACTION; 
    SET @Result = 0; -- Failure

    -- Optionally, log the error
    PRINT ERROR_MESSAGE();
END CATCH;

SELECT @Result AS Result;";
}