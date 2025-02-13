using Dapper;
using Data.Interface.Handlers;
using Filtec.Data.Sql.Dependency;
using Microsoft.Data.SqlClient;
using Models.BaseItems;

namespace Filtec.Data.Sql.Handlers
{
    public abstract class BaseHandler<T> : IHandler<T> where T : BaseItem
    {
        private readonly IApplicationDbContext _applicationDbContext;

        protected BaseHandler(IApplicationDbContext applicationDbContext)
        {
            _applicationDbContext = applicationDbContext;
        }

        internal abstract string SqlSelectAll { get; }
        internal abstract string SqlSelectSingle{ get; }
        internal abstract string SqlAdd { get; }
        internal abstract string SqlUpdate{ get; }
        internal abstract string SqlDelete { get; }

        public virtual List<T> GetList()
        {
            var results= Execute(connection => connection.Query<T>(SqlSelectAll).ToList());
            return results;
        }

        public virtual T Get(Guid id)
        {
            var result = Execute(connection => connection.QuerySingle<T>(SqlSelectSingle, new { Id = id }));
            return result;
        }

        public virtual bool Add(T item)
        {
            item.Id = Guid.NewGuid();
            item.CreateDateTime = item.UpdateDateTime = DateTime.Now;
            var result = Execute(connection => connection.Execute(SqlAdd, item)) == 1;
            return result;
        }

        public virtual bool Update(T item)
        {
            item.UpdateDateTime = DateTime.Now;
            var result = Execute(connection => connection.Execute(SqlUpdate, item)) == 1;
            return result;
        }

        public virtual bool Remove(Guid id)
        {
            var result = Execute(connection => connection.Execute(SqlDelete, new { Id = id })) > 0;
            return result;
        }

        internal TResult Execute<TResult>(Func<SqlConnection, TResult> func)
        {
            using var connection = _applicationDbContext.GetConnection();
            return func(connection);
        }

        internal async Task<TResult> ExecuteAsync<TResult>(Func<SqlConnection, Task<TResult>> func)
        {
            await using var connection = _applicationDbContext.GetConnection();
            return await func(connection);
        }
    }
}
