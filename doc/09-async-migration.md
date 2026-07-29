# Async Migration — Data & Service Layers

## Overview

> **This is a record of a completed migration**, kept because it documents *why* the layers look the
> way they do. `Filtec.Admin` components and `ExportController` `await` service calls directly — no
> `Task.Run` anywhere. Where this document and the code disagree, the code wins; see
> `doc/39-app-behavior-map.md`.

The data and service layers were originally fully synchronous. `Async` counterparts were added
throughout so `Filtec.Admin` could `await` service calls directly.

**Strategy at the time: additive — keep sync, add async.** The sync methods were kept alongside for a
caller that has since been removed, which made them dead API surface. The service and handler
*interfaces* are now async-only; the remaining sync methods live inside `Filtec.Data.Json`'s concrete
handlers, where the async members wrap them in `Task.FromResult` (`Handlers/Handler.cs:94-98`).
Finishing that cleanup is item 12 in `doc/30-code-improvements.md` — note `Filtec.Data.Json` is still
a **live** data source via `"DataSource": "Json"`.

---

## Scope

| Layer | Action |
|---|---|
| `Filtec.Data.Interface` | Add `Async` methods to interfaces |
| `Filtec.Data.Sql` | Implement async using Dapper async extensions |
| `Filtec.Data.Json` | **Not changed** — file I/O, not used by API |
| `Filtec.Services.Interface` | Add `Async` methods to interfaces |
| `Filtec.Services` | Implement async calling handler async methods |
| `Filtec.Admin` (Blazor + ExportController) | `await` service async methods directly — **no `Task.Run`** |

---

## Dapper Async Methods Used

| Sync | Async |
|---|---|
| `connection.Query<T>()` | `connection.QueryAsync<T>()` |
| `connection.QuerySingle<T>()` | `connection.QuerySingleAsync<T>()` |
| `connection.QueryFirst<T>()` | `connection.QueryFirstAsync<T>()` |
| `connection.QueryMultiple()` | `connection.QueryMultipleAsync()` |
| `multi.Read<T>()` | `multi.ReadAsync<T>()` |
| `connection.Execute()` | `connection.ExecuteAsync()` |
| `connection.ExecuteScalar<T>()` | `connection.ExecuteScalarAsync<T>()` |
| `transaction.Execute()` (Dapper.Transaction) | `transaction.ExecuteAsync()` |
| `connection.Open()` | `connection.OpenAsync()` |
| `connection.BeginTransaction()` | `connection.BeginTransactionAsync()` → returns `DbTransaction` (no cast needed) |
| `transaction.Commit()` | `transaction.CommitAsync()` |
| `transaction.Rollback()` | `transaction.RollbackAsync()` |

---

## 1. Filtec.Data.Interface

### `Handlers/IHandler.cs`

Add async counterparts. Sync methods unchanged.

```csharp
[EditorBrowsable(EditorBrowsableState.Never)]
public interface IHandler<T> where T : BaseItem
{
    // ── Sync (unchanged) ──────────────────────────────────────────────
    List<T> GetList();
    T? Get(Guid id);
    bool Add(T item);
    bool Update(T item);
    bool Remove(Guid id);

    // ── Async (new) ───────────────────────────────────────────────────
    Task<List<T>> GetListAsync();
    Task<T?> GetAsync(Guid id);
    Task<bool> AddAsync(T item);
    Task<bool> UpdateAsync(T item);
    Task<bool> RemoveAsync(Guid id);
}
```

---

### `Handlers/IHandlerWitTags.cs`

```csharp
public interface IHandlerWitTags<T> : IHandler<T> where T : BaseItemWithTags
{
    // ── Sync (unchanged) ──────────────────────────────────────────────
    List<Guid> GetAllTags();
    List<T> GetList(List<Guid> tags);

    // ── Async (new) ───────────────────────────────────────────────────
    Task<List<Guid>> GetAllTagsAsync();
    Task<List<T>> GetListAsync(List<Guid> tags);
}
```

---

### `IFormulasHandler.cs`

```csharp
public interface IFormulasHandler : IHandlerWitTags<Formula>
{
    List<Formula> GetByMaterialId(Guid materialId);
    Task<List<Formula>> GetByMaterialIdAsync(Guid materialId);  // new
}
```

---

### `IMaterialsHandler.cs`

```csharp
public interface IMaterialsHandler : IHandlerWitTags<Material>
{
    bool CanByDeleted(Guid materialId);
    List<MaterialSupplier> GetSuppliers();

    Task<bool> CanByDeletedAsync(Guid materialId);              // new
    Task<List<MaterialSupplier>> GetSuppliersAsync();           // new
}
```

---

### `IProductsHandler.cs`

```csharp
public interface IProductsHandler : IHandlerWitTags<Product>
{
    List<ProductSupplier> GetSuppliers();
    Task<List<ProductSupplier>> GetSuppliersAsync();            // new
}
```

---

### `ISuppliersHandler.cs`

```csharp
public interface ISuppliersHandler : IHandlerWitTags<Supplier>
{
    List<Supplier> GeList(List<Guid> ids);                      // sync — typo preserved at the time to avoid churning call sites
    Task<List<Supplier>> GetByIdsAsync(List<Guid> ids);         // new async — distinct name avoids collision
                                                                 // with inherited GetListAsync(List<Guid> tags)
}
```

The `GeList` typo was preserved only to avoid churning call sites that no longer exist. Fix the spelling when the sync overloads are removed (see the follow-up in `doc/30-code-improvements.md`).

---

### `ISearchTagsHandler.cs`

```csharp
public interface ISearchTagsHandler : IHandler<SearchTag>
{
    List<SearchTag> GetList(List<Guid> ids);
    Task<List<SearchTag>> GetListAsync(List<Guid> ids);         // new
}
```

---

## 2. Filtec.Data.Sql — Base Handlers

### `Handlers/Handler.cs`

Three new internal async helpers, plus virtual async CRUD methods and `AddRowsAsync`.

#### New internal helpers

```csharp
// Async version of Execute<TResult> — no new() constraint, returns default on error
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

// Async version of ExecuteTransaction — throws inside func to trigger rollback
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

// Async version of ParallelRequest — Task.WhenAll replaces Parallel.ForEach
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
```

#### New virtual async CRUD methods

```csharp
public virtual async Task<List<T>> GetListAsync()
{
    if (SqlSelectAll.IsNullOrWhiteSpaceOrEmpty()) return null;
    return await ExecuteAsync(async connection =>
        (await connection.QueryAsync<T>(SqlSelectAll)).ToList());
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
                await transaction.ExecuteAsync(SqlDeleteSubQueries, new { Id = item.Id });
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

// Virtual no-op — overridden by handlers that have sub-tables
public virtual Task AddRowsAsync(T item, DbTransaction transaction) => Task.CompletedTask;
```

> **Note — `ExecuteTransactionAsync` rollback trigger:** In the sync version, the inner action called `transaction.Rollback()` directly when `affectedRows != 1`. In the async version, `throw`-ing inside the func triggers the `catch` in `ExecuteTransactionAsync`, which calls `RollbackAsync()`. This is cleaner — the func never touches the transaction lifecycle directly.

---

### `Handlers/HandlerWithTags.cs`

```csharp
public virtual async Task<List<Guid>> GetAllTagsAsync()
{
    if (SqlGetAllTags.IsNullOrWhiteSpaceOrEmpty()) return null;
    return await ExecuteAsync(async connection =>
        (await connection.QueryAsync<Guid>(SqlGetAllTags)).ToList());
}

public virtual async Task<List<T>> GetListAsync(List<Guid> tags)
{
    if (!tags.Any()) return await GetListAsync();
    if (SqlGetAllFilterByTags.IsNullOrWhiteSpaceOrEmpty()) return null;
    return await ExecuteAsync(async connection =>
        (await connection.QueryAsync<T>(SqlGetAllFilterByTags, new { ids = tags })).ToList());
}
```

---

## 3. Filtec.Data.Sql — Concrete Handlers

Each handler overrides only the methods it currently overrides in the sync version, plus any entity-specific async methods.

### `FormulasHandler.cs`

```csharp
public override async Task<List<Formula>> GetListAsync()
{
    var items = await base.GetListAsync();
    await ParallelRequestAsync(items, async (connection, item) =>
    {
        await using var multi = await connection.QueryMultipleAsync(SelectSubTables, new { Id = item.Id });
        item.Materials      = (await multi.ReadAsync<MaterialItem>()).ToList();
        item.Discounts      = (await multi.ReadAsync<DiscountItem>()).ToList();
        item.SearchTagsIds  = (await multi.ReadAsync<Guid>()).ToList();
    });
    return items;
}

public override async Task<Formula?> GetAsync(Guid id)
{
    return await ExecuteAsync(async connection =>
    {
        await using var multi = await connection.QueryMultipleAsync(SqlSelectSingle, new { Id = id });
        var formula        = await multi.ReadFirstAsync<Formula>();
        formula.Materials     = (await multi.ReadAsync<MaterialItem>()).ToList();
        formula.Discounts     = (await multi.ReadAsync<DiscountItem>()).ToList();
        formula.SearchTagsIds = (await multi.ReadAsync<Guid>()).ToList();
        return formula;
    });
}

public async Task<List<Formula>> GetByMaterialIdAsync(Guid materialId)
{
    var sql = "SELECT f.* FROM Formulas_Materials AS fm INNER JOIN Formulas AS f ON fm.FormulaId = f.Id WHERE fm.MaterialId = @Id;";
    return await ExecuteAsync(async connection =>
        (await connection.QueryAsync<Formula>(sql, new { Id = materialId })).ToList());
}

public override async Task AddRowsAsync(Formula item, DbTransaction transaction)
{
    var materials  = item.Materials.Select(m => new { m.MaterialId, FormulaId = item.Id, m.UnitOf, m.UnitSymbol, m.Amount, m.Round });
    await transaction.ExecuteAsync("INSERT INTO Formulas_Materials (MaterialId,FormulaId,UnitSymbol,Amount,Round) VALUES (@MaterialId,@FormulaId,@UnitSymbol,@Amount,@Round)", materials);

    var discounts  = item.Discounts.Select(d => new { FormulaId = item.Id, d.FromQuantity, d.ToQuantity, d.Discount });
    await transaction.ExecuteAsync("INSERT INTO Formulas_Discounts(FormulaId,FromQuantity,ToQuantity,Discount) VALUES (@FormulaId,@FromQuantity,@ToQuantity,@Discount)", discounts);

    var searchTags = item.SearchTagsIds.Select(id => new { FormulaId = item.Id, SearchTagId = id });
    await transaction.ExecuteAsync("INSERT INTO Formulas_SearchTags(FormulaId,SearchTagId) VALUES (@FormulaId,@SearchTagId)", searchTags);
}
```

---

### `MaterialsHandler.cs`

```csharp
public override async Task<List<Material>> GetListAsync()
{
    var items = await base.GetListAsync();
    await ParallelRequestAsync(items, async (connection, item) =>
    {
        await using var multi = await connection.QueryMultipleAsync(SelectSubTables, new { Id = item.Id });
        item.SearchTagsIds = (await multi.ReadAsync<Guid>()).ToList();
        item.Suppliers     = (await multi.ReadAsync<Guid>()).ToList();
    });
    return items;
}

public override async Task<Material?> GetAsync(Guid id)
{
    return await ExecuteAsync(async connection =>
    {
        await using var multi = await connection.QueryMultipleAsync(SqlSelectSingle, new { Id = id });
        var material           = await multi.ReadFirstAsync<Material>();
        material.SearchTagsIds = (await multi.ReadAsync<Guid>()).ToList();
        material.Suppliers     = (await multi.ReadAsync<Guid>()).ToList();
        return material;
    });
}

public override async Task<bool> AddAsync(Material item)
{
    var result = await base.AddAsync(item);
    if (result)
    {
        item.LogicalIdNumber = await ExecuteAsync(async connection =>
            await connection.QuerySingleAsync<int>("SELECT LogicalIdNumber FROM Materials WHERE Id = @Id;", new { Id = item.Id }));
    }
    return result;
}

public override async Task<List<Material>> GetListAsync(List<Guid> tags)
{
    if (!tags.Any()) return await GetListAsync();
    var items = await ExecuteAsync(async connection =>
        (await connection.QueryAsync<Material>(SqlGetAllFilterByTags, new { ids = tags })).ToList());
    await ParallelRequestAsync(items, async (connection, item) =>
    {
        await using var multi = await connection.QueryMultipleAsync(SelectSubTables, new { Id = item.Id });
        item.SearchTagsIds = (await multi.ReadAsync<Guid>()).ToList();
        item.Suppliers     = (await multi.ReadAsync<Guid>()).ToList();
    });
    return items;
}

public async Task<bool> CanByDeletedAsync(Guid materialId)
{
    var result = await ExecuteAsync(async connection =>
        await connection.ExecuteScalarAsync<int>(CanDelete, new { Id = materialId }));
    return result == 0;
}

public async Task<List<MaterialSupplier>> GetSuppliersAsync()
{
    return await ExecuteAsync(async connection =>
        (await connection.QueryAsync<MaterialSupplier>(SqlGetMaterialsSuppliers)).ToList());
}

public override async Task AddRowsAsync(Material item, DbTransaction transaction)
{
    var suppliers  = item.Suppliers.Select(id => new { MaterialId = item.Id, SupplierId = id });
    await transaction.ExecuteAsync("INSERT INTO Materials_Suppliers(MaterialId,SupplierId) VALUES (@MaterialId,@SupplierId)", suppliers);

    var searchTags = item.SearchTagsIds.Select(id => new { MaterialId = item.Id, SearchTagId = id });
    await transaction.ExecuteAsync("INSERT INTO Materials_SearchTags(MaterialId,SearchTagId) VALUES (@MaterialId,@SearchTagId)", searchTags);
}
```

---

### `ProductsHandler.cs`

```csharp
public override async Task<List<Product>> GetListAsync()
{
    var items = await base.GetListAsync();
    await ParallelRequestAsync(items, async (connection, item) =>
    {
        await using var multi = await connection.QueryMultipleAsync(SelectSubTables, new { Id = item.Id });
        item.Discounts     = (await multi.ReadAsync<DiscountItem>()).ToList();
        item.SearchTagsIds = (await multi.ReadAsync<Guid>()).ToList();
        item.Suppliers     = (await multi.ReadAsync<Guid>()).ToList();
    });
    return items;
}

public override async Task<Product?> GetAsync(Guid id)
{
    return await ExecuteAsync(async connection =>
    {
        await using var multi = await connection.QueryMultipleAsync(SqlSelectSingle, new { Id = id });
        var item           = await multi.ReadFirstAsync<Product>();
        item.Discounts     = (await multi.ReadAsync<DiscountItem>()).ToList();
        item.SearchTagsIds = (await multi.ReadAsync<Guid>()).ToList();
        item.Suppliers     = (await multi.ReadAsync<Guid>()).ToList();
        return item;
    });
}

public override async Task<bool> AddAsync(Product item)
{
    var result = await base.AddAsync(item);
    if (result)
    {
        item.LogicalIdNumber = await ExecuteAsync(async connection =>
            await connection.QuerySingleAsync<int>("SELECT LogicalIdNumber FROM Products WHERE Id = @Id;", new { Id = item.Id }));
    }
    return result;
}

public async Task<List<ProductSupplier>> GetSuppliersAsync()
{
    return await ExecuteAsync(async connection =>
        (await connection.QueryAsync<ProductSupplier>(SqlGetMaterialsSuppliers)).ToList());
}

public override async Task AddRowsAsync(Product item, DbTransaction transaction)
{
    var suppliers  = item.Suppliers.Select(id => new { ProductId = item.Id, SupplierId = id });
    await transaction.ExecuteAsync("INSERT INTO Products_Suppliers(ProductId,SupplierId) VALUES (@ProductId,@SupplierId)", suppliers);

    var discounts  = item.Discounts.Select(d => new { ProductId = item.Id, d.FromQuantity, d.ToQuantity, d.Discount });
    await transaction.ExecuteAsync("INSERT INTO Products_Discounts(ProductId,FromQuantity,ToQuantity,Discount) VALUES (@ProductId,@FromQuantity,@ToQuantity,@Discount)", discounts);

    var searchTags = item.SearchTagsIds.Select(id => new { ProductId = item.Id, SearchTagId = id });
    await transaction.ExecuteAsync("INSERT INTO Products_SearchTags(ProductId,SearchTagId) VALUES (@ProductId,@SearchTagId)", searchTags);
}
```

---

### `SuppliersHandler.cs`

```csharp
public override async Task<List<Supplier>> GetListAsync()
{
    var items = await base.GetListAsync();
    await GetDetailsAsync(items);
    return items;
}

public override async Task<Supplier?> GetAsync(Guid id)
{
    return await ExecuteAsync(async connection =>
    {
        await using var multi = await connection.QueryMultipleAsync(SqlSelectSingle, new { Id = id });
        var supplier            = await multi.ReadFirstAsync<Supplier>();
        supplier.SupplierContact = (await multi.ReadAsync<SupplierContact>()).ToList();
        supplier.SearchTagsIds   = (await multi.ReadAsync<Guid>()).ToList();
        return supplier;
    });
}

public override async Task<List<Supplier>> GetListAsync(List<Guid> tags)
{
    if (!tags.Any()) return await GetListAsync();
    var items = await ExecuteAsync(async connection =>
        (await connection.QueryAsync<Supplier>(SqlGetAllFilterByTags, new { ids = tags })).ToList());
    await GetDetailsAsync(items);
    return items;
}

public async Task<List<Supplier>> GetByIdsAsync(List<Guid> ids)
{
    var results = await ExecuteAsync(async connection =>
        (await connection.QueryAsync<Supplier>("SELECT * FROM Suppliers WHERE Id in @Ids Order by Name;", new { Ids = ids })).ToList());
    await GetDetailsAsync(results);
    return results;
}

public override async Task AddRowsAsync(Supplier item, DbTransaction transaction)
{
    var date = DateTime.UtcNow;
    var contacts = item.SupplierContact.Select(c => new
    {
        SupplierId        = item.Id,
        c.Name,
        c.Email,
        c.Phone,
        CreateDateTime    = c.IsUpdate ? c.CreateDateTime : date,
        UpdateDateTime    = date
    });
    await transaction.ExecuteAsync(
        "INSERT INTO Suppliers_Contact(SupplierId,Name,Email,Phone,CreateDateTime,UpdateDateTime) VALUES (@SupplierId,@Name,@Email,@Phone,@CreateDateTime,@UpdateDateTime)",
        contacts);

    var searchTags = item.SearchTagsIds.Select(id => new { SupplierId = item.Id, SearchTagId = id });
    await transaction.ExecuteAsync(
        "INSERT INTO Suppliers_SearchTags(SupplierId,SearchTagId) VALUES (@SupplierId,@SearchTagId)",
        searchTags);
}

private async Task GetDetailsAsync(List<Supplier> items)
{
    await ParallelRequestAsync(items, async (connection, item) =>
    {
        await using var multi = await connection.QueryMultipleAsync(SelectSubTables, new { Id = item.Id });
        item.SupplierContact = (await multi.ReadAsync<SupplierContact>()).ToList();
        item.SearchTagsIds   = (await multi.ReadAsync<Guid>()).ToList();
    });
}
```

---

### `SearchTagsHandler.cs`

```csharp
public async Task<List<SearchTag>> GetListAsync(List<Guid> ids)
{
    return await ExecuteAsync(async connection =>
        (await connection.QueryAsync<SearchTag>("SELECT * FROM SearchTags WHERE Id in @ids", new { ids })).ToList());
}
```

> `SearchTagsHandler` inherits all other async CRUD from `Handler<T>` base — nothing else to override.

---

## 4. Filtec.Services.Interface

> **Layer boundary:** Handler-layer async methods (`IHandler<T>`) return raw types — `Task<bool>`, `Task<List<T>>`, `Task<T?>`. Service-layer async write methods return `ServiceResult` (validation + error surface). Service-layer read methods also return raw types — components bind to them directly and wrapping in `ServiceResult` adds boilerplate with no benefit.

### `BaseServices/IBaseService.cs`

```csharp
public interface IBaseService<T> where T : BaseItem
{
    // ── Sync (unchanged) ──────────────────────────────────────────────
    List<T> GetList();
    T Get(Guid id);
    bool Add(T item);
    bool Update(T item);
    bool Remove(Guid id);

    // ── Async (new) ───────────────────────────────────────────────────
    Task<List<T>> GetListAsync();                                // raw — components bind directly
    Task<T?> GetAsync(Guid id);                                  // raw — null = not found
    Task<ServiceResult> AddAsync(T item, string? userId = null);
    Task<ServiceResult> UpdateAsync(T item, string? userId = null);
    Task<ServiceResult> RemoveAsync(Guid id, string? userId = null);
}
```

> ⚠ **Superseded on both counts.**
> 1. **The sync block is gone.** The additive strategy described in this doc existed to keep an
>    external caller compiling; that caller was removed, so the sync members were dropped from
>    `IHandler`/`IBaseService` and their tag variants, along with every sync sibling on the concrete
>    handlers and services. `Filtec.Data.Json` keeps synchronous bodies as `protected` implementation
>    detail. See `doc/30-code-improvements.md` item 12.
> 2. **`userId` is gone** — never read, never passed; the `IHistoryHandler` audit trail below was never built.
>
> The implemented signatures are `AddAsync(T)`, `UpdateAsync(T)`, `RemoveAsync(Guid)`, and `RemoveAsync`
> runs the `CanByDeletedAsync` guard (`doc/27-service-layer.md`).

---

### `BaseServices/IBaseServiceWitTags.cs`

```csharp
public interface IBaseServiceWitTags<T> : IBaseService<T> where T : BaseItemWithTags
{
    List<T> GetList(List<Guid> tags);
    List<Guid> GetAllTags();

    Task<List<T>> GetListAsync(List<Guid> tags);
    Task<List<Guid>> GetAllTagsAsync();
}
```

---

### `IFormulasService.cs`

```csharp
public interface IFormulasService : IBaseServiceWitTags<Formula>
{
    List<Formula> GetListWithPrices(List<Guid> tags);
    List<Formula> GetByMaterialId(Guid materialId);

    Task<List<Formula>> GetListWithPricesAsync(List<Guid> tags);    // new
    Task<List<Formula>> GetByMaterialIdAsync(Guid materialId);       // new
}
```

---

## 5. Filtec.Services — Implementations

### `BaseServices/BaseService.cs`

```csharp
public virtual async Task<List<T>> GetListAsync()   => (await Handler.GetListAsync()) ?? [];
public virtual async Task<T?> GetAsync(Guid id)     => await Handler.GetAsync(id);

public virtual async Task<ServiceResult> AddAsync(T item, string? userId = null)
{
    var validation = await ValidateForAddAsync(item);
    if (!validation.Success) return validation;
    var ok = await Handler.AddAsync(item);
    if (!ok) return ServiceResult.Fail("Error al guardar el registro.");
    await _history.AddAsync(new History { TableName = typeof(T).Name, ForeignKey = item.Id, UserId = userId, Note = "Created" });
    return ServiceResult.Ok();
}

public virtual async Task<ServiceResult> UpdateAsync(T item, string? userId = null)
{
    var validation = await ValidateForUpdateAsync(item);
    if (!validation.Success) return validation;
    var ok = await Handler.UpdateAsync(item);
    if (!ok) return ServiceResult.Fail("Error al actualizar el registro.");
    await _history.AddAsync(new History { TableName = typeof(T).Name, ForeignKey = item.Id, UserId = userId, Note = "Updated" });
    return ServiceResult.Ok();
}

public virtual async Task<ServiceResult> RemoveAsync(Guid id, string? userId = null)
{
    var validation = await ValidateForDeleteAsync(id);
    if (!validation.Success) return validation;
    var ok = await Handler.RemoveAsync(id);
    if (!ok) return ServiceResult.Fail("Error al eliminar el registro.");
    await _history.AddAsync(new History { TableName = typeof(T).Name, ForeignKey = id, UserId = userId, Note = "Deleted" });
    return ServiceResult.Ok();
}

// Validation hooks — override per service; default = always valid
protected virtual Task<ServiceResult> ValidateForAddAsync(T item)    => Task.FromResult(ServiceResult.Ok());
protected virtual Task<ServiceResult> ValidateForUpdateAsync(T item) => Task.FromResult(ServiceResult.Ok());
protected virtual Task<ServiceResult> ValidateForDeleteAsync(Guid id) => Task.FromResult(ServiceResult.Ok());
```

---

### `BaseServices/BaseServiceWitTags.cs`

```csharp
public async Task<List<T>> GetListAsync(List<Guid> tags) => await Handler.GetListAsync(tags);
public async Task<List<Guid>> GetAllTagsAsync()           => await Handler.GetAllTagsAsync();
```

---

### `FormulasService.cs`

```csharp
public override async Task<Formula?> GetAsync(Guid id)
{
    var recipe   = await base.GetAsync(id);
    var materials = await materialesService.GetListAsync();
    var cache    = new ConcurrentDictionary<Guid, Material>();
    SetMoreInformation(recipe, cache, materials);
    return recipe;
}

public async Task<List<Formula>> GetListWithPricesAsync(List<Guid> tags)
{
    var items     = await Handler.GetListAsync(tags);
    var materials  = await materialesService.GetListAsync();
    var cache     = new ConcurrentDictionary<Guid, Material>();
    items.ForEach(item => SetMoreInformation(item, cache, materials));
    return items;
}

public async Task<List<Formula>> GetByMaterialIdAsync(Guid materialId)
    => await Handler.GetByMaterialIdAsync(materialId);
```

> `SetMoreInformation` is pure in-memory computation (no I/O) — stays synchronous.

---

## 6. Effect on Filtec.Admin

Blazor components `await` service async methods directly — **no `Task.Run`**. The only HTTP path is `ExportController`, which also awaits service methods directly.

```csharp
// Blazor component — OnInitializedAsync
protected override async Task OnInitializedAsync()
{
    var result = await _formulasService.GetListWithPricesAsync(_selectedTagIds);
    _items = result ?? [];
}

// ExportController — direct await, no Task.Run
[HttpGet("formulas")]
public async Task<IActionResult> Formulas()
{
    var bytes = await _export.ExportFormulasAsync();
    return File(bytes, Xlsx, "formulas.xlsx");
}
```

> **Never load a list with `OnInitialized` + `ContinueWith`.** Six list components did
> (`_ = _service.GetListAsync([]).ContinueWith(t => { _items = t.Result; … })`), which swallowed load
> failures — the user got an empty table and no message — and forced a compensating
> `InvokeAsync(StateHasChanged)` because the continuation ran off the renderer's context. They now
> `await` their own `LoadData(...)` from `OnInitializedAsync`, which already had the try/catch and the
> error toast. `ListBase<T>` does this for you; prefer inheriting it.
>
> Same rule for `async void` on a component method: use `async Task` so an exception is observed instead
> of tearing down the circuit.

---

## Implementation Order

```
1. Filtec.Data.Interface    → IHandler, IHandlerWitTags, entity handlers
2. Filtec.Data.Sql          → Handler<T>, HandlerWithTags<T> (base helpers first)
3. Filtec.Data.Sql          → concrete handlers (FormulasHandler, Materials, Products, Suppliers, SearchTags)
4. Filtec.Services.Interface → IBaseService, IBaseServiceWitTags, IFormulasService
5. Filtec.Services           → BaseService, BaseServiceWitTags, FormulasService
6. Filtec.Admin              → Blazor components + ExportController (use Async methods)
```

Build and verify at each step before moving to the next.

---

## What Does NOT Change

- `Filtec.Data.Json` — keeps its sync bodies as implementation detail behind the async interface
- All SQL strings (`SqlSelectAll`, `SqlAdd`, etc.) — unchanged
- `FormulaHelper.SetCalculatePrices()` — pure math, stays sync
- `ConverterService` — pure math, stays sync
