# Filtec — Mandatory Code Standards

Applies to all code in this repository. Both Claude Code (`CLAUDE.md`) and GitHub Copilot (`.github/copilot-instructions.md`) reference this file.

---

## File Organization and Structure

- **Business Logic Location**: All business logic lives in `Filtec.Services` and `Filtec.Services.Interface` — never in `Filtec.Admin` components or controllers.
- **`IHandler<T>` is a CRUD contract, and nothing else.** Exactly five members: `GetListAsync`, `GetAsync`, `AddAsync`, `UpdateAsync`, `RemoveAsync`. Never add a guard, a validation, or a cross-entity question to it.
- **A save guard is ONE read owned by the handler.** One SQL statement — `SqlCanAddUpdate` / `SqlCanBeDeleted` on `Handler<T>`, `abstract`, `""` = no restriction. The read may cross into tables another handler writes; that is the point. **A handler never injects another handler:** the Suppliers guard reads three link tables in a single statement rather than composing three handlers, which is what previously made the container circular.
- **Both handler guards return `true` = PERMITTED.** Nothing negates at that boundary. Mixing the conventions once inverted material deletion. The one exception is the *service-side* `CanAddUpdateAsync`, which returns `ServiceResult?` — `null` = permitted — so it composes with `DenyCreateAsync`/`DenyEditAsync` and can carry the entity's own message. Its sibling `CanBeDeletedAsync` stays `bool`.
- **The uniqueness key is not always `Name`.** `ISaveGuardHandler<T>.CanAddUpdateAsync(T item)` takes the whole item and Dapper binds by property, so each entity's `SqlCanAddUpdate` names its own columns: `Name` for the six tagged entities, `(EmployeeId, Date)` for Ausencias, the cédula's digits for Empleados.
- **Never override `AddAsync` / `UpdateAsync` on a `BaseService`.** State the rule as `CanAddUpdateAsync` + `DuplicateMessage` and any pre-write step as `BeforeSaveAsync`. As of 2026-07-31 no service overrides either method; an override means two copies of the access-check-then-write pipeline to keep in step. If you need something the hooks don't cover, add a hook.
- **Never validate against `Handler.GetListAsync()`.** A rule is one query. Loading the table to filter it in C# is how name uniqueness once cost ~401 queries to save one of 400 materials.
- **Opting in has exactly two halves, and they must agree.** The per-entity handler interface declares `ISaveGuardHandler<T>`, and the service derives `SaveGuardService` / `SaveGuardServiceWithTags` and supplies only `DuplicateMessage` / `CanDeleteMessage`. A handler that declares the guards while its service stays on plain `BaseService` gets no guard and no compiler error — `SaveGuardDriftTests` is what catches it, so keep it.
- **Never shadow a `BaseItem` member.** `public new string Name` on a derived model silently disables anything in `BaseService<T,H>`, because `item.Name` binds through the `T : BaseItem` constraint and reads the base property while the rest of the app writes the shadow. This cost Presentaciones its uniqueness check for the whole life of the feature.
- **Controller Scope**: `ExportController` handles only HTTP file downloads (`File(bytes, contentType, filename)`). No business logic inside it — delegate entirely to `IExportServices`.
- **Namespaces**: Use file-scoped namespace declarations (`namespace Foo;` not `namespace Foo { }`).
- **Access Modifiers**: Use the most restrictive access modifier possible. Prefer `internal` over `public` for service and handler implementations. Use `private` for all fields.

---

## Naming Conventions

- **PascalCase**: All public members, methods, types, and properties.
- **camelCase**: All private fields and local variables. Prefix private fields with `_` (e.g., `_handlerMock`, `_items`).
- **Interfaces**: Always prefix with `I` (e.g., `IMaterialesService`, `IFormulasHandler`).
- **Async methods**: Always suffix with `Async` (e.g., `GetListAsync`, `AddAsync`). Every handler and service member is async all the way down — the sync bodies that used to sit behind the async surface belonged to `Filtec.Data.Json`, which was deleted on 2026-07-30.
- **`nameof`**: Use `nameof` instead of string literals when referencing member names.

---

## Code Quality and Style

- **Sealed Classes**: Seal classes unless inheritance is explicitly needed. Blazor components are exempt (Blazor requires non-sealed for code-behind).
- **Readonly Fields**: Mark fields `readonly` unless mutation is required after construction.
- **Braces**: Always use braces for control structures, even single-line statements.

  ```csharp
  // ✅
  if (item is null) { return false; }

  // ❌
  if (item is null) return false;
  ```

- **Null Checks**: Use `is null` and `is not null` — never `== null` or `!= null`.

  ```csharp
  // ✅
  if (item is not null) { ... }

  // ❌
  if (item != null) { ... }
  ```

- **Modern C# Features**: Use primary constructors, records, pattern matching, and collection expressions (`[]`) where they improve clarity.

  ```csharp
  // ✅ Primary constructor
  internal class MaterialesService(IMaterialsHandler handler) : BaseService<Material, IMaterialsHandler>(handler) { }

  // ✅ Collection expression
  return !ids.Any() ? [] : handler.GetByIds(ids);
  ```

- **LINQ**: Use LINQ for data manipulation when it improves readability. Prefer method syntax over query syntax.
- **Expression-Bodied Members**: Use for single-line methods, properties, and lambdas.

  ```csharp
  // ✅
  public List<Supplier> GetByIds(List<Guid> ids) => handler.GetByIds(ids);
  ```

- **Constructor Initializers**: When a constructor calls a base constructor, place it on its own line.

  ```csharp
  // ✅
  internal class FormulasService(IFormulasHandler handler, IMaterialesService materialesService)
      : SaveGuardServiceWithTags<Formula, IFormulasHandler>(handler, access), IFormulasService
  ```

- **Generic Type Constraints**: Place each `where` constraint on its own line.

  ```csharp
  // ✅
  public class BaseService<T, H>(H handler)
      where T : BaseItem
      where H : IHandler<T>
  ```

---

## Blazor-Specific Rules

- **No `Task.Run` in components.** Services expose `Async` methods — components `await` them directly in `OnInitializedAsync`.
- **No inline styles.** All styling via CSS classes in `.razor.css` files or `wwwroot/css/app.css`.
- **No one-off tables.** Every list view uses `<BaseTable TItem="T">`.
- **`null` renders as `"—"`, zero renders as a formatted number.** Never treat `0` as null.
- **`RecalculatePrices()` is synchronous.** `FormulaHelper.SetCalculatePrices()` is pure math — never wrap in `Task.Run`.
- **No direct `<Button>` usage.** Use `<ActionButton>` as the base for all buttons. If a button appears in 2+ places, wrap it in a dedicated component in `Components/Buttons/` (`<BtnAgregar>`, `<BtnActualizar>`, `<BtnBorrar>`, `<BtnExportar>`). For one-off buttons use `<ActionButton>` directly. All accept `Size` (default `ButtonSize.Large`); pass `Size="@ButtonSize.Small"` for inline/compact contexts.
- **No direct `<AntDesign.InputNumber>` usage.** Use the custom input components in `Components/Inputs/` instead:
  - `<NumberInput TValue="double">` — decimal/integer numbers (with `Mode` and `DecimalPlaces`)
  - `<CurrencyInput TValue="double">` — monetary amounts (formats as CRC)
  - `<IntegerInput>` — whole numbers only
  - `<BaseInput>` — text fields with built-in validation error collection
  Raw `<AntDesign.InputNumber>` bypasses the project's consistent formatting, validation, and error-reporting patterns.
- **No direct `<Input>` usage.** Use the custom input components in `Components/Inputs/` instead. For read-only display fields (e.g., a computed price), use the appropriate custom input with `Disabled="true"` (e.g., `<CurrencyInput Disabled="true" Value="...">`) so styling and formatting remain consistent.
- **`MaxLength` must match the DB column.** Every `<BaseInput>` and `<TextArea>` must declare a `MaxLength` parameter that matches the `NVARCHAR` length of its corresponding SQL column. `NVARCHAR(255)` → `MaxLength="255"`, `NVARCHAR(3000)` → `MaxLength="3000"`. Omitting `MaxLength` allows the user to type more characters than the DB will accept, causing silent truncation or SQL errors.

---

## SQL Rules

- **No `dbo.` prefix.** All SQL strings use unqualified table names — SQL Server resolves them against
  the default schema, so the prefix adds nothing and every handler stays consistent. The one exception
  is `msdb.dbo.sp_*` in the job scripts, where the system procedures require it.
- **No SQL Server-specific types.** Use `DbConnection` and `DbTransaction` (not `SqlConnection`/`SqlTransaction`).
- **Parameterized queries only.** Never concatenate user input into SQL strings.
- **Table naming**: junction tables follow `EntityA_EntityB` pattern (e.g., `Materials_Suppliers`, `Formulas_Materials`). No singular prefixes.

---

## Test Requirements

- **Test Naming**: `MethodName_Condition_ExpectedResult()`

  ```csharp
  // ✅
  public void CanByDeleted_MaterialUsedInFormula_ReturnsFalse()

  // ❌
  public void TestCanByDeleted_1()
  ```

- **AAA Structure**: Every test must have `// Arrange`, `// Act`, `// Assert` comments.

- **Test Scope**:
  - Unit tests: `Filtec.Services` business logic — mock `IHandler` at the handler boundary; never hit a real DB.
  - Anything that needs a database — `ExportController`, the SQL guard statements, tag filtering — is covered
    by the Playwright suite against `Filtec_QA` (`qa/specs/`), not by xUnit. There is no
    `WebApplicationFactory` test; an earlier version of this rule described one, and it never existed.

- **Focused Assertions**: Assert only what is necessary to verify the expected result. Do not snapshot entire objects.

  ```csharp
  // ✅
  result.SalePrice.Should().Be(1111);

  // ❌
  result.Should().BeEquivalentTo(expectedProduct);
  ```

- **`[DataRow]`**: Use `[DataTestMethod]` + `[DataRow]` to combine cases that test the same logic with different inputs — do not write separate test methods per input value.

  ```csharp
  [DataTestMethod]
  [DataRow(1000, true,  10, 1, 2, 0, 1111, 556)]
  [DataRow(1000, false, 200, 0, 1, 0, 1200, 1200)]
  public void SetCalculatePrices_VariousInputs_CorrectSalePriceAndUnitPrice(...) { }
  ```

- **Mock depth**: Mock all the way to the handler layer (which wraps SQL). Services are tested in isolation — no real DB, no real files.

---

## What NOT to Do

| Don't | Do instead |
|---|---|
| `== null` / `!= null` | `is null` / `is not null` |
| `SqlConnection` / `SqlTransaction` | `DbConnection` / `DbTransaction` |
| Inline `style="..."` in Razor | CSS class in `.razor.css` |
| `Task.Run` in Blazor components | `await service.MethodAsync()` |
| `transaction.Rollback()` inside `ExecuteTransactionAsync` | `throw` to trigger rollback |
| `Parallel.ForEach` for async | `Task.WhenAll` |
| One-off `<Table>` in a page | `<BaseTable TItem="T">` |
| Direct `<Button>` in Razor | `<ActionButton>` (one-off) or `<BtnAgregar>` / `<BtnBorrar>` etc. (reused 2+ places) |
| `<BaseInput>` without `MaxLength` | `MaxLength="255"` (or the exact NVARCHAR length from SQL schema) |
| `SELECT *` without ordering | `SELECT * FROM X ORDER BY Name` |
| String literal for member name | `nameof(Property)` |
| `[ProducesResponseType]` on ExportController | Not needed — returns `File(...)` only |
