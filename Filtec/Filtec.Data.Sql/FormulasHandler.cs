using Dapper.Transaction;
using Dapper;
using Data.Interface;
using Filtec.Data.Sql.Dependency;
using Filtec.Data.Sql.Handlers;
using Filtec.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using Models;

namespace Filtec.Data.Sql;

internal class FormulasHandler(IApplicationDbContext applicationDbContex, ILogger<FormulasHandler> logger)
    : BaseHandlerWithTags<Formula>(applicationDbContex, logger), IFormulasHandler
{
    #region Queries

    internal override string SqlSelectAll => "SELECT * FROM Formulas";
    internal override string SqlSelectSingle => @"SELECT * FROM Formulas WHERE Id = @Id;
SELECT * FROM Formula_Materials where FormulaId = @Id;
SELECT * FROM Formula_Discounts where FormulaId = @Id;
SELECT * FROM Formula_SearchTags where FormulaId = @Id";
    internal override string SqlAdd => @"INSERT INTO Formulas 
	(Id, 
	Name, 
	UpdateDateTime,
	Round, 
	Revenue,
	IsProfitPercentage, 
	Amount, 
	UnitSymbol, 
	UnitOf,
    CreateDateTime,
    UpdateDateTime) 
VALUES 
	(@Id, 
	@Name, 
	@UpdateDateTime,
	@Round, 
	@Revenue, 
	@IsProfitPercentage, 
	@Amount,
	@UnitSymbol, 
	@UnitOf,
    @CreateDateTime,
    @UpdateDateTime);
";
    internal override string SqlUpdate => @"UPDATE Formulas
SET 
    Name = @Name,
    UpdateDateTime = @UpdateDateTime,
    Round = @Round,
    Revenue = @Revenue,
    IsProfitPercentage = @IsProfitPercentage,
    Amount = @Amount,
    UnitSymbol = @UnitSymbol,
    UnitOf = @UnitOf
    UpdateDateTime=@UpdateDateTime
WHERE Id = @Id;";
    internal override string SqlDelete => $"{SqlDeleteDiscountsAndSearchTags}\r\nDELETE FROM Formulas WHERE Id=@Id;";
    internal string SqlDeleteDiscountsAndSearchTags => @"
DELETE FROM Formula_Materials WHERE ProductId = @Id;
DELETE FROM Formula_Discounts WHERE ProductId = @Id;
DELETE FROM Formula_SearchTags WHERE ProductId = @Id;";
    internal override string SqlGetAllTags => "SELECT st.Id FROM SearchTags AS st INNER JOIN Products_SearchTags AS pst ON st.Id = pst.SearchTagId";
    internal override string SqlGetAllFilterByTags => "SELECT p.* FROM  Products_SearchTags AS pst INNER JOIN Products AS p ON pst.ProductId = p.Id WHERE pst.SearchTagId in @ids";

    public override List<Formula> GetList()
    {
        return Execute(connection =>
        {
            var products = base.GetList();
            var options = new ParallelOptions { MaxDegreeOfParallelism = 10 };
            Parallel.ForEach(products, options, (product, cancellationToken) =>
            {
                string sql = @"
SELECT * FROM Formula_Materials where FormulaId = @Id;
SELECT * FROM Formula_Discounts where FormulaId = @Id;
SELECT * FROM Formula_SearchTags where FormulaId = @Id;
";

                try
                {
                    using (var multi = connection.QueryMultiple(sql, new { Id = product.Id }))
                    {
                        product.Materials = multi.Read<MaterialItem>().ToList();
                        product.Discounts = multi.Read<DiscountItem>().ToList();
                        product.SearchTagsIds = multi.Read<Guid>().ToList();
                    }
                }
                catch (Exception ex)
                {
                    Logger.LogError(ex, "Database error occurred");
                }
            });

            return products;
        });
    }

    public override Formula Get(Guid id)
    {
        var result = Execute(connection =>
        {
            using (var multi = connection.QueryMultiple(SqlSelectSingle, new { Id = id }))
            {
                var product = multi.ReadFirst<Formula>();
                product.Materials = multi.Read<MaterialItem>().ToList();
                product.Discounts = multi.Read<DiscountItem>().ToList();
                product.SearchTagsIds = multi.Read<Guid>().ToList();
                return product;
            }
        });
        return result;
    }

    public override bool Add(Formula item)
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
                throw new Exception($"Add fail for Formula: {item.Id}");
            }
        });

        return result;
    }

    public override bool Update(Formula item)
    {
        var result = ExecuteTransaction(transaction =>
        {
            item.UpdateDateTime = DateTime.Now;
            var affectedRows = transaction.Execute(SqlUpdate, item);

            if (affectedRows == 2)
            {
                transaction.Execute(SqlDeleteDiscountsAndSearchTags, new { Id = item.Id });
                AddRows(item, transaction);
            }
            else
            {
                transaction.Rollback();
                throw new Exception($"Update fail for Formula: {item.Id}");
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


    public List<Formula> GetByMaterialId(Guid materialId)
    {
        var sql = "SELECT f.* FROM Formula_Materials AS fm INNER JOIN  Formulas AS f ON fm.FormulaId = f.Id WHERE fm.MaterialId = @Id;";
        var results = Execute(connection => connection.Query<Formula>(sql).ToList());
        return results;
    }

    private static void AddRows(Formula item, SqlTransaction transaction)
    {

        var materials = item.Materials.Select(m => new { FormulaId = item.Id, m.MaterialId, m.UnitOf, m.UnitSymbol, m.Amount, m.Round });
        transaction.Execute("INSERT INTO Formula_Materials (MaterialId,FormulaId,UnitSymbol,Amount,Round) VALUES (@MaterialId, @FormulaId, @UnitSymbol, @Amount, @Round)", materials);

        var discounts = item.Discounts.Select(discount => new { ProductId = item.Id, discount.From, discount.To, discount.Discount });
        transaction.Execute("INSERT INTO Products_Discounts(MaterialId,From,To,Discount) VALUES (@ProductId ,@From  ,@To, @Discount)", discounts);

        var searchTags = item.SearchTagsIds.Select(searchTagsId => new { ProductId = item.Id, SearchTagId = searchTagsId });
        transaction.Execute("INSERT INTO Products_SearchTags(MaterialId,SearchTagId) VALUES (@ProductId ,@SearchTagId)", searchTags);
    }


    #endregion
}