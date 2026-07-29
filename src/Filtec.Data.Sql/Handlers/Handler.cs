using System.Data.Common;
using Dapper;
using Dapper.Transaction;
using Filtec.Data.Interface.Handlers;
using Filtec.Data.Sql.Database;
using Filtec.Models.BaseItems;
using Filtec.Library;
using Microsoft.Extensions.Logging;

namespace Filtec.Data.Sql.Handlers;

public abstract class Handler<T>(IDbContext applicationDbContext, ILogger<Handler<T>> logger) : IHandler<T>
    where T : BaseItem, new()
{
    public ILogger<Handler<T>> Logger { get; } = logger;

    internal abstract string SqlSelectAll { get; }
    internal abstract string SqlSelectSingle{ get; }
    internal abstract string SqlAdd { get; }
    internal abstract string SqlUpdate{ get; }
    internal abstract string SqlDelete { get; }
    internal abstract string SqlDeleteSubQueries { get; }

    internal async Task<TResult?> ExecuteAsync<TResult>(Func<DbConnection, Task<TResult>> func)
    {
        try
        {
            await using var connection = GetConnection();
            return await func(connection);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Database error occurred");
            return default;
        }
    }

    internal async Task<bool> ExecuteTransactionAsync(Func<DbTransaction, Task> func)
    {
        await using var connection = GetConnection();
        await connection.OpenAsync();
        await using var transaction = await connection.BeginTransactionAsync();
        try
        {
            await func(transaction);
            await transaction.CommitAsync();
            return true;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            Logger.LogError(ex, "Database error occurred");
            return false;
        }
    }

    internal async Task ParallelRequestAsync(List<T> items, Func<DbConnection, T, Task> func)
    {
        var tasks = items.Select(async item =>
        {
            try
            {
                await using var connection = GetConnection();
                await func(connection, item);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Database error occurred");
            }
        });
        await Task.WhenAll(tasks);
    }

    public virtual async Task<List<T>> GetListAsync()
    {
        if (SqlSelectAll.IsNullOrWhiteSpaceOrEmpty()) return [];
        return await ExecuteAsync(async connection =>
            (await connection.QueryAsync<T>(SqlSelectAll)).ToList()) ?? [];
    }

    public virtual async Task<T?> GetAsync(Guid id)
    {
        if (SqlSelectSingle.IsNullOrWhiteSpaceOrEmpty()) return default;
        return await ExecuteAsync(async connection =>
            await connection.QuerySingleAsync<T>(SqlSelectSingle, new { Id = id }));
    }

    public virtual async Task<bool> AddAsync(T item)
    {
        if (SqlAdd.IsNullOrWhiteSpaceOrEmpty()) return false;
        return await ExecuteTransactionAsync(async transaction =>
        {
            item.Id = Guid.NewGuid();
            item.CreateDateTime = item.UpdateDateTime = DateTime.UtcNow;
            var affectedRows = await transaction.ExecuteAsync(SqlAdd, item);
            if (affectedRows == 1)
                await AddRowsAsync(item, transaction);
            else
                throw new Exception($"Add failed for item {item.Id}");
        });
    }

    public virtual async Task<bool> UpdateAsync(T item)
    {
        if (SqlUpdate.IsNullOrWhiteSpaceOrEmpty()) return false;
        return await ExecuteTransactionAsync(async transaction =>
        {
            item.UpdateDateTime = DateTime.UtcNow;
            var affectedRows = await transaction.ExecuteAsync(SqlUpdate, item);
            if (affectedRows == 1)
            {
                if (SqlDeleteSubQueries.IsNotNullOrWhiteSpaceOrEmpty())
                {
                    await transaction.ExecuteAsync(SqlDeleteSubQueries, new { item.Id });
                    await AddRowsAsync(item, transaction);
                }
            }
            else
            {
                throw new Exception($"Update failed for item {item.Id}");
            }
        });
    }

    public virtual async Task<bool> RemoveAsync(Guid id)
    {
        if (SqlDelete.IsNullOrWhiteSpaceOrEmpty()) return false;
        return await ExecuteTransactionAsync(async transaction =>
            await transaction.ExecuteAsync(SqlDelete, new { Id = id }));
    }

    public virtual Task AddRowsAsync(T item, DbTransaction transaction) => Task.CompletedTask;

    internal DbConnection GetConnection()
    {
        return applicationDbContext.GetConnection();
    }

}