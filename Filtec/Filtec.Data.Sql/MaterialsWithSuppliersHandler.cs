using Dapper;
using Dapper.Transaction;
using Data.Interface;
using Filtec.Data.Sql.Dependency;
using Filtec.Data.Sql.Handlers;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using Prices.Calculation.Models;

namespace Filtec.Data.Sql;

internal class MaterialsWithSuppliersHandler(IApplicationDbContext applicationDbContext, ILogger<MaterialsWithSuppliersHandler> logger)
    : HandlerWithTags<Material>(applicationDbContext, logger), IMaterialsHandler
{
    #region Queries
    internal override string SqlSelectAll => @"SELECT m.*, ISNULL(s.SupplierCount, 0) AS SupplierCount
FROM Materials m
LEFT JOIN (
    SELECT Id, COUNT(1) AS SupplierCount
    FROM Suppliers
    GROUP BY Id
) s ON m.Id = s.Id
ORDER BY m.LogicalIdNumber;";

    internal override string SqlSelectSingle => $"SELECT * FROM Materials WHERE Id = @Id;{SelectSubTables}";
    private string SelectSubTables= @"
SELECT * FROM Materials_SearchTags where MaterialId = @Id;
SELECT * FROM Materials_Suppliers where MaterialId = @Id;";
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
    internal override string SqlDelete => $"{SqlDeleteDiscountsAndSearchTags}\r\nDELETE FROM MaterialId WHERE Id=@Id;";
    internal string SqlDeleteDiscountsAndSearchTags => @"
DELETE FROM Materials_SearchTags WHERE MaterialId = @Id;
DELETE FROM Materials_Suppliers WHERE MaterialId = @Id;";
    internal string CanDelete => "SELECT COUNT(*) FROM Formula_Materials WHERE MaterialId = @Id";
    internal override string SqlGetAllTags => "SELECT st.Id FROM SearchTags AS st INNER JOIN Materials_SearchTags AS mst  ON st.Id = mst.SearchTagId";
    internal override string SqlGetAllFilterByTags => @"SELECT m.* 
FROM Materials AS m 
INNER JOIN Materials_SearchTags AS mst ON m.Id = mst.MaterialId 
LEFT JOIN (
    SELECT Id, COUNT(1) AS SupplierCount
    FROM Suppliers
    GROUP BY Id
) s ON m.Id = s.Id
WHERE mst.MaterialId in @ids ORDER BY m.Name";
    #endregion

    public override List<Material> GetList()
    {
        var products = base.GetList();
        var options = new ParallelOptions { MaxDegreeOfParallelism = 1 };
        Parallel.ForEach(products, options, (product, cancellationToken) =>
        {
            try
            {
                var connection = GetConnection();
                using (var multi = connection.QueryMultiple(SelectSubTables, new { Id = product.Id }))
                {
                    product.Suppliers = multi.Read<Guid>().ToList();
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

    public override Material Get(Guid id)
    {
        var result = Execute(connection =>
        {
            using (var multi = connection.QueryMultiple(SqlSelectSingle, new { Id = id }))
            {
                var product = multi.ReadFirst<Material>();
                product.Suppliers = multi.Read<Guid>().ToList();
                product.SearchTagsIds = multi.Read<Guid>().ToList();

                return product;
            }
        });
        return result;
    }

    public override bool Add(Material item)
    {
        var result = ExecuteTransaction(transaction =>
        {
            item.Id = Guid.NewGuid();
            item.CreateDateTime = item.UpdateDateTime = DateTime.UtcNow;
            item.Name = item.CreateDateTime.ToString();
            var affectedRows = transaction.Execute(SqlAdd, item);

            if (affectedRows == 1)
            {
                item.LogicalId = transaction.QuerySingle<string>("SELECT LogicalId FROM Materials WHERE Id = @Id;", new { Id = item.Id });
                //AddRows(item, transaction);
            }
            else
            {
                transaction.Rollback();
                throw new Exception($"Add fail for Material with Suppliers: {item.Id}");
            }
        });

        return result;
    }

    public override bool Update(Material item)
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
                throw new Exception($"Update fail for Material with Suppliers: {item.Id}");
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

    private static void AddRows(Material item, SqlTransaction transaction)
    {
        var discounts = item.Suppliers.Select(id => new { MaterialId = item.Id, SuppliersId  = id});
        transaction.Execute("INSERT INTO Materials_Suppliers(MaterialId,SuppliersId) VALUES (@MaterialId ,@SuppliersId)", discounts);

        var searchTags = item.SearchTagsIds.Select(searchTagsId => new { MaterialId = item.Id, SearchTagId = searchTagsId });
        transaction.Execute("INSERT INTO Materials_SearchTags(MaterialId,SearchTagId) VALUES (@MaterialId ,@SearchTagId)", searchTags);
    }

    public bool CanByDeleted(Guid materialId)
    {
        var result = Execute(connection => connection.ExecuteScalar<int>(CanDelete, new { Id = materialId }));
        return result == 0;
    }
}