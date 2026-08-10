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

    /// <summary>
    /// Uniqueness count over whatever key the entity actually has — <c>Name</c> for most,
    /// <c>(EmployeeId, Date)</c> for Ausencias, the cédula's digits for Empleados. Parameters bind by
    /// property name off the item, so the statement is free to name any column of the entity plus
    /// <c>@Id</c> to exclude the row being edited. <c>""</c> when the entity has no uniqueness rule.
    /// </summary>
    internal abstract string SqlCanAddUpdate { get; }

    /// <summary>
    /// Count of rows elsewhere that reference this id. <c>""</c> when nothing can reference the entity.
    /// Free to read tables another handler writes: that is exactly what keeps the guard from being
    /// composed out of injected handlers, which is what used to make the container circular.
    /// </summary>
    internal abstract string SqlCanBeDeleted { get; }

    internal abstract string SqlGetAllTags { get; }

    /// <summary>
    /// Must return each matching row ONCE. The tag join multiplies rows by the number of matching
    /// tags, so filtering by two tags that both apply to one item returned that item twice — and
    /// duplicate <c>RowKey</c>s in <c>BaseTable</c>. Every implementation therefore uses DISTINCT.
    /// </summary>
    internal abstract string SqlGetAllFilterByTags { get; }

    /// <summary>
    /// Runs a read against a fresh connection. Logs and RETHROWS on failure.
    /// <para>
    /// This used to swallow the exception and return <c>default</c>, which meant a failed query was
    /// indistinguishable from an empty table: a bad connection string produced empty lists, no error
    /// and no clue. Worse for the guards below, where a swallowed failure would have read as "nothing
    /// references this, go ahead and delete".
    /// </para>
    /// <para>
    /// Every list component already wraps its load in try/catch and shows "Error al cargar …", so
    /// throwing is what they were built to receive. Write paths are guarded separately —
    /// <c>BaseModal.HandleSave</c> and <c>BaseService.RemoveAsync</c> — so a failed save still shows a
    /// message rather than tearing down the circuit.
    /// </para>
    /// </summary>
    internal async Task<TResult?> ExecuteAsync<TResult>(Func<DbConnection, Task<TResult>> func)
    {
        try
        {
            await using var connection = GetConnection();
            return await func(connection);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Database read failed for {Entity}", typeof(T).Name);
            throw;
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
            // Writes keep returning false rather than throwing: the bool becomes a failed
            // ServiceResult, which the UI already surfaces as "No se pudo guardar." A silent write
            // failure was never possible, unlike the reads above.
            await transaction.RollbackAsync();
            Logger.LogError(ex, "Database write failed for {Entity}", typeof(T).Name);
            return false;
        }
    }

    /// <summary>
    /// Loads per-item child rows concurrently, one connection each. Logs and RETHROWS.
    /// <para>
    /// Swallowing here was the same trap as in <see cref="ExecuteAsync{TResult}"/> but sharper: this is
    /// what fills child collections, so a failure left them empty — and an empty child collection is
    /// destructive, because the delete-then-reinsert in <c>AddRowsAsync</c> then wipes the real rows on
    /// the next save. Failing the whole load is the honest outcome.
    /// </para>
    /// </summary>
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
                Logger.LogError(ex, "Loading child rows failed for {Entity} {Id}", typeof(T).Name, item.Id);
                throw;
            }
        });
        await Task.WhenAll(tasks);
    }

    public virtual async Task<List<T>> GetListAsync()
    {
        if (SqlSelectAll.IsNullOrWhiteSpaceOrEmpty()) return [];
        var items = await ExecuteAsync(async connection =>
            (await connection.QueryAsync<T>(SqlSelectAll)).ToList()) ?? [];
        await EnrichAsync(items);
        return items;
    }

    public virtual async Task<T?> GetAsync(Guid id)
    {
        if (SqlSelectSingle.IsNullOrWhiteSpaceOrEmpty()) return default;
        return await ExecuteAsync(async connection =>
            await connection.QuerySingleOrDefaultAsync<T>(SqlSelectSingle, new { Id = id }));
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

    /// <summary>
    /// True when the item's unique key is free — see <see cref="ISaveGuardHandler{T}"/>. The item IS
    /// the parameter object: Dapper binds by property name and only for the parameters the statement
    /// actually names, so each entity's <see cref="SqlCanAddUpdate"/> picks its own key columns without
    /// this method knowing what they are.
    /// </summary>
    public virtual Task<bool> CanAddUpdateAsync(T item)
        => NoRowsAsync(SqlCanAddUpdate, item);

    /// <summary>True when nothing references the row — see <see cref="ISaveGuardHandler{T}"/>.</summary>
    public virtual Task<bool> CanBeDeletedAsync(Guid id)
        => NoRowsAsync(SqlCanBeDeleted, new { Id = id });

    /// <summary>
    /// True = PERMITTED, in both guards, so no caller ever negates. An earlier revision had one guard
    /// mean "blocked" and the other "allowed" behind identical <c>Can…</c> names; the service negated
    /// both, and material deletion came out inverted — unused materials refused, used ones deleted.
    /// </summary>
    private async Task<bool> NoRowsAsync(string sql, object parameters)
    {
        if (sql.IsNullOrWhiteSpaceOrEmpty()) return true;

        // No try/catch: ExecuteAsync rethrows, so an unreadable guard cannot report "permitted".
        // BaseService.RemoveAsync turns the throw into DeleteErrorMessage.
        return await ExecuteAsync(async connection =>
            await connection.ExecuteScalarAsync<int>(sql, parameters) == 0);
    }

    public virtual async Task<List<Guid>> GetAllTagsAsync()
    {
        if (SqlGetAllTags.IsNullOrWhiteSpaceOrEmpty()) return [];
        return await ExecuteAsync(async connection =>
            (await connection.QueryAsync<Guid>(SqlGetAllTags)).ToList()) ?? [];
    }

    public virtual async Task<List<T>> GetListAsync(List<Guid> tags)
    {
        if (!tags.Any()) return await GetListAsync();
        if (SqlGetAllFilterByTags.IsNullOrWhiteSpaceOrEmpty()) return [];
        var items = await ExecuteAsync(async connection =>
            (await connection.QueryAsync<T>(SqlGetAllFilterByTags, new { ids = tags })).ToList()) ?? [];
        await EnrichAsync(items);
        return items;
    }

    /// <summary>
    /// Loads each item's child collections (discounts, contacts, ingredients, tag and supplier links).
    /// <para>
    /// Override this rather than <see cref="GetListAsync()"/>. Both the unfiltered and the
    /// tag-filtered list route through it, which is the point: handlers used to enrich only in their
    /// own <c>GetListAsync()</c> override, so a tag-filtered list returned items with empty child
    /// collections. Opening such an item in a modal and saving then destroyed its real children,
    /// because <c>AddRowsAsync</c> deletes every child row and re-inserts whatever the model carries —
    /// which was nothing. Silent data loss, and only on SQL, since the JSON handlers hold whole
    /// objects in memory.
    /// </para>
    /// </summary>
    protected virtual Task EnrichAsync(List<T> items) => Task.CompletedTask;

    public virtual Task AddRowsAsync(T item, DbTransaction transaction) => Task.CompletedTask;

    internal DbConnection GetConnection()
    {
        return applicationDbContext.GetConnection();
    }

}
