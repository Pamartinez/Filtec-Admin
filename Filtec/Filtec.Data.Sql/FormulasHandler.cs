using Data.Interface;
using Filtec.Data.Sql.Dependency;
using Filtec.Data.Sql.Handlers;
using Microsoft.Extensions.Logging;
using Models;

namespace Filtec.Data.Sql
{
    internal class FormulasHandler(IApplicationDbContext applicationDbContex, ILogger<ProductsHandler> logger)
        : BaseHandlerWithTags<Formula>(applicationDbContex), IFormulasHandler
    {
        public List<Formula> GetByMaterialId(Guid materialId)
        {
            //var results = Repo.Where(p => p.Materials.Any(f => f.MaterialId == materialId)).ToList();
            //return results;
            return null;
        }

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
    }
}