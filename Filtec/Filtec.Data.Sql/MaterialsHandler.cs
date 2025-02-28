using Dapper;
using Dapper.Transaction;
using Filtec.Data.Interface;
using Filtec.Data.Sql.Dependency;
using Filtec.Data.Sql.Handlers;
using Filtec.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;

namespace Filtec.Data.Sql;

internal class MaterialsHandler(IApplicationDbContext applicationDbContext, ILogger<MaterialsHandler> logger)
    : HandlerWithTags<Material>(applicationDbContext, logger), IMaterialsHandler
{
    #region Queries
    internal override string SqlSelectAll => @"SELECT * FROM Materials ORDER BY LogicalIdNumber;";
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
    internal override string SqlDelete => $"{SqlDeleteDiscountsAndSearchTags}\r\nDELETE FROM Materials WHERE Id=@Id;";
    internal override string SqlDeleteDiscountsAndSearchTags => @"
DELETE FROM Materials_SearchTags WHERE MaterialId = @Id;
DELETE FROM Materials_Suppliers WHERE MaterialId = @Id;";
    internal string CanDelete => "SELECT COUNT(*) FROM Formula_Materials WHERE MaterialId = @Id";
    internal override string SqlGetAllTags => "SELECT st.Id FROM SearchTags AS st INNER JOIN Materials_SearchTags AS mst  ON st.Id = mst.SearchTagId";
    internal override string SqlGetAllFilterByTags => @"SELECT m.* FROM Materials AS m INNER JOIN Materials_SearchTags AS mst ON m.Id = mst.MaterialId WHERE mst.MaterialId in @ids ORDER BY m.Name";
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
                product.SearchTagsIds = multi.Read<Guid>().ToList();
                product.Suppliers = multi.Read<Guid>().ToList();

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
            item.LogicalIdNumber = Execute(connection => connection.QuerySingle<int>("SELECT LogicalIdNumber FROM Materials WHERE Id = @Id;", new { Id = item.Id }));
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
        var suppliers = item.Suppliers.Select(id => new { MaterialId = item.Id, SupplierId = id});
        transaction.Execute("INSERT INTO Materials_Suppliers(MaterialId,SupplierId) VALUES (@MaterialId, @SupplierId)", suppliers);

        var searchTags = item.SearchTagsIds.Select(searchTagsId => new { MaterialId = item.Id, SearchTagId = searchTagsId });
        transaction.Execute("INSERT INTO Materials_SearchTags(MaterialId,SearchTagId) VALUES (@MaterialId, @SearchTagId)", searchTags);
    }

    public bool CanByDeleted(Guid materialId)
    {
        var result = Execute(connection => connection.ExecuteScalar<int>(CanDelete, new { Id = materialId }));
        return result == 0;
    }

    private const string SqlGetMaterialsSuppliers = @"SELECT m.LogicalIdNumber, s.Name FROM Materials AS m 
INNER JOIN Materials_Suppliers AS ms ON m.Id = ms.MaterialId 
INNER JOIN Suppliers AS s ON ms.SupplierId = s.Id
Order BY m.LogicalIdNumber, s.Name";

    public List<MaterialSupplier> GetSuppliers()
    {
        var results = Execute(connection => connection.Query<MaterialSupplier>(SqlGetMaterialsSuppliers).ToList());
        return results;
    }
}