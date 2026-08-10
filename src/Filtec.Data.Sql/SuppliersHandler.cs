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

internal class SuppliersHandler(IDbContext applicationDbContext, ILogger<SuppliersHandler> logger)
    : Handler<Supplier>(applicationDbContext, logger), ISuppliersHandler
{
    #region Queries
    internal override string SqlSelectAll => @"SELECT * FROM Suppliers ORDER BY Name;";

    internal override string SqlCanAddUpdate =>
        "SELECT COUNT(1) FROM Suppliers WHERE Name = @Name AND Id <> @Id;";

    // Three referrers, one statement. This is the guard that proves the design: as an injected
    // composition it needed Materials + Packing + Products, all three of which inject ISuppliersHandler
    // on the JSON backend — three singleton cycles, fatal at builder.Build().
    internal override string SqlCanBeDeleted => @"
SELECT (SELECT COUNT(1) FROM Materials_Suppliers WHERE SupplierId = @Id)
     + (SELECT COUNT(1) FROM Packings_Suppliers  WHERE SupplierId = @Id)
     + (SELECT COUNT(1) FROM Products_Suppliers  WHERE SupplierId = @Id);";
    internal override string SqlSelectSingle => $"SELECT * FROM Suppliers WHERE Id = @Id;{SelectSubTables}";
    // Ordered deliberately — see the note in ProductsHandler.
    internal string SelectSubTables = @"
SELECT * FROM Suppliers_Contact where SupplierId = @Id ORDER BY Name;
SELECT SearchTagId FROM Suppliers_SearchTags where SupplierId = @Id ORDER BY SearchTagId;";

    internal override string SqlAdd => @"INSERT INTO Suppliers
           (Id
           ,Name
           ,StartWorkingHours
           ,EndWorkingHours
           ,DaysOfWeek
           ,Description
           ,CreateDateTime
           ,UpdateDateTime)
     VALUES
           (@Id
           ,@Name
           ,@StartWorkingHours
           ,@EndWorkingHours
           ,@DaysOfWeek
           ,@Description
           ,@CreateDateTime
           ,@UpdateDateTime);";

    internal override string SqlUpdate => @"UPDATE Suppliers
   SET Name=@Name
      ,StartWorkingHours=@StartWorkingHours
      ,EndWorkingHours=@EndWorkingHours
      ,DaysOfWeek=@DaysOfWeek
      ,Description=@Description
      ,UpdateDateTime=@UpdateDateTime
 WHERE Id =@Id";
    // Every referencing row goes before the parent. Materials/Products/Packings links stay out of
    // SqlDeleteSubQueries on purpose — Update runs those and would unlink other modules' records.
    internal override string SqlDelete => $@"{SqlDeleteSubQueries}
DELETE FROM Materials_Suppliers WHERE SupplierId = @Id;
DELETE FROM Products_Suppliers  WHERE SupplierId = @Id;
DELETE FROM Packings_Suppliers  WHERE SupplierId = @Id;
DELETE FROM Suppliers WHERE Id= @Id;";

    internal override string SqlDeleteSubQueries => @"
DELETE FROM Suppliers_SearchTags WHERE SupplierId = @Id;
DELETE FROM Suppliers_Contact WHERE SupplierId = @Id;
";
    internal override string SqlGetAllTags => "SELECT st.Id FROM SearchTags AS st INNER JOIN Suppliers_SearchTags AS pst ON st.Id = pst.SearchTagId";
    internal override string SqlGetAllFilterByTags => "SELECT DISTINCT p.* FROM  Suppliers_SearchTags AS pst INNER JOIN Suppliers AS p ON pst.SupplierId = p.Id WHERE pst.SearchTagId in @ids  ORDER BY p.Name";
    #endregion

    protected override Task EnrichAsync(List<Supplier> items) => GetDetailsAsync(items);

    public override async Task<Supplier?> GetAsync(Guid id)
    {
        return await ExecuteAsync(async connection =>
        {
            await using var multi    = await connection.QueryMultipleAsync(SqlSelectSingle, new { Id = id });
            var supplier             = await multi.ReadFirstOrDefaultAsync<Supplier>();
            if (supplier is null) return null;
            supplier.SupplierContact = (await multi.ReadAsync<SupplierContact>()).ToList();
            supplier.SearchTagsIds   = (await multi.ReadAsync<Guid>()).ToList();
            return supplier;
        });
    }

    public async Task<List<Supplier>> GetByIdsAsync(List<Guid> ids)
    {
        var results = await ExecuteAsync(async connection =>
            (await connection.QueryAsync<Supplier>("SELECT * FROM Suppliers WHERE Id in @Ids Order by Name;", new { Ids = ids })).ToList()) ?? [];
        await GetDetailsAsync(results);
        return results;
    }

    public override async Task AddRowsAsync(Supplier item, DbTransaction transaction)
    {
        await transaction.ExecuteAsync(SqlDeleteSubQueries, new { item.Id });

        var date = DateTime.UtcNow;
        var contacts = item.SupplierContact.Select(c => new
        {
            SupplierId     = item.Id,
            c.Name,
            c.Email,
            c.Phone,
            CreateDateTime = c.IsUpdate ? c.CreateDateTime : date,
            UpdateDateTime = date
        });
        await transaction.ExecuteAsync(
            "INSERT INTO Suppliers_Contact(SupplierId,Name,Email,Phone,CreateDateTime,UpdateDateTime) VALUES (@SupplierId,@Name,@Email,@Phone,@CreateDateTime,@UpdateDateTime)",
            contacts);

        var searchTags = item.SearchTagsIds.Select(id => new { SupplierId = item.Id, SearchTagId = id });
        await transaction.ExecuteAsync(
            "INSERT INTO Suppliers_SearchTags(SupplierId,SearchTagId) VALUES (@SupplierId,@SearchTagId)",
            searchTags);
    }

    private async Task GetDetailsAsync(List<Supplier> items)
    {
        await ParallelRequestAsync(items, async (connection, item) =>
        {
            await using var multi    = await connection.QueryMultipleAsync(SelectSubTables, new { item.Id });
            item.SupplierContact     = (await multi.ReadAsync<SupplierContact>()).ToList();
            item.SearchTagsIds       = (await multi.ReadAsync<Guid>()).ToList();
        });
    }
}