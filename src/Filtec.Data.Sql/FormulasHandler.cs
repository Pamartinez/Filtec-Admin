using System.Data.Common;
using Dapper.Transaction;
using Dapper;
using Filtec.Data.Interface;
using Filtec.Data.Sql.Database;
using Filtec.Data.Sql.Dependency;
using Filtec.Data.Sql.Handlers;
using Filtec.Models;
using Microsoft.Extensions.Logging;

namespace Filtec.Data.Sql;

internal class FormulasHandler(IDbContext applicationDbContext, ILogger<FormulasHandler> logger)
    : HandlerWithTags<Formula>(applicationDbContext, logger), IFormulasHandler
{
    #region Queries

    internal override string SqlSelectAll => "SELECT * FROM Formulas ORDER BY Name";
    internal override string SqlSelectSingle => $"SELECT * FROM Formulas WHERE Id = @Id;{SelectSubTables}";

    private string SelectSubTables => @"
SELECT * FROM Formulas_Materials where FormulaId = @Id;
SELECT SearchTagId FROM Formulas_SearchTags where FormulaId = @Id
";

    internal override string SqlAdd => @"INSERT INTO Formulas
    (Id, Name, Description, Amount, UnitSymbol, UnitOf, Cost, CreateDateTime, UpdateDateTime)
VALUES
    (@Id, @Name, @Description, @Amount, @UnitSymbol, @UnitOf, @Cost, @CreateDateTime, @UpdateDateTime);
";

    internal override string SqlUpdate => @"UPDATE Formulas SET
    Name           = @Name,
    Description    = @Description,
    Amount         = @Amount,
    UnitSymbol     = @UnitSymbol,
    UnitOf         = @UnitOf,
    Cost           = @Cost,
    UpdateDateTime = @UpdateDateTime
WHERE Id = @Id;";

    internal override string SqlDelete => $"{SqlDeleteSubQueries}\r\nDELETE FROM Formulas WHERE Id=@Id;";

    internal override string SqlDeleteSubQueries => @"
DELETE FROM Formulas_Materials WHERE FormulaId = @Id;
DELETE FROM Formulas_SearchTags WHERE FormulaId = @Id;";

    internal override string SqlGetAllTags => "SELECT st.Id FROM SearchTags AS st INNER JOIN Formulas_SearchTags AS pst ON st.Id = pst.SearchTagId";
    internal override string SqlGetAllFilterByTags => "SELECT f.* FROM Formulas_SearchTags AS fst INNER JOIN Formulas AS f ON fst.FormulaId = f.Id WHERE fst.SearchTagId in @ids ORDER BY f.Name";

    public override async Task<List<Formula>> GetListAsync()
    {
        var items = await base.GetListAsync();
        await ParallelRequestAsync(items, async (connection, item) =>
        {
            await using var multi  = await connection.QueryMultipleAsync(SelectSubTables, new { Id = item.Id });
            item.Materials     = (await multi.ReadAsync<MaterialItem>()).ToList();
            item.SearchTagsIds = (await multi.ReadAsync<Guid>()).ToList();
        });
        return items;
    }

    public override async Task<Formula?> GetAsync(Guid id)
    {
        return await ExecuteAsync(async connection =>
        {
            await using var multi  = await connection.QueryMultipleAsync(SqlSelectSingle, new { Id = id });
            var formula            = await multi.ReadFirstAsync<Formula>();
            formula.Materials     = (await multi.ReadAsync<MaterialItem>()).ToList();
            formula.SearchTagsIds = (await multi.ReadAsync<Guid>()).ToList();
            return formula;
        });
    }

    public async Task<List<Formula>> GetByMaterialIdAsync(Guid materialId)
    {
        var sql = "SELECT f.* FROM Formulas_Materials AS fm INNER JOIN Formulas AS f ON fm.FormulaId = f.Id WHERE fm.MaterialId = @Id;";
        return await ExecuteAsync(async connection =>
            (await connection.QueryAsync<Formula>(sql, new { Id = materialId })).ToList()) ?? [];
    }

    public override async Task AddRowsAsync(Formula item, DbTransaction transaction)
    {
        await transaction.ExecuteAsync(SqlDeleteSubQueries, new { item.Id });

        var materials = item.Materials.Select(m => new { m.MaterialId, FormulaId = item.Id, m.UnitOf, m.UnitSymbol, m.Amount, m.Round });
        await transaction.ExecuteAsync("INSERT INTO Formulas_Materials (MaterialId,FormulaId,UnitSymbol,Amount,Round) VALUES (@MaterialId,@FormulaId,@UnitSymbol,@Amount,@Round)", materials);

        var searchTags = item.SearchTagsIds.Select(id => new { FormulaId = item.Id, SearchTagId = id });
        await transaction.ExecuteAsync("INSERT INTO Formulas_SearchTags(FormulaId,SearchTagId) VALUES (@FormulaId,@SearchTagId)", searchTags);
    }

    #endregion
}
