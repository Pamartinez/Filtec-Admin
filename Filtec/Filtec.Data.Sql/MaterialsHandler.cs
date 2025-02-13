using Dapper;
using Data.Interface;
using Filtec.Data.Sql.Dependency;
using Filtec.Data.Sql.Handlers;
using Models;

namespace Filtec.Data.Sql
{
    internal class MaterialsHandler(IApplicationDbContext applicationDbContext)
        : BaseHandlerWithTags<Material>(applicationDbContext), IMaterials
    {

        internal override string SqlSelectAll => "select * from Materials;";
        internal override string SqlSelectSingle => "select * from Materials where Id = @Id;";
        internal override string SqlAdd => "insert into Materials (Id, Name, UnitSymbol, UnitOf, Amount, Price, CreateDateTime, UpdateDateTime) values (@Id, @Name, @UnitSymbol, @UnitOf, @Amount, @Price, @CreateDateTime, @UpdateDateTime);";
        internal override string SqlUpdate => @"update Materials
set 
    Name = @Name,
    UnitSymbol = @UnitSymbol,
    UnitOf = @UnitOf,
    Amount = @Amount,
    Price = @Price,
    CreateDateTime = @CreateDateTime,
    UpdateDateTime = @UpdateDateTime
where Id = @Id;";

        internal override string SqlDelete => "delete from Materials where Id = @Id;";

        internal string CanDelete => "select count(*) from Formula_Materials where MaterialId = @Id";

        public bool CanByDeleted(Guid materialId)
        {
            var result = Execute(connection => connection.ExecuteScalar<int>(CanDelete, new { Id = materialId }));
            return result == 0;
        }
    }
}