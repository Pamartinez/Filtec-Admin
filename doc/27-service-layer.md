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
| Return type | `ServiceResult` for writes; `T?` for reads |

> **No audit trail.** An `IHistoryHandler` / `History` audit trail was specified in the pre-code docs
> and never built; it has been dropped, not deferred (`doc/39-app-behavior-map.md` §15.13). The only
> change tracking is `CreateDateTime` / `UpdateDateTime` on `BaseItem`. The original design is kept for
> reference in `doc/archive/06-data-models-csharp.md`.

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

**Everything is async, interfaces and implementations alike.** The sync overloads that once sat alongside
the interfaces went with `doc/archive/30-code-improvements.md` item 12, and the sync *bodies* that survived behind
them belonged to `Filtec.Data.Json`, deleted 2026-07-30. Dapper is genuinely async, so nothing wraps a
synchronous call in `Task.FromResult` any more.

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


> The writes used to carry a trailing `string? userId = null` for the audit trail that was once planned.
> Nothing ever read it and no caller ever passed it, so it was removed — and the audit trail itself is
> now dropped rather than deferred, so the parameter is not coming back.

---

## BaseService — Async Implementation

`src/Filtec.Services/BaseServices/BaseService.cs` as built. Each write is a short-circuit chain:
access check → uniqueness guard → `BeforeSaveAsync` → handler. The first non-null `ServiceResult` wins, so
an unauthorised caller never reaches the handler and never learns whether a record exists.

```csharp
public class BaseService<T, H>(H handler, IAccessContext access) : IBaseService<T>
    where T : BaseItem
    where H : IHandler<T>
{
    public readonly H Handler = handler;
    protected readonly IAccessContext Access = access;

    public virtual async Task<List<T>> GetListAsync() => await Handler.GetListAsync();
    public virtual async Task<T?> GetAsync(Guid id)   => await Handler.GetAsync(id);

    public virtual async Task<ServiceResult> AddAsync(T item)
    {
        var denied = await Access.DenyCreateAsync(ModuleKey) ?? await CanAddUpdateAsync(item);
        if (denied is not null) return denied;

        await BeforeSaveAsync(item);

        return await Handler.AddAsync(item) ? ServiceResult.Ok() : ServiceResult.Fail(AddErrorMessage);
    }

    public virtual async Task<ServiceResult> UpdateAsync(T item)
    {
        var denied = await Access.DenyEditAsync(ModuleKey) ?? await CanAddUpdateAsync(item);
        if (denied is not null) return denied;

        await BeforeSaveAsync(item);

        return await Handler.UpdateAsync(item) ? ServiceResult.Ok() : ServiceResult.Fail(UpdateErrorMessage);
    }

    public virtual async Task<ServiceResult> RemoveAsync(Guid id)
    {
        var denied = await Access.DenyDeleteAsync(ModuleKey);
        if (denied is not null) return denied;

        // Reads throw (Handler.ExecuteAsync) and deletes fire straight from the table with no
        // try/catch of their own, so an unreadable precondition becomes a refusal — never delete a
        // record we could not prove is unreferenced.
        try
        {
            if (!await CanBeDeletedAsync(id)) return ServiceResult.Fail(CanDeleteMessage);
        }
        catch (Exception)
        {
            return ServiceResult.Fail(DeleteErrorMessage);
        }

        return await Handler.RemoveAsync(id) ? ServiceResult.Ok() : ServiceResult.Fail(DeleteErrorMessage);
    }

    // Both permissive. SaveGuardService overrides them; staying on this class is the opt-out.
    // NOTE the two conventions: null = permitted here, true = permitted for the delete guard.
    protected virtual Task<ServiceResult?> CanAddUpdateAsync(T item) => Task.FromResult<ServiceResult?>(null);
    protected virtual Task<bool> CanBeDeletedAsync(Guid id) => Task.FromResult(true);

    // Last chance to touch the item before the write. Runs AFTER the guards.
    protected virtual Task BeforeSaveAsync(T item) => Task.CompletedTask;

    protected virtual string? ModuleKey => null;   // null = module everyone may open

    protected virtual string DuplicateMessage => "Ya existe un registro con ese nombre.";
}
```

The **pipeline stays on this class even though the forwarding does not**, and that is not an accident: the
access check has to run strictly before either guard. Move the guards into `SaveGuardService.AddAsync` and
an unauthorised caller gets *"Ya existe un material con ese nombre"* instead of a permission error — which
also turns the guard into a name-probing oracle. Pinned by
`ServiceAccessTests.RemoveAsync_LevelCannotDelete_RefusedBeforeTheInUseCheck`.

Note there are no `ValidateForAddAsync` / `ValidateForUpdateAsync` / `ValidateForDeleteAsync` hooks —
an earlier draft of this doc specified them. Validation reaches the service through the two `Can…Async`
guards, and pre-write mutation through `BeforeSaveAsync`.

### Do not override `AddAsync` / `UpdateAsync`

**The hooks exist so that no service has to.** A service states its rule as `CanAddUpdateAsync` +
`DuplicateMessage` and its pre-write step as `BeforeSaveAsync`; the pipeline above is written once. As of
2026-07-31 **no service in the project overrides `AddAsync` or `UpdateAsync`.**

`AusenciasService` used to, and it shows why the rule matters. Its uniqueness key is `(EmployeeId, Date)`
rather than `Name`, and back when `CanAddUpdateAsync` returned a bare `bool` there was no way to attach its
own message — so it overrode both write methods, re-implementing the access check and the write-to-result
mapping in each. Two copies of the pipeline to keep in step with this one, for a rule and a one-line
enrichment. `CanAddUpdateAsync` returning a `ServiceResult?` is what removed the need.

If a service ever does look like it needs the override, check first whether it wants a hook that does not
exist yet — adding one is cheaper than a second copy of the pipeline.

### Uniqueness — one COUNT, owned by the handler, keyed on whatever the entity uses

`CanAddUpdateAsync` asks the handler one question, and the handler answers with one query. The key is not
always the name:

```sql
-- Materials and the other five tagged entities
SELECT COUNT(1) FROM Materials WHERE Name = @Name AND Id <> @Id;

-- Ausencias: (EmployeeId, Date). CAST is load-bearing — the column is DATE, the model is DateTime, and
-- the picker can carry a time, which a bare `=` would fail to match against a stored midnight.
SELECT COUNT(1) FROM Ausencias
WHERE EmployeeId = @EmployeeId AND Date = CAST(@Date AS DATE) AND Id <> @Id;

-- Empleados: the cédula's digits, so "1-0479-0037" clashes with "104790037"
SELECT COUNT(1) FROM Employees
WHERE REPLACE(REPLACE(Cedula, '-', ''), ' ', '') = REPLACE(REPLACE(@Cedula, '-', ''), ' ', '')
  AND Id <> @Id;
```

The **whole item** is the Dapper parameter object, so each statement names the columns it needs and binds
by property. That is what lets one method on `Handler<T>` serve three different keys.

It used to compare against `Handler.GetListAsync()` instead. On SQL that is a `SELECT *` **plus one
child-row query per row** (`HandlerWithTags.EnrichAsync` → `ParallelRequestAsync`) — roughly 401 queries
to save one of 400 materials, with every child row fetched and discarded, since only `Id` and `Name` are
read. It was free on the old JSON store, which is why it survived until the SQL switch. Guarded by
`ServiceUniquenessTests.AddAsync_AsksTheHandlerAndNeverLoadsTheWholeList`.

Two things about the shape, both deliberate:

- **The query lives on the handler, the message on the service.** `CanAddUpdateAsync(T item)` is declared
  by `ISaveGuardHandler<T>` and implemented once on `Handler<T>`; the entity opts in by having its
  per-entity interface declare that interface, and `SqlCanAddUpdate` is `abstract` so the handler cannot
  then forget the query. `""` means "no uniqueness rule" and permits.
- **`true` means PERMITTED at the handler boundary**, so nothing ever negates there. The SQL body reads
  `count == 0`; an unreadable answer throws rather than returning, because `ExecuteAsync` rethrows. Both
  directions fail closed, and so do the tests: Moq's unstubbed `Task<bool>` is `false`, so a forgotten
  stub refuses loudly instead of silently disabling the rule. **Any test that saves through a guarded
  service must stub `CanAddUpdateAsync` → `true`.**
- **The service-side `CanAddUpdateAsync` is the one exception to that polarity**: it returns `null` to
  permit, so it composes with `DenyCreateAsync`/`DenyEditAsync` and can carry a message when it refuses.
  Its sibling `CanBeDeletedAsync` stays `bool` — a delete guard has nothing entity-specific to say, and
  `CanDeleteMessage` covers it.

There is **no "empty name skips the guard" short-circuit** any more. It existed so a blank field reported
`[Required]` rather than "already exists", but it also silently disabled the guard for any entity whose
`Name` is always empty — which is exactly Ausencias. Each entity's `SqlCanAddUpdate` is now the whole rule,
and every name-keyed modal marks Nombre `Required`, so a blank name does not reach the service in the app.
Pinned by `ServiceUniquenessTests.AddAsync_EmptyName_ReachesTheGuardAndIsStillLeftToTheFormsRequiredRule`.

The polarity is written down because getting it wrong is not hypothetical. An intermediate revision had
`CanAddUpdateAsync` return `count != 0` ("the name is taken") while `CanBeDeletedAsync` returned "deletion
allowed" — opposite conventions behind identical `Can…` names. The service negated both, so material
deletion came out inverted: unused materials refused, materials in a fórmula deleted.

`Name` is **trimmed on the way in** (`item.Name = item.Name?.Trim()`), not just inside the comparison:
the stored value is what the SQL predicate compares, and `=` ignores trailing blanks but not leading
ones. Trimming the column instead would make the predicate non-SARGable.

Case-insensitivity comes from the column collation, `SQL_Latin1_General_CP1_CI_AS`, which is also
accent-**sensitive**: `"Café"` and `"Cafe"` are different names. It used to be two mechanisms that had to
agree (`OrdinalIgnoreCase` on the JSON store), and the casing matrix was asserted at both layers; with one
backend the collation is the single source, and `qa/specs/validation-guards.spec.mjs` is what exercises it.
**No xUnit test covers it** — nothing constructs a SQL handler.

**Not closed by this:** the check and the write are separate round-trips, so two concurrent saves can
both pass. Only a DB constraint can close that, and only `Materials`, `SearchTags`,
`UserAccounts.UserName` and `Employees.Cedula` have one.

---

## The layering rule for guards

> **A guard is ONE read, owned by the handler** — one SQL statement, free to cross into tables another
> handler writes. That is the point.
>
> **A handler never injects another handler.**
>
> **Opting in is the per-entity interface** declaring `ISaveGuardHandler<T>`; the implementation is
> inherited once from `Handler<T>`. `IHandler<T>` stays exactly five members — `GetListAsync`, `GetAsync`,
> `AddAsync`, `UpdateAsync`, `RemoveAsync`.
>
> **The service supplies the message and nothing else,** by deriving `SaveGuardService` /
> `SaveGuardServiceWithTags`. Both guards return `true` = permitted, so nothing negates.

| | Handler | Service | Message |
|---|---|---|---|
| Uniqueness | `SqlCanAddUpdate` → `CanAddUpdateAsync(item)` | inherited from `SaveGuardService` | `DuplicateMessage` |
| Deletion | `SqlCanBeDeleted` → `CanBeDeletedAsync(id)` | inherited from `SaveGuardService` | `CanDeleteMessage` |

### Why this reverses an earlier decision

Both guards were previously **composed in the service** from per-referrer `Is…UsedAsync` facts, for a
concrete reason: a handler that asks about another entity's table needs that handler injected, and
`SuppliersHandler` would need `IMaterialsHandler` + `IPackingHandler` + `IProductsHandler` to answer "is
this supplier in use?" — all three of which already inject `ISuppliersHandler` for `GetSuppliersAsync`.
**Three simultaneous dependency cycles.** Handlers are singletons with constructor injection and MS.DI has
no lazy resolution, so that is a fatal `InvalidOperationException` — at `builder.Build()` in Development,
but only on the first request that touches it in Production, since `Program.cs` sets no `ValidateOnBuild`.
(The cycles were worst on the since-deleted JSON backend, where three handlers injected `ISuppliersHandler`
for `GetSuppliersAsync`; on SQL that composition was never needed, because the joins live in SQL.)

Expressing the guard as a **single read** dissolves the argument, because a read composes nothing:

```sql
-- SuppliersHandler.SqlCanBeDeleted — three link tables, one statement, no injection
SELECT (SELECT COUNT(1) FROM Materials_Suppliers WHERE SupplierId = @Id)
     + (SELECT COUNT(1) FROM Packings_Suppliers  WHERE SupplierId = @Id)
     + (SELECT COUNT(1) FROM Products_Suppliers  WHERE SupplierId = @Id);
```

Keep the cycle map anyway: "just inject the other handler" is the first thing anyone will try when adding
the ninth entity.

**Two costs of this shape, both deliberate:**

- **The two halves can still drift in one direction.** The constraint `H : ISaveGuardHandler<T>` means you
  cannot derive `SaveGuardService` for a handler that offers no guards — but a handler *can* offer guards
  while its service stays on plain `BaseService`, and every save then passes the permissive default with no
  compiler error. `SaveGuardDriftTests` walks the real assembly and fails on exactly that. Verified by
  rebasing `SearchTagsServices` onto `BaseService` and watching it break. Do not delete it.
- **Never shadow a `BaseItem` member.** `Presentacion` used to declare `public new string Name` for a
  non-null default, and that silently disabled its uniqueness check for the entire life of the feature:
  inside `BaseService<T,H> where T : BaseItem`, `item.Name` binds through the **constraint**, so the
  service read the base property while the modal and the handler wrote the shadow. It always saw null,
  short-circuited on "empty name", and never called the handler. `BaseItem.Name` now carries the `= ""`
  default so nobody needs to shadow it. (The empty-name short-circuit that made the bug *silent* is also
  gone as of 2026-07-31 — a shadowed `Name` would now reach the handler and refuse loudly instead.)

---

## Delete guards — `CanBeDeletedAsync` (implemented)

`BaseService.RemoveAsync` runs the guard itself, so a service never overrides `RemoveAsync` just to
refuse a delete. A guarded module writes **only its message** — the guard arrives with the base class:

```csharp
// src/Filtec.Services/MaterialesService.cs — the whole of it
internal class MaterialesService(IMaterialsHandler handler, IAccessContext access)
    : SaveGuardServiceWithTags<Material, IMaterialsHandler>(handler, access), IMaterialesService
{
    protected override string CanDeleteMessage    => "El material no se puede eliminar porque ha sido utilizado.";
    protected override string DuplicateMessage => "Ya existe un material con ese nombre.";
}
```

```csharp
// src/Filtec.Data.Sql/MaterialsHandler.cs — the guard itself
internal override string SqlCanBeDeleted =>
    "SELECT COUNT(1) FROM Formulas_Materials WHERE MaterialId = @Id;";
```

The read is fail-closed twice over: the SQL body reads `count == 0`, and `ExecuteAsync` rethrows rather
than returning a value, so an unreadable count cannot read as "not in use, go ahead and delete".
`RemoveAsync` then wraps the guard in a `try`/`catch` that turns the throw into `DeleteErrorMessage`.
Pinned by `BaseServiceTests.RemoveAsync_GuardReadFails_RefusesAndDeletesNothing`.

`AddErrorMessage` / `UpdateErrorMessage` / `DeleteErrorMessage` are `protected virtual` on the same
class, for services that need their own wording on a failed write (see `AusenciasService`).

### Which entities need a guard

Derived from the inbound foreign keys in `SQL/SqlQuery.sql`. An entity's own child/link tables don't
count — `SqlDelete` already purges those. Only references **from another module** block a delete.

| Entity | Referenced by | `SqlCanBeDeleted` reads |
|---|---|---|
| Materials | `Formulas_Materials` | `Formulas_Materials` |
| Formulas | `Presentaciones.FormulaId` | `Presentaciones` |
| Packings | `Presentaciones.PackingId` | `Presentaciones` |
| Suppliers | `Materials_Suppliers`, `Products_Suppliers`, `Packings_Suppliers` | all three, summed |
| Employees | `Ausencias.EmployeeId` (`UserAccounts` cascades instead) | `Ausencias` |
| Products, Presentaciones, Ausencias, SearchTags, UserAccounts | nothing | `""` → permitted |

`EmpleadosService` is the one caller that invokes its guard by hand, because it does not derive from
`BaseService`. The query still lives in `EmployeesHandler` like every other one.

Two rules learned while wiring this up:

- **Cross-module link rows belong in `SqlDelete`, never in `SqlDeleteSubQueries`.** `UpdateAsync` runs
  `SqlDeleteSubQueries` and then `AddRowsAsync`, so anything listed there that `AddRows` does not
  re-insert is silently destroyed on every edit. That is why the Employees → `UserAccounts` cascade and
  the Suppliers → `Materials_Suppliers` cleanup sit in `SqlDelete`.
- **`SqlCanBeDeleted` is `abstract`, so a missing guard cannot compile.** Every handler must state its
  query or state `""`. That is the only enforcement there is, and it matters more now than it did: **no
  xUnit test constructs a SQL handler**, so a query with the wrong table or column name is caught only by
  `qa/specs/` — `materiales`, `formulas`, `presentaciones` and `proveedores` each assert both directions of
  their delete.

> **Historical note, worth keeping.** This design was shaped by a second backend that no longer exists.
> `Filtec.Data.Json` was deleted on 2026-07-30; before that, every guard had to be implemented twice and
> the two could silently disagree — `Filtec.Data.Json/PackingHandler` once returned `true` unconditionally
> while the SQL one counted `Presentaciones` rows, and the service papered over it. That is why the guard
> is defined as *one read owned by the handler* rather than as a service-side composition: it was the only
> shape expressible on both. The shape is still the right one, but the reason is now history rather than a
> live constraint.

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
        var result = await service.AddAsync(material);
        return result.Success ? Ok() : BadRequest(result.Error);
    }

    [HttpPut]
    public async Task<IActionResult> Update(Material material)
    {
        var result = await service.UpdateAsync(material);
        return result.Success ? Ok() : BadRequest(result.Error);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Remove(Guid id)
    {
        var result = await service.RemoveAsync(id);
        return result.Success ? Ok() : BadRequest(result.Error);
    }
}
```

---

## File Structure

```
src/Filtec.Services/
├── BaseServices/
│   ├── BaseService.cs             ← access check + guard pipeline + messages
│   └── SaveGuardService.cs        ← SaveGuardService + SaveGuardServiceWithTags (the chain)
├── ServiceResult.cs               ← shared result type
├── MaterialesService.cs           ← messages only
├── FormulasService.cs             ← messages + price recalc
├── ProductosService.cs
├── SuppliersServices.cs
├── SearchTagsServices.cs
└── Dependency/
    └── ServicesRegistry.cs
```

The chain is `BaseService` → `SaveGuardService` → `SaveGuardServiceWithTags`, each level adding a
constraint, so the two forwarding lines are written once. A parallel pair would have duplicated them, since
C# cannot share a body across two different base classes. `BaseServiceWitTags` was absorbed into the third
level. Tags therefore imply guards — which costs nothing, as all six tagged entities have a uniqueness
rule, and one that did not would declare `SqlCanAddUpdate => ""` and always permit.

---

## Rules

- **No logic in controllers.** If a controller has an `if` statement, the logic belongs in a service.
- **No logic in Blazor components.** Components call service methods and react to `ServiceResult`.
- **Validation lives in the service, once.** Never duplicate a business rule in two places.
- **Guards are one read on the handler, never a `RemoveAsync` override and never composed from other
  handlers.** The service supplies `CanDeleteMessage` / `DuplicateMessage` and derives
  `SaveGuardService`; that is its whole part.
