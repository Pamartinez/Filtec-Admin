using Dapper;
using Dapper.Transaction;
using Filtec.Data.Interface.Handlers;
using Filtec.Data.Sql.Dependency;
using Filtec.Models.BaseItems;
using Library;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Logging;

namespace Filtec.Data.Sql.Handlers;

public abstract class Handler<T>(IApplicationDbContext applicationDbContext, ILogger<Handler<T>> logger) : IHandler<T>
    where T : BaseItem, new()
{
    public ILogger<Handler<T>> Logger { get; } = logger;

    internal abstract string SqlSelectAll { get; }
    internal abstract string SqlSelectSingle{ get; }
    internal abstract string SqlAdd { get; }
    internal abstract string SqlUpdate{ get; }
    internal abstract string SqlDelete { get; }
    internal abstract string SqlDeleteSubQueries { get; }

    public virtual List<T> GetList()
    {
        if (SqlSelectAll.IsNullOrWhiteSpaceOrEmpty())
            return null;

        var results= Execute(connection => connection.Query<T>(SqlSelectAll).ToList());
        return results;
    }

    public virtual T Get(Guid id)
    {
        if (SqlSelectSingle.IsNullOrWhiteSpaceOrEmpty())
            return null;

        var result = Execute(connection => connection.QuerySingle<T>(SqlSelectSingle, new { Id = id }));
        return result;
    }

    public virtual bool Add(T item)
    {
        if (SqlAdd.IsNullOrWhiteSpaceOrEmpty())
            return false;

        var result = ExecuteTransaction(transaction =>
        {
            item.Id = Guid.NewGuid();
            item.CreateDateTime = item.UpdateDateTime = DateTime.UtcNow;
            var affectedRows = transaction.Execute(SqlAdd, item);

            if (affectedRows == 1)
            {
                AddRows(item, transaction);
            }
            else
            {
                transaction.Rollback();
                Logger.LogError(new Exception($"Add fail: {item.Id}"), "Database error occurred");
            }
        });

        return result;
    }

    public virtual bool Update(T item)
    {
        if (SqlUpdate.IsNullOrWhiteSpaceOrEmpty())
            return false;

        var result = ExecuteTransaction(transaction =>
        {
            item.UpdateDateTime = DateTime.UtcNow;
            var affectedRows = transaction.Execute(SqlUpdate, item);

            if (affectedRows == 1)
            {
                if (SqlDeleteSubQueries.IsNotNullOrWhiteSpaceOrEmpty())
                {
                    transaction.Execute(SqlDeleteSubQueries, new { Id = item.Id });
                    AddRows(item, transaction);
                }
            }
            else
            {
                transaction.Rollback();
                Logger.LogError(new Exception($"Update fail: {item.Id}"), "Database error occurred");
            }
        });

        return result;
    }

    public virtual bool Remove(Guid id)
    {
        if (SqlDelete.IsNullOrWhiteSpaceOrEmpty())
            return false;

        var result = ExecuteTransaction(transaction =>
        {
            transaction.Execute(SqlDelete, new { Id = id });
        });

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

    internal void ParallelRequest(List<T> items, Action<SqlConnection, T> func)
    {
        var options = new ParallelOptions { MaxDegreeOfParallelism =1 };
        Parallel.ForEach(items, options, (item, cancellationToken) =>
        {
            try
            {
                var connection = GetConnection();
                func(connection, item);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Database error occurred");
            }
        });
    }

    public virtual void AddRows(T item, SqlTransaction transaction)
    {
          
    }

    internal SqlConnection GetConnection()
    {
        return applicationDbContext.GetConnection();
    }
  
}