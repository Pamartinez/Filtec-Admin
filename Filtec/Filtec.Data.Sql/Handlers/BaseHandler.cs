using System.Data;
using Dapper;
using Data.Interface.Handlers;
using Filtec.Data.Sql.Dependency;
using Library;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using Models.BaseItems;

namespace Filtec.Data.Sql.Handlers
{
    public abstract class BaseHandler<T>(IApplicationDbContext applicationDbContext, ILogger logger) : IHandler<T>
        where T : BaseItem
    {
        internal abstract string SqlSelectAll { get; }
        internal abstract string SqlSelectSingle{ get; }
        internal abstract string SqlAdd { get; }
        internal abstract string SqlUpdate{ get; }
        internal abstract string SqlDelete { get; }

        internal virtual CommandType SqlSelectAllCommandType => CommandType.Text;
        internal virtual CommandType SqlSelectSingleCommandType => CommandType.Text;
        internal virtual CommandType SqlAddCommandType => CommandType.Text;
        internal virtual CommandType SqlUpdateCommandType => CommandType.Text;
        internal virtual CommandType SqlDeleteCommandType => CommandType.Text;

        public virtual List<T> GetList()
        {
            var results= Execute(connection => connection.Query<T>(SqlSelectAll, commandType:SqlSelectAllCommandType).ToList());
            return results;
        }

        public virtual T Get(Guid id)
        {
            var result = Execute(connection => connection.QuerySingle<T>(SqlSelectSingle, new { Id = id }, commandType: SqlSelectSingleCommandType));
            return result;
        }

        public virtual bool Add(T item)
        {
            item.Id = Guid.NewGuid();
            item.CreateDateTime = item.UpdateDateTime = DateTime.Now;
            var result = Execute(connection => connection.Execute(SqlAdd, item, commandType: SqlAddCommandType)) == 1;
            return result;
        }

        public virtual bool Update(T item)
        {
            item.UpdateDateTime = DateTime.Now;
            var result = Execute(connection => connection.Execute(SqlUpdate, item, commandType: SqlUpdateCommandType)) == 1;
            return result;
        }

        public virtual bool Remove(Guid id)
        {
            var result = Execute(connection => connection.Execute(SqlDelete, new { Id = id }, commandType: SqlDeleteCommandType)) > 0;
            return result;
        }

        internal TResult Execute<TResult>(Func<SqlConnection, TResult> func) where TResult: new()
        {
            try
            {
                using var connection = applicationDbContext.GetConnection();
                return func(connection);
            }
            catch (Exception e)
            {
                logger.LogError(e, "DataBase Error");
            }

            return new TResult();
        }

        #region Async
        public virtual async Task<List<T>> GetListAsync()
        {
            var results = await ExecuteAsync(connection => connection.QueryAsync<T>(SqlSelectAll, commandType: SqlSelectAllCommandType).ToListAsync()).ConfigureAwait(false);
            return results;
        }

        public virtual async Task<T> GetAsync(Guid id)
        {
            var result = await ExecuteAsync(connection => connection.QuerySingleAsync(SqlSelectSingle, new { Id = id }, commandType: SqlSelectSingleCommandType)).ConfigureAwait(false);
            return result;
        }

        public virtual async Task<bool> AddAsync(T item)
        {
            item.Id = Guid.NewGuid();
            item.CreateDateTime = item.UpdateDateTime = DateTime.Now;
            var result = await ExecuteAsync(connection => connection.ExecuteAsync(SqlAdd, item, commandType: SqlAddCommandType)).ConfigureAwait(false);
            return result == 1;
        }

        public virtual async Task<bool> UpdateAsync(T item)
        {
            item.UpdateDateTime = DateTime.Now;
            var result = await ExecuteAsync(connection => connection.ExecuteAsync(SqlUpdate, item, commandType: SqlUpdateCommandType)).ConfigureAwait(false);
            return result == 1;
        }

        public virtual async Task<bool> RemoveAsync(Guid id)
        {
            var result = await ExecuteAsync(connection => connection.ExecuteAsync(SqlDelete, new { Id = id }, commandType: SqlDeleteCommandType)).ConfigureAwait(false);
            return result > 0;
        }

        internal async Task<TResult> ExecuteAsync<TResult>(Func<SqlConnection, Task<TResult>> func)
        {
            await using var connection = applicationDbContext.GetConnection();
            return await func(connection).ConfigureAwait(false);
        }
        #endregion
    }
}
