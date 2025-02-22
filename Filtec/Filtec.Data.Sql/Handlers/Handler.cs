using Dapper;
using Data.Interface.Handlers;
using Filtec.Data.Sql.Dependency;
using Library;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;
using Prices.Calculation.Models.BaseItems;

namespace Filtec.Data.Sql.Handlers
{
    public abstract class Handler<T>(IApplicationDbContext applicationDbContext, ILogger<Handler<T>> logger) : IHandler<T>
        where T : BaseItem, new()
    {
        public ILogger<Handler<T>> Logger { get; } = logger;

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
            item.CreateDateTime = item.UpdateDateTime = DateTime.UtcNow;
            var result = Execute(connection => connection.Execute(SqlAdd, item)) == 1;
            return result;
        }

        public virtual bool Update(T item)
        {
            item.UpdateDateTime = DateTime.UtcNow;
            var result = Execute(connection => connection.Execute(SqlUpdate, item)) == 1;
            return result;
        }

        public virtual bool Remove(Guid id)
        {
            var result = Execute(connection => connection.Execute(SqlDelete, new { Id = id })) > 0;
            return result;
        }

        internal TResult Execute<TResult>(Func<SqlConnection, TResult> func) where TResult: new()
        {
            try
            {
                using var connection = GetConnection();
                return func(connection);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Database error occurred");
            }

            return new TResult();
        }

        internal bool ExecuteTransaction(Action<SqlTransaction> func)
        {
            using var connection = GetConnection();
            connection.Open();
            using var transaction = connection.BeginTransaction();
            try
            {
              

                func(transaction);
                transaction.Commit();

                return true;
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                Logger.LogError(ex, "Database error occurred");
            }

            return false;
        }

        internal SqlConnection GetConnection()
        {
            return applicationDbContext.GetConnection();
        }

        #region Async
        public virtual async Task<List<T>> GetListAsync()
        {
            var results = await ExecuteAsync(connection => connection.QueryAsync<T>(SqlSelectAll).ToListAsync()).ConfigureAwait(false);
            return results;
        }

        public virtual async Task<T> GetAsync(Guid id)
        {
            var result = await ExecuteAsync(connection => connection.QuerySingleAsync(SqlSelectSingle, new { Id = id })).ConfigureAwait(false);
            return result;
        }

        public virtual async Task<bool> AddAsync(T item)
        {
            item.Id = Guid.NewGuid();
            item.CreateDateTime = item.UpdateDateTime = DateTime.Now;
            var result = await ExecuteAsync(connection => connection.ExecuteAsync(SqlAdd, item)).ConfigureAwait(false);
            return result == 1;
        }

        public virtual async Task<bool> UpdateAsync(T item)
        {
            item.UpdateDateTime = DateTime.Now;
            var result = await ExecuteAsync(connection => connection.ExecuteAsync(SqlUpdate, item)).ConfigureAwait(false);
            return result == 1;
        }

        public virtual async Task<bool> RemoveAsync(Guid id)
        {
            var result = await ExecuteAsync(connection => connection.ExecuteAsync(SqlDelete, new { Id = id })).ConfigureAwait(false);
            return result > 0;
        }

        internal async Task<TResult> ExecuteAsync<TResult>(Func<SqlConnection, Task<TResult>> func) where TResult : new()
        {
            try
            {
                await using var connection = applicationDbContext.GetConnection();
                return await func(connection).ConfigureAwait(false);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Database error occurred in the Async");
            }

            return new TResult();

          
        }
        #endregion
    }
}


