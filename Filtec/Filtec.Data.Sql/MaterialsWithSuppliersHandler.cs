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
    internal override string SqlSelectAll => @"SELECT * FROM Materials ORDER BY LogicalIdNumber;";
    internal override string SqlSelectSingle => $"SELECT * FROM Materials WHERE Id = @Id;\r\n{SelectSubTables}";
    private string SelectSubTables= @"SELECT SearchTagId FROM Materials_SearchTags where MaterialId = @Id;
SELECT SuppliersId FROM Materials_Suppliers where MaterialId = @Id;";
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
    internal override string SqlDelete => $"{SqlDeleteDiscountsAndSearchTags}\r\nDELETE FROM Materials WHERE Id=@Id;";
    internal override string SqlDeleteDiscountsAndSearchTags => @"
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
        var items = base.GetList();
        ParallelRequest(items, (connection, item) =>
        {
            using (var multi = connection.QueryMultiple(SelectSubTables, new { Id = item.Id }))
            {
                item.SearchTagsIds = multi.Read<Guid>().ToList();
                item.Suppliers = multi.Read<Guid>().ToList();
            }
        });

        return items;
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
        var result = base.Add(item);
        if (result)
        {
            item = Execute(connection => connection.QuerySingle<Material>("SELECT * FROM Materials WHERE Id = @Id;", new { Id = item.Id }));
        }
        return result;
    }

    public override List<Material> GetList(List<Guid> tags)
    {
        if (!tags.Any()) return GetList();

        var items = Execute(connection => connection.Query<Material>(SqlGetAllFilterByTags, new { ids = tags }).ToList());
        ParallelRequest(items, (connection, item) =>
        {
            using (var multi = connection.QueryMultiple(SelectSubTables, new { Id = item.Id }))
            {
                item.Suppliers = multi.Read<Guid>().ToList();
                item.SearchTagsIds = multi.Read<Guid>().ToList();
            }
        });
        return items;
    }

    public override void AddRows(Material item, SqlTransaction transaction)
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

    public List<MaterialSupplier> GetMaterialsSuppliers()
    {
        var results = Execute(connection => connection.Query<MaterialSupplier>(@"SELECT m.LogicalIdNumber, s.Name FROM dbo.Materials AS m INNER JOIN dbo.Materials_Suppliers AS ms ON m.Id = ms.MaterialId INNER JOIN dbo.Suppliers AS s ON ms.SuppliersId = s.Id Order BY m.LogicalIdNumber, s.Name").ToList());
        return results;
    }
}