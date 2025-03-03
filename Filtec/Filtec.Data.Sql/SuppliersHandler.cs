using Dapper;
using Dapper.Transaction;
using DocumentFormat.OpenXml.Spreadsheet;
using Filtec.Data.Interface;
using Filtec.Data.Sql.Dependency;
using Filtec.Data.Sql.Handlers;
using Filtec.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;

namespace Filtec.Data.Sql;

internal class SuppliersHandler(IApplicationDbContext applicationDbContext, ILogger<SuppliersHandler> logger)
    : HandlerWithTags<Supplier>(applicationDbContext, logger), ISuppliersHandler
{
    #region Queries
    internal override string SqlSelectAll => @"SELECT * FROM Suppliers ORDER BY Name;";
    internal override string SqlSelectSingle => $"SELECT * FROM Suppliers WHERE Id = @Id;{SelectSubTables}";
    internal string SelectSubTables = @"
SELECT * FROM Suppliers_Contact where SupplierId = @Id;
SELECT SearchTagId FROM Suppliers_SearchTags where SupplierId = @Id;";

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
    internal override string SqlDelete => $@"{SqlDeleteDiscountsAndSearchTags}DELETE FROM Suppliers WHERE Id= @Id;
DELETE FROM Materials_Suppliers where SupplierId = @Id;
DELETE FROM Products_Suppliers where SupplierId = @Id;";

    internal override string SqlDeleteDiscountsAndSearchTags => @"
DELETE FROM Suppliers_SearchTags WHERE SupplierId = @Id;
DELETE FROM Suppliers_Contact WHERE SupplierId = @Id;
";
    internal override string SqlGetAllTags => "SELECT st.Id FROM SearchTags AS st INNER JOIN Suppliers_SearchTags AS pst ON st.Id = pst.SearchTagId";
    internal override string SqlGetAllFilterByTags => "SELECT p.* FROM  Suppliers_SearchTags AS pst INNER JOIN Suppliers AS p ON pst.SupplierId = p.Id WHERE pst.SearchTagId in @ids  ORDER BY p.Name";
    #endregion

    public override List<Supplier> GetList()
    {
        var items = base.GetList();
        GetDetails(items);
        return items;
    }

    public override Supplier Get(Guid id)
    {
        var result = Execute(connection =>
        {
            using (var multi = connection.QueryMultiple(SqlSelectSingle, new { Id = id }))
            {
                var product = multi.ReadFirst<Supplier>();
                product.SupplierContact = multi.Read<SupplierContact>().ToList();
                product.SearchTagsIds = multi.Read<Guid>().ToList();

                return product;
            }
        });
        return result;
    }

    public override List<Supplier> GetList(List<Guid> tags)
    {
        if (!tags.Any()) return GetList();

        var items = Execute(connection => connection.Query<Supplier>(SqlGetAllFilterByTags, new { ids = tags }).ToList());
        ParallelRequest(items, (connection, product) =>
        {
            using (var multi = connection.QueryMultiple(SelectSubTables, new { Id = product.Id }))
            {
                product.SupplierContact = multi.Read<SupplierContact>().ToList();
                product.SearchTagsIds = multi.Read<Guid>().ToList();
            }
        });

        return items;
    }

    public override void AddRows(Supplier item, SqlTransaction transaction)
    {
        var date = DateTime.UtcNow;
        var discounts = item.SupplierContact.Select(c => new
        {
            SupplierId = item.Id,
            c.Name,
            c.Email,
            c.Phone,
            CreateDateTime = c.IsUpdate ? c.CreateDateTime : date,
            UpdateDateTime = date
        });

        transaction.Execute("INSERT INTO Suppliers_Contact(SupplierId,Name,Email,Phone,CreateDateTime,UpdateDateTime) VALUES (@SupplierId,@Name,@Email,@Phone,@CreateDateTime,@UpdateDateTime)", discounts);

        var searchTags = item.SearchTagsIds.Select(searchTagsId => new { SupplierId = item.Id, SearchTagId = searchTagsId });
        transaction.Execute("INSERT INTO Suppliers_SearchTags(SupplierId,SearchTagId) VALUES (@SupplierId ,@SearchTagId)", searchTags);
    }

    public List<Supplier> GeList(List<Guid> ids)
    {
        var results = Execute(connection => connection.Query<Supplier>("SELECT * FROM Suppliers WHERE Id in @Ids Order by Name;", new { Ids = ids }).ToList());
        GetDetails(results);
        return results;
    }

    private void GetDetails(List<Supplier> results)
    {
        ParallelRequest(results, (connection, items) =>
        {
            using (var multi = connection.QueryMultiple(SelectSubTables, new { Id = items.Id }))
            {
                items.SupplierContact = multi.Read<SupplierContact>().ToList();
                items.SearchTagsIds = multi.Read<Guid>().ToList();
            }
        });
    }
}