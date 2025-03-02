using Dapper.Transaction;
using Dapper;
using Filtec.Data.Interface;
using Filtec.Data.Sql.Dependency;
using Filtec.Data.Sql.Handlers;
using Filtec.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;

namespace Filtec.Data.Sql;

internal class FormulasHandler(IApplicationDbContext applicationDbContext, ILogger<FormulasHandler> logger)
    : HandlerWithTags<Formula>(applicationDbContext, logger), IFormulasHandler
{
    #region Queries

    internal override string SqlSelectAll => "SELECT * FROM Formulas ORDER BY Name";
    internal override string SqlSelectSingle => $"SELECT * FROM Formulas WHERE Id = @Id;{SelectSubTables}";

    private string SelectSubTables = @"
SELECT * FROM Formulas_Materials where FormulaId = @Id;
SELECT * FROM Formulas_Discounts where FormulaId = @Id;
SELECT SearchTagId FROM Formulas_SearchTags where FormulaId = @Id
";

    internal override string SqlAdd => @"INSERT INTO Formulas 
	(Id, 
	Name, 
	Round, 
	Revenue,
	IsProfitPercentage, 
	Amount, 
    Tax,
	UnitSymbol, 
	UnitOf,
    CreateDateTime,
    UpdateDateTime) 
VALUES 
	(@Id, 
	@Name, 
	@Round, 
	@Revenue, 
	@IsProfitPercentage, 
	@Amount,
	@Tax,
	@UnitSymbol, 
	@UnitOf,
    @CreateDateTime,
    @UpdateDateTime);
";

    internal override string SqlUpdate => @"UPDATE Formulas
SET 
    Name = @Name,
    Round = @Round,
    Revenue = @Revenue,
    IsProfitPercentage = @IsProfitPercentage,
    Amount = @Amount,
    Tax = @Tax,
    UnitSymbol = @UnitSymbol,
    UnitOf = @UnitOf,
    UpdateDateTime=@UpdateDateTime
WHERE Id = @Id;";

    internal override string SqlDelete => $"{SqlDeleteDiscountsAndSearchTags}\r\nDELETE FROM Formulas WHERE Id=@Id;";

    internal override string SqlDeleteDiscountsAndSearchTags => @"
DELETE FROM Formulas_Materials WHERE FormulaId = @Id;
DELETE FROM Formulas_Discounts WHERE FormulaId = @Id;
DELETE FROM Formulas_SearchTags WHERE FormulaId = @Id;";

    internal override string SqlGetAllTags => "SELECT st.Id FROM SearchTags AS st INNER JOIN Formulas_SearchTags AS pst ON st.Id = pst.SearchTagId";
    internal override string SqlGetAllFilterByTags => "SELECT f.* FROM  Formulas_SearchTags AS fst INNER JOIN Formulas AS f ON fst.FormulaId = f.Id WHERE fst.SearchTagId in @ids ORDER BY f.Name";

    public override List<Formula> GetList()
    {
        var items = base.GetList();
        ParallelRequest(items, (connection, item) =>
        {
            using (var multi = connection.QueryMultiple(SelectSubTables, new { Id = item.Id }))
            {
                item.Materials = multi.Read<MaterialItem>().ToList();
                item.Discounts = multi.Read<DiscountItem>().ToList();
                item.SearchTagsIds = multi.Read<Guid>().ToList();
            }
        });
        return items;
    }

    public override Formula Get(Guid id)
    {
        var result = Execute(connection =>
        {
            using (var multi = connection.QueryMultiple(SqlSelectSingle, new { Id = id }))
            {
                var product = multi.ReadFirst<Formula>();
                product.Materials = multi.Read<MaterialItem>().ToList();
                product.Discounts = multi.Read<DiscountItem>().ToList();
                product.SearchTagsIds = multi.Read<Guid>().ToList();
                return product;
            }
        });
        return result;
    }

    public List<Formula> GetByMaterialId(Guid materialId)
    {
        var sql = "SELECT f.* FROM Formula_Materials AS fm INNER JOIN  Formulas AS f ON fm.FormulaId = f.Id WHERE fm.MaterialId = @Id;";
        var results = Execute(connection => connection.Query<Formula>(sql, new{ Id = materialId }).ToList());
        return results;
    }

    public override void AddRows(Formula item, SqlTransaction transaction)
    {
        var materials = item.Materials.Select(m => new {  m.MaterialId, FormulaId = item.Id, m.UnitOf, m.UnitSymbol, m.Amount, m.Round });
        transaction.Execute("INSERT INTO Formula_Materials (MaterialId,FormulaId,UnitSymbol,Amount,Round) VALUES (@MaterialId, @FormulaId, @UnitSymbol, @Amount, @Round)", materials);

        var discounts = item.Discounts.Select(discount => new { FormulaId = item.Id, discount.From, discount.To, discount.Discount });
        transaction.Execute("INSERT INTO Formula_Discounts(FormulaId,[From],[To],Discount) VALUES (@FormulaId, @From, @To, @Discount)", discounts);

        var searchTags = item.SearchTagsIds.Select(searchTagsId => new { FormulaId = item.Id, SearchTagId = searchTagsId });
        transaction.Execute("INSERT INTO Formula_SearchTags(FormulaId,SearchTagId) VALUES (@FormulaId, @SearchTagId)", searchTags);
    }


    #endregion
}