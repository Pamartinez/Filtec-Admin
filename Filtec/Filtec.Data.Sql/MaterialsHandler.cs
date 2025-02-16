using Dapper;
using Data.Interface;
using Filtec.Data.Sql.Dependency;
using Filtec.Data.Sql.Handlers;
using Microsoft.Extensions.Logging;
using Prices.Calculation.Models;

namespace Filtec.Data.Sql;

internal class MaterialsHandler(IApplicationDbContext applicationDbContext, ILogger<MaterialsHandler> logger)
    : BaseHandlerWithTags<Material>(applicationDbContext, logger), IMaterialsHandler
{
    #region Queries
    internal override string SqlSelectAll => "SELECT * FROM Materials;";
    internal override string SqlSelectSingle => "SELECT * FROM Materials WHERE Id = @Id;";
    internal override string SqlAdd => @"INSERT INTO Materials 
    (Id, 
    Name, 
    UnitSymbol, 
    UnitOf, 
    Amount, 
    Price, 
    CreateDateTime, 
    UpdateDateTime) 
VALUES 
    (@Id, 
    @Name, 
    @UnitSymbol, 
    @UnitOf, 
    @Amount,
    @Price, 
    @CreateDateTime, 
    @UpdateDateTime);
";
    internal override string SqlUpdate => @"UPDATE Materials
SET 
    Name = @Name,
    UnitSymbol = @UnitSymbol,
    UnitOf = @UnitOf,
    Amount = @Amount,
    Price = @Price,
    UpdateDateTime = @UpdateDateTime
WHERE Id = @Id;";

    internal override string SqlDelete => @"
DELETE FROM Materials_SearchTags WHERE MaterialId = @Id;
DELETE FROM Materials WHERE Id = @Id;";
    internal string CanDelete => "SELECT COUNT(*) FROM Formula_Materials WHERE MaterialId = @Id";
    internal override string SqlGetAllTags => "SELECT st.Id FROM SearchTags AS st INNER JOIN Materials_SearchTags AS mst  ON st.Id = mst.SearchTagId";
    internal override string SqlGetAllFilterByTags => "SELECT m.* FROM Materials AS m INNER JOIN Materials_SearchTags AS mst ON m.Id = mst.MaterialId WHERE mst.MaterialId =  in @ids";
    #endregion

    public bool CanByDeleted(Guid materialId)
    {
        var result = Execute(connection => connection.ExecuteScalar<int>(CanDelete, new { Id = materialId }));
        return result == 0;
    }
}