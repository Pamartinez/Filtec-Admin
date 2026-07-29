# Service Layer Architecture — Filtec.Services

## Core Principle

`Filtec.Services` owns **all business logic**. Neither controllers nor Blazor components contain logic — they only call services and react to results.

```
Blazor component  ──┐
                    ├──► Filtec.Services ──► Filtec.Data (handler)
API controller    ──┘
```

Both callers use the **same service method**. No duplication between web and API paths.

---

## Where things belong

| Concern | Rule |
|---|---|
| Business logic | **All in Filtec.Services** — never in components |
| Validation | **In the service layer**, not in UI event handlers |
| History tracking | **In the service layer**, after each write — not yet implemented |
| Return type | `ServiceResult` for writes; `T?` for reads |

---

## ServiceResult — Common Return Type

All async service methods return `ServiceResult` or `ServiceResult<T>`. This is the single validation/error surface for both Blazor and API callers.

```csharp
// src/Filtec.Services/ServiceResult.cs
public record ServiceResult(bool Success, string? Error = null)
{
    public static ServiceResult Ok()                => new(true);
    public static ServiceResult Fail(string error)  => new(false, error);
}

public record ServiceResult<T>(bool Success, T? Data = default, string? Error = null)
{
    public static ServiceResult<T> Ok(T data)       => new(true, Data: data);
    public static ServiceResult<T> Fail(string error) => new(false, Error: error);
}
```

### How each caller handles it

**Blazor component (direct call):**
```csharp
var result = await _materialsService.AddAsync(model, _currentUserId);
if (result.Success)
    _notification.Success("Material guardado.");
else
    _notification.Error(result.Error);
```

**API controller (thin wrapper):**
```csharp
[HttpPost]
public async Task<IActionResult> Add(Material material)
{
    var result = await _materialsService.AddAsync(material, User.FindFirstValue(ClaimTypes.NameIdentifier));
    return result.Success ? Ok() : BadRequest(result.Error);
}
```

Same service method. Zero duplication.

---

## Async Interface Pattern

**The service and handler interfaces are async-only** — the sync overloads that once sat alongside
them have been removed (see `doc/30-code-improvements.md` item 12). Note this covers the
*interfaces*: `Filtec.Data.Json`'s concrete handlers still implement sync methods internally and
wrap them in `Task.FromResult` (`Handlers/Handler.cs:94-98`).

```csharp
// src/Filtec.Services.Interface/BaseServices/IBaseService.cs
public interface IBaseService<T>
{
    // Reads return raw types — components bind directly; no ServiceResult wrapper needed
    Task<List<T>> GetListAsync();
    Task<T?> GetAsync(Guid id);
    // Writes return ServiceResult — validation errors surface here
    Task<ServiceResult> AddAsync(T item);
    Task<ServiceResult> UpdateAsync(T item);
    Task<ServiceResult> RemoveAsync(Guid id);
}
```

> `Filtec.Data.Json` still has synchronous *bodies* — its store is a file-backed `List<T>`, so the work
> really is synchronous and the async members wrap it in `Task.FromResult`. Those methods are
> `protected`: implementation detail, not API. Never call one handler's sync body from another handler —
> go through the async interface.

> The writes used to carry a trailing `string? userId = null` for the `IHistoryHandler` audit trail
> described below. Nothing ever read it and no caller ever passed it — `History` and `IHistoryHandler`
> were never built — so it was removed. Re-add it with the audit trail if that work happens.

---

## BaseService — Async Implementation

> **Note:** The current `BaseService.cs` only has sync methods. The async methods below — including `IHistoryHandler` injection and history writes — are **planned additions** to be implemented during Phase 1 of the web migration. Do not modify the existing class until then.

```csharp
// src/Filtec.Services/BaseServices/BaseService.cs (extended — planned)
public class BaseService<T, H>(H handler, IHistoryHandler historyHandler)
    : IBaseService<T>
    where T : BaseItem
    where H : IHandler<T>
{
    protected readonly H Handler = handler;
    private readonly IHistoryHandler _history = historyHandler;

    // --- existing sync methods unchanged ---

    public virtual async Task<List<T>> GetListAsync()   => (await Handler.GetListAsync()) ?? [];
    public virtual async Task<T?> GetAsync(Guid id)     => await Handler.GetAsync(id);

    public virtual async Task<ServiceResult> AddAsync(T item, string? userId = null)
    {
        var validation = await ValidateForAddAsync(item);
        if (!validation.Success) return validation;

        var ok = await Handler.AddAsync(item);   // handler sets Id, CreateDateTime, UpdateDateTime
        if (!ok) return ServiceResult.Fail("Error al guardar el registro.");

        await _history.AddAsync(new History
        {
            TableName  = typeof(T).Name,
            ForeignKey = item.Id,   // handler sets item.Id = Guid.NewGuid() before returning
            UserId     = userId,
            Note       = "Created"
        });

        return ServiceResult.Ok();
    }

    public virtual async Task<ServiceResult> UpdateAsync(T item, string? userId = null)
    {
        var validation = await ValidateForUpdateAsync(item);
        if (!validation.Success) return validation;

        var ok = await Handler.UpdateAsync(item);   // handler sets UpdateDateTime
        if (!ok) return ServiceResult.Fail("Error al actualizar el registro.");

        await _history.AddAsync(new History
        {
            TableName = typeof(T).Name,
            ForeignKey = item.Id,
            UserId = userId,
            Note = "Updated"
        });

        return ServiceResult.Ok();
    }

    public virtual async Task<ServiceResult> RemoveAsync(Guid id, string? userId = null)
    {
        var validation = await ValidateForDeleteAsync(id);
        if (!validation.Success) return validation;

        var ok = await Handler.RemoveAsync(id);
        if (!ok) return ServiceResult.Fail("Error al eliminar el registro.");

        await _history.AddAsync(new History
        {
            TableName = typeof(T).Name,
            ForeignKey = id,
            UserId = userId,
            Note = "Deleted"
        });

        return ServiceResult.Ok();
    }

    // --- Validation hooks — override per service ---

    protected virtual Task<ServiceResult> ValidateForAddAsync(T item)
        => Task.FromResult(ServiceResult.Ok());

    protected virtual Task<ServiceResult> ValidateForUpdateAsync(T item)
        => Task.FromResult(ServiceResult.Ok());

    protected virtual Task<ServiceResult> ValidateForDeleteAsync(Guid id)
        => Task.FromResult(ServiceResult.Ok());
}
```

---

## Delete guards — `CanByDeletedAsync` (implemented)

`BaseService.RemoveAsync` runs the guard itself, so a service never overrides `RemoveAsync` just to
refuse a delete. It declares two members instead:

```csharp
public virtual string CanDeleteMessage => "El registro no se puede eliminar porque ha sido utilizado.";
public virtual Task<bool> CanByDeletedAsync(Guid id) => Task.FromResult(true);
```

```csharp
// src/Filtec.Services/MaterialesService.cs — the whole guard
public override Task<bool> CanByDeletedAsync(Guid id) => Handler.CanByDeletedAsync(id);
public override string CanDeleteMessage => "El material no se puede eliminar porque ha sido utilizado.";
```

`AddErrorMessage` / `UpdateErrorMessage` / `DeleteErrorMessage` are `protected virtual` on the same
class, for services that need their own wording on a failed write (see `AusenciasService`).

### Which entities need a guard

Derived from the inbound foreign keys in `SQL/SqlQuery.sql`. An entity's own child/link tables don't
count — `SqlDelete` already purges those. Only references **from another module** block a delete.

| Entity | Referenced by | Guard |
|---|---|---|
| Materials | `Formulas_Materials` | `Handler.CanByDeletedAsync` |
| Formulas | `Presentaciones.FormulaId` | `!IsFormulaUsedAsync` |
| Packings | `Presentaciones.PackingId` | `Handler.CanBeDeletedAsync` |
| Suppliers | `Materials_Suppliers`, `Products_Suppliers`, `Packings_Suppliers` | three `IsSupplierUsedAsync` calls |
| Employees | `Ausencias.EmployeeId` (`UserAccounts` cascades instead) | `IsEmployeeUsedAsync` — hand-written, `EmpleadosService` is not a `BaseService` |
| Products, Presentaciones, Ausencias, SearchTags | nothing | none — base returns `true` |

Two rules learned while wiring this up:

- **Cross-module link rows belong in `SqlDelete`, never in `SqlDeleteSubQueries`.** `UpdateAsync` runs
  `SqlDeleteSubQueries` and then `AddRowsAsync`, so anything listed there that `AddRows` does not
  re-insert is silently destroyed on every edit. That is why the Employees → `UserAccounts` cascade and
  the Suppliers → `Materials_Suppliers` cleanup sit in `SqlDelete`.
- **A JSON handler must answer the same question as its SQL twin.** `src/Filtec.Data.Json/PackingHandler`
  returned `true` unconditionally while the SQL one counted `Presentaciones` rows; the service papered
  over it. QA runs on JSON, so a check that only exists in SQL is a check QA cannot see.

### FormulasService — price recalculation before save

```csharp
protected override async Task<ServiceResult> ValidateForAddAsync(Formula item)
{
    item.SetCalculatePrices();   // pure math — synchronous
    return ServiceResult.Ok();
}

protected override async Task<ServiceResult> ValidateForUpdateAsync(Formula item)
{
    item.SetCalculatePrices();
    return ServiceResult.Ok();
}
```

---

## Controller Pattern — Thin

Controllers contain **no logic**. They:
1. Call the service
2. Map `ServiceResult` to an HTTP response
3. Pass `userId` from the auth claims

```csharp
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MaterialsController(IMaterialesService service) : ControllerBase
{
    private string? UserId => User.FindFirstValue(ClaimTypes.NameIdentifier);

    [HttpGet]
    public async Task<IActionResult> GetList()
    {
        var items = await service.GetListAsync();
        return Ok(items);
    }

    [HttpPost]
    public async Task<IActionResult> Add(Material material)
    {
        var result = await service.AddAsync(material, UserId);
        return result.Success ? Ok() : BadRequest(result.Error);
    }

    [HttpPut]
    public async Task<IActionResult> Update(Material material)
    {
        var result = await service.UpdateAsync(material, UserId);
        return result.Success ? Ok() : BadRequest(result.Error);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Remove(Guid id)
    {
        var result = await service.RemoveAsync(id, UserId);
        return result.Success ? Ok() : BadRequest(result.Error);
    }
}
```

---

## File Structure

```
src/Filtec.Services/
├── BaseServices/
│   ├── BaseService.cs             ← async methods + validation hooks + history
│   └── BaseServiceWithTags.cs
├── ServiceResult.cs               ← shared result type (NEW)
├── MaterialesService.cs           ← overrides ValidateForDeleteAsync
├── FormulasService.cs             ← overrides Validate* + price recalc
├── ProductosService.cs
├── SuppliersServices.cs
├── SearchTagsServices.cs
└── Dependency/
    └── ServicesRegistry.cs
```

---

## Rules

- **No logic in controllers.** If a controller has an `if` statement, the logic belongs in a service.
- **No logic in Blazor components.** Components call service methods and react to `ServiceResult`.
- **Validation in `ValidateFor*Async` hooks only.** Never duplicate a business rule in two places.
- **Delete guards go in `CanByDeletedAsync`, never in a `RemoveAsync` override.** One rule, one place,
  and the message travels with it as `CanDeleteMessage`.
- **History is the service's responsibility.** Callers never write to `History` directly.
