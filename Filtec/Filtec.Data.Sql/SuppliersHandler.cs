using Dapper.Transaction;
using Filtec.Data.Interface;
using Filtec.Data.Sql.Dependency;
using Filtec.Data.Sql.Handlers;
using Filtec.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;

namespace Filtec.Data.Sql
{
    internal class SuppliersHandler(IApplicationDbContext applicationDbContext, ILogger<SuppliersHandler> logger)
        : HandlerWithTags<Supplier>(applicationDbContext, logger), ISuppliersHandler
    {
        internal override string SqlSelectAll => "SELECT * FROM Suppliers ORDER BY Name";
        internal override string SqlSelectSingle => $"SELECT * FROM Suppliers WHERE Id = @Id;{SelectSubTables}";
        private string SelectSubTables = @"
SELECT * FROM Suppliers_Contact where Id = @Id;
SELECT * FROM Suppliers_SearchTags where SupplierId = @Id;";

        internal override string SqlAdd => @"INSERT INTO Suppliers
           (Id
           ,Name
           ,StartWorkingHours
           ,EndWorkingHours
           ,Description
           ,CreateDateTime
           ,UpdateDateTime)
     VALUES
           (@Id
           ,@Name
           ,@StartWorkingHours
           ,@EndWorkingHours
           ,@Description
           ,@CreateDateTime
           ,@UpdateDateTime);";
        internal override string SqlUpdate { get; }
        internal override string SqlDelete { get; }
        internal override string SqlGetAllTags { get; }
        internal override string SqlGetAllFilterByTags { get; }


        private static void AddRows(Supplier item, SqlTransaction transaction)
        {
            var discounts = item.SupplierContact.Select(id => new { MaterialId = item.Id, SuppliersId = id });
            transaction.Execute("INSERT INTO Materials_Suppliers(Id,Name,Email,Phone,CreateDateTime,UpdateDateTime) VALUES (@MaterialId ,@SuppliersId)", discounts);

            var searchTags = item.SearchTagsIds.Select(searchTagsId => new { SupplierId = item.Id, SearchTagId = searchTagsId });
            transaction.Execute("INSERT INTO Materials_SearchTags(SupplierId,SearchTagId) VALUES (@SupplierId ,@SearchTagId)", searchTags);
        }
    }
}
