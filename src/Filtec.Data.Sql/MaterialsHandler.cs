using System.Data.Common;
using Dapper;
using Dapper.Transaction;
using Filtec.Data.Interface;
using Filtec.Data.Sql.Database;
using Filtec.Data.Sql.Dependency;
using Filtec.Data.Sql.Handlers;
using Filtec.Models;
using Microsoft.Extensions.Logging;

namespace Filtec.Data.Sql;

internal class MaterialsHandler(IDbContext applicationDbContext, ILogger<MaterialsHandler> logger)
    : HandlerWithTags<Material>(applicationDbContext, logger), IMaterialsHandler
{
    #region Queries
    internal override string SqlSelectAll => @"SELECT * FROM Materials ORDER BY Name;";
    internal override string SqlSelectSingle => $"SELECT * FROM Materials WHERE Id = @Id;{SelectSubTables}";
    private string SelectSubTables= @"
SELECT SearchTagId FROM Materials_SearchTags where MaterialId = @Id;
SELECT SupplierId FROM Materials_Suppliers where MaterialId = @Id;";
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
    internal string CanDelete => "SELECT COUNT(*) FROM Formulas_Materials WHERE MaterialId = @Id";
    internal override string SqlGetAllTags => "SELECT st.Id FROM SearchTags AS st INNER JOIN Materials_SearchTags AS mst  ON st.Id = mst.SearchTagId";
    internal override string SqlGetAllFilterByTags => @"SELECT m.* FROM Materials AS m INNER JOIN Materials_SearchTags AS mst ON m.Id = mst.MaterialId WHERE mst.SearchTagId in @ids ORDER BY m.Name";
    #endregion

    public async Task<bool> CanByDeletedAsync(Guid materialId)
    {
        var result = await ExecuteAsync(async connection =>
            await connection.ExecuteScalarAsync<int>(CanDelete, new { Id = materialId }));
        return result == 0;
    }

    public async Task<bool> IsSupplierUsedAsync(Guid supplierId)
    {
        var count = await ExecuteAsync(async connection => await connection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM Materials_Suppliers WHERE SupplierId = @Id", new { Id = supplierId }));
        return count > 0;
    }

    public override async Task<List<Material>> GetListAsync()
    {
        var items = await base.GetListAsync();
        await ParallelRequestAsync(items, async (connection, item) =>
        {
            await using var multi = await connection.QueryMultipleAsync(SelectSubTables, new { Id = item.Id });
            item.SearchTagsIds = (await multi.ReadAsync<Guid>()).ToList();
            item.Suppliers     = (await multi.ReadAsync<Guid>()).ToList();
        });
        return items;
    }

    public override async Task<Material?> GetAsync(Guid id)
    {
        return await ExecuteAsync(async connection =>
        {
            await using var multi  = await connection.QueryMultipleAsync(SqlSelectSingle, new { Id = id });
            var material           = await multi.ReadFirstAsync<Material>();
            material.SearchTagsIds = (await multi.ReadAsync<Guid>()).ToList();
            material.Suppliers     = (await multi.ReadAsync<Guid>()).ToList();
            return material;
        });
    }

    public override Task<bool> AddAsync(Material item) => base.AddAsync(item);

    public override async Task<List<Material>> GetListAsync(List<Guid> tags)
    {
        if (!tags.Any()) return await GetListAsync();
        var items = await ExecuteAsync(async connection =>
            (await connection.QueryAsync<Material>(SqlGetAllFilterByTags, new { ids = tags })).ToList()) ?? [];
        await ParallelRequestAsync(items, async (connection, item) =>
        {
            await using var multi = await connection.QueryMultipleAsync(SelectSubTables, new { Id = item.Id });
            item.SearchTagsIds = (await multi.ReadAsync<Guid>()).ToList();
            item.Suppliers     = (await multi.ReadAsync<Guid>()).ToList();
        });
        return items;
    }

    public override async Task AddRowsAsync(Material item, DbTransaction transaction)
    {
        await transaction.ExecuteAsync(SqlDeleteSubQueries, new { item.Id });

        var suppliers  = item.Suppliers.Select(id => new { MaterialId = item.Id, SupplierId = id });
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