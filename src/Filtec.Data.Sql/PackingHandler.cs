using System.Data.Common;
using Dapper;
using Dapper.Transaction;
using Filtec.Data.Interface;
using Filtec.Data.Sql.Database;
using Filtec.Data.Sql.Handlers;
using Filtec.Models;
using Microsoft.Extensions.Logging;

namespace Filtec.Data.Sql;

internal class PackingHandler(IDbContext applicationDbContext, ILogger<PackingHandler> logger)
    : HandlerWithTags<Packing>(applicationDbContext, logger), IPackingHandler
{
    internal override string SqlSelectAll    => "SELECT * FROM Packings ORDER BY Name;";
    internal override string SqlSelectSingle => $"SELECT * FROM Packings WHERE Id = @Id;{SelectSubTables}";
    private string SelectSubTables = @"
SELECT SearchTagId FROM Packings_SearchTags WHERE PackingId = @Id;
SELECT SupplierId  FROM Packings_Suppliers  WHERE PackingId = @Id;";

    internal override string SqlAdd => @"INSERT INTO Packings
    (Id, Name, UnitOf, UnitSymbol, Capacidad, Price, Description, CreateDateTime, UpdateDateTime)
VALUES
    (@Id, @Name, @UnitOf, @UnitSymbol, @Capacidad, @Price, @Description, @CreateDateTime, @UpdateDateTime);";

    internal override string SqlUpdate => @"UPDATE Packings SET
    Name=@Name, UnitOf=@UnitOf, UnitSymbol=@UnitSymbol,
    Capacidad=@Capacidad, Price=@Price, Description=@Description, UpdateDateTime=@UpdateDateTime
WHERE Id=@Id;";

    internal override string SqlDelete => $"{SqlDeleteSubQueries}\r\nDELETE FROM Packings WHERE Id=@Id;";
    internal override string SqlDeleteSubQueries => @"
DELETE FROM Packings_SearchTags WHERE PackingId = @Id;
DELETE FROM Packings_Suppliers  WHERE PackingId = @Id;";

    internal override string SqlGetAllTags => @"SELECT st.Id FROM SearchTags AS st
INNER JOIN Packings_SearchTags AS pst ON st.Id = pst.SearchTagId";

    internal override string SqlGetAllFilterByTags => @"SELECT p.* FROM Packings AS p
INNER JOIN Packings_SearchTags AS pst ON p.Id = pst.PackingId
WHERE pst.SearchTagId IN @ids ORDER BY p.Name";

    private const string SqlGetPackingsSuppliers = @"SELECT p.Id, p.Name, s.Name AS SupplierName
FROM Packings AS p
INNER JOIN Packings_Suppliers AS ps ON p.Id = ps.PackingId
INNER JOIN Suppliers AS s ON ps.SupplierId = s.Id
ORDER BY p.Name, s.Name";

    internal string CanDelete => "SELECT COUNT(*) FROM Presentaciones WHERE PackingId = @Id";

    public async Task<bool> CanBeDeletedAsync(Guid packingId)
    {
        var count = await ExecuteAsync(async connection =>
            await connection.ExecuteScalarAsync<int>(CanDelete, new { Id = packingId }));
        return count == 0;
    }

    public async Task<bool> IsSupplierUsedAsync(Guid supplierId)
    {
        var count = await ExecuteAsync(async connection => await connection.ExecuteScalarAsync<int>(
            "SELECT COUNT(*) FROM Packings_Suppliers WHERE SupplierId = @Id", new { Id = supplierId }));
        return count > 0;
    }

    public async Task<List<SupplierInfo>> GetSuppliersAsync()
        => await ExecuteAsync(async connection =>
            (await connection.QueryAsync<SupplierInfo>(SqlGetPackingsSuppliers)).ToList()) ?? [];

    public override async Task<List<Packing>> GetListAsync()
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

    public override async Task<Packing?> GetAsync(Guid id)
    {
        return await ExecuteAsync(async connection =>
        {
            await using var multi = await connection.QueryMultipleAsync(SqlSelectSingle, new { Id = id });
            var item           = await multi.ReadFirstAsync<Packing>();
            item.SearchTagsIds = (await multi.ReadAsync<Guid>()).ToList();
            item.Suppliers     = (await multi.ReadAsync<Guid>()).ToList();
            return item;
        });
    }

    public override Task<bool> AddAsync(Packing item) => base.AddAsync(item);

    public override async Task AddRowsAsync(Packing item, DbTransaction transaction)
    {
        await transaction.ExecuteAsync(SqlDeleteSubQueries, new { item.Id });

        var suppliers  = item.Suppliers.Select(id => new { PackingId = item.Id, SupplierId = id });
        await transaction.ExecuteAsync("INSERT INTO Packings_Suppliers(PackingId,SupplierId) VALUES (@PackingId,@SupplierId)", suppliers);

        var searchTags = item.SearchTagsIds.Select(id => new { PackingId = item.Id, SearchTagId = id });
        await transaction.ExecuteAsync("INSERT INTO Packings_SearchTags(PackingId,SearchTagId) VALUES (@PackingId,@SearchTagId)", searchTags);
    }

}
