using Dapper;
using Dapper.Transaction;
using Filtec.Data.Interface;
using Filtec.Data.Sql.Database;
using Filtec.Data.Sql.Handlers;
using Filtec.Models;
using Microsoft.Extensions.Logging;
using System.Data.Common;

namespace Filtec.Data.Sql;

internal class MaterialsHandler(IDbContext applicationDbContext, ILogger<MaterialsHandler> logger)
    : Handler<Material>(applicationDbContext, logger), IMaterialsHandler
{
    #region Queries
    internal override string SqlSelectAll => @"SELECT * FROM Materials ORDER BY Name;";

    internal override string SqlCanAddUpdate => "SELECT COUNT(1) FROM Materials WHERE Name = @Name AND Id <> @Id;";

    // Blocked while any fórmula lists the material as an ingredient. Formulas_Materials belongs to
    // FormulasHandler; reading it here is why this handler needs no IFormulasHandler injected.
    internal override string SqlCanBeDeleted =>
        "SELECT COUNT(1) FROM Formulas_Materials WHERE MaterialId = @Id;";
    internal override string SqlSelectSingle => $"SELECT * FROM Materials WHERE Id = @Id;{SelectSubTables}";
    // Ordered deliberately — see the note in ProductsHandler.
    private string SelectSubTables = @"
SELECT SearchTagId FROM Materials_SearchTags where MaterialId = @Id ORDER BY SearchTagId;
SELECT SupplierId FROM Materials_Suppliers where MaterialId = @Id ORDER BY SupplierId;";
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
    internal override string SqlDelete => $"{SqlDeleteSubQueries}\r\nDELETE FROM Materials WHERE Id=@Id;";
    internal override string SqlDeleteSubQueries => @"
DELETE FROM Materials_SearchTags WHERE MaterialId = @Id;
DELETE FROM Materials_Suppliers WHERE MaterialId = @Id;";
    internal override string SqlGetAllTags => "SELECT st.Id FROM SearchTags AS st INNER JOIN Materials_SearchTags AS mst  ON st.Id = mst.SearchTagId";
    internal override string SqlGetAllFilterByTags => @"SELECT DISTINCT m.* FROM Materials AS m INNER JOIN Materials_SearchTags AS mst ON m.Id = mst.MaterialId WHERE mst.SearchTagId in @ids ORDER BY m.Name";
    #endregion

    protected override Task EnrichAsync(List<Material> items) =>
        ParallelRequestAsync(items, async (connection, item) =>
        {
            await using var multi = await connection.QueryMultipleAsync(SelectSubTables, new { Id = item.Id });
            item.SearchTagsIds = (await multi.ReadAsync<Guid>()).ToList();
            item.Suppliers = (await multi.ReadAsync<Guid>()).ToList();
        });

    public override async Task<Material?> GetAsync(Guid id)
    {
        return await ExecuteAsync(async connection =>
        {
            await using var multi = await connection.QueryMultipleAsync(SqlSelectSingle, new { Id = id });
            var material = await multi.ReadFirstOrDefaultAsync<Material>();
            if (material is null) return null;
            material.SearchTagsIds = (await multi.ReadAsync<Guid>()).ToList();
            material.Suppliers = (await multi.ReadAsync<Guid>()).ToList();
            return material;
        });
    }

    public override Task<bool> AddAsync(Material item) => base.AddAsync(item);

    public override async Task AddRowsAsync(Material item, DbTransaction transaction)
    {
        await transaction.ExecuteAsync(SqlDeleteSubQueries, new { item.Id });

        var suppliers = item.Suppliers.Select(id => new { MaterialId = item.Id, SupplierId = id });
        await transaction.ExecuteAsync("INSERT INTO Materials_Suppliers(MaterialId,SupplierId) VALUES (@MaterialId,@SupplierId)", suppliers);

        var searchTags = item.SearchTagsIds.Select(id => new { MaterialId = item.Id, SearchTagId = id });
        await transaction.ExecuteAsync("INSERT INTO Materials_SearchTags(MaterialId,SearchTagId) VALUES (@MaterialId,@SearchTagId)", searchTags);
    }

    private const string SqlGetMaterialsSuppliers = @"SELECT m.Id, m.Name, s.Name AS SupplierName
FROM Materials AS m
INNER JOIN Materials_Suppliers AS ms ON m.Id = ms.MaterialId
INNER JOIN Suppliers AS s ON ms.SupplierId = s.Id
ORDER BY m.Name, s.Name";

    public async Task<List<SupplierInfo>> GetSuppliersAsync()
    {
        return await ExecuteAsync(async connection =>
            (await connection.QueryAsync<SupplierInfo>(SqlGetMaterialsSuppliers)).ToList()) ?? [];
    }
}