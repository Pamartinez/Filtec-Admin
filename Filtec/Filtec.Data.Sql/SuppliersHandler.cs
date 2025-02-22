using Dapper;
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
        internal override string SqlSelectAll => @"SELECT s.*, ISNULL(sc.ContactsCount, 0) AS ContactsCount FROM Suppliers s
LEFT JOIN (
    SELECT SupplierId, COUNT(1) AS ContactsCount
    FROM Suppliers_Contact
    GROUP BY SupplierId
) sc ON s.Id = sc.SupplierId
ORDER BY Name;";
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

        internal override string SqlUpdate => @"UPDATE Suppliers
   SET Name=@Name
      ,StartWorkingHours=@StartWorkingHours
      ,EndWorkingHours=@EndWorkingHours
      ,Description=@Description
      ,UpdateDateTime=@UpdateDateTime
 WHERE Id =@Id";
        internal override string SqlDelete => $"DELETE FROM Suppliers WHERE Id= @Id{SqlDeleteDiscountsAndSearchTags}";
        internal string SqlDeleteDiscountsAndSearchTags => @"
DELETE FROM Materials_SearchTags WHERE SupplierId = @Id;
DELETE FROM Materials_Suppliers WHERE SupplierId = @Id;";
        internal override string SqlGetAllTags { get; }
        internal override string SqlGetAllFilterByTags { get; }

        public override List<Supplier> GetList()
        {
            var products = base.GetList();
            var options = new ParallelOptions { MaxDegreeOfParallelism = 10 };
            Parallel.ForEach(products, options, (product, cancellationToken) =>
            {
                try
                {
                    var connection = GetConnection();
                    using (var multi = connection.QueryMultiple(SelectSubTables, new { Id = product.Id }))
                    {
                        product.SupplierContact = multi.Read<SupplierContact>().ToList();
                        product.SearchTagsIds = multi.Read<Guid>().ToList();
                    }
                }
                catch (Exception ex)
                {
                    Logger.LogError(ex, "Database error occurred");
                }
            });

            return products;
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

        public override bool Add(Supplier item)
        {
            var result = ExecuteTransaction(transaction =>
            {
                item.Id = Guid.NewGuid();
                item.CreateDateTime = item.UpdateDateTime = DateTime.Now;
                var affectedRows = transaction.Execute(SqlAdd, item);

                if (affectedRows == 1)
                {
                    AddRows(item, transaction);
                }
                else
                {
                    transaction.Rollback();
                    throw new Exception($"Add fail for Supplier: {item.Id}");
                }
            });

            return result;
        }

        public override bool Update(Supplier item)
        {
            var result = ExecuteTransaction(transaction =>
            {
                item.UpdateDateTime = DateTime.Now;
                var affectedRows = transaction.Execute(SqlUpdate, item);

                if (affectedRows == 1)
                {
                    transaction.Execute(SqlDeleteDiscountsAndSearchTags, new { Id = item.Id });
                    AddRows(item, transaction);
                }
                else
                {
                    transaction.Rollback();
                    throw new Exception($"Update fail for Supplier: {item.Id}");
                }
            });

            return result;
        }

        public override bool Remove(Guid id)
        {
            var result = ExecuteTransaction(transaction =>
            {
                transaction.Execute(SqlDelete, new { Id = id });
            });

            return result;
        }

        private static void AddRows(Supplier item, SqlTransaction transaction)
        {
            var discounts = item.SupplierContact.Select(c => new
            {
                Id = c.IsUpdate ? c.Id : Guid.NewGuid(),
                SupplierId = item.Id,
                c.Name,
                c.Email,
                c.Phone,
                CreateDateTime = c.IsUpdate ? c.CreateDateTime : DateTime.UtcNow,
                UpdateDateTime = DateTime.UtcNow
            });

            transaction.Execute("INSERT INTO Suppliers_Contact(Id,SupplierId,Name,Email,Phone,CreateDateTime,UpdateDateTime) VALUES (@Id,@SupplierId,@Name,@Email,@Phone,@CreateDateTime,@UpdateDateTime)", discounts);

            var searchTags = item.SearchTagsIds.Select(searchTagsId => new { SupplierId = item.Id, SearchTagId = searchTagsId });
            transaction.Execute("INSERT INTO Materials_SearchTags(SupplierId,SearchTagId) VALUES (@SupplierId ,@SearchTagId)", searchTags);
        }
    }
}
