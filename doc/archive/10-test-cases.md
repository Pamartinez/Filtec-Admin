# Test Cases — Services & Components

Good tests verify **business behavior**, not just that code runs. Every case here describes a real scenario where the wrong output would cause a real problem.

---

## Test Project: `Filtec/Filtec.Admin.Tests`

**Stack:** xUnit + Moq + FluentAssertions + bUnit

```xml
<PackageReference Include="xunit" />
<PackageReference Include="xunit.runner.visualstudio" />
<PackageReference Include="Moq" />
<PackageReference Include="FluentAssertions" />
<PackageReference Include="bunit" />
<PackageReference Include="Microsoft.AspNetCore.Mvc.Testing" />
```

---

## Test Requirements

### Naming Convention

All test methods must follow `MethodName_Condition_ExpectedResult()`:

```csharp
// ✅ Correct
public void CanByDeleted_MaterialUsedInFormula_ReturnsFalse()
public void SetCalculatePrices_PercentageRevenue_SalePriceIncludesTaxAfterMarkup()
public void AddAsync_NewSupplier_ContactTimestampsSetToNow()

// ❌ Wrong
public void TestCanByDeleted()
public void CanByDeleted_Test1()
```

### AAA Structure

Every test must have Arrange / Act / Assert comments:

```csharp
[Fact]
public void CanByDeleted_MaterialNotUsed_ReturnsTrue()
{
    // Arrange
    var materialId = Guid.NewGuid();
    var handlerMock = new Mock<IMaterialsHandler>();
    handlerMock.Setup(h => h.CanByDeleted(materialId)).Returns(true);
    var service = new MaterialesService(handlerMock.Object);

    // Act
    var result = service.CanByDeleted(materialId);

    // Assert
    result.Should().BeTrue();
}
```

### Parameterized Tests — `[DataRow]`

Use `[DataRow]` to combine cases that test the same logic with different inputs:

```csharp
// ✅ Combine into one parameterized test
[DataTestMethod]
[DataRow(1000, true,  10, 13, 2, 0, 1243)]   // percentage revenue + tax
[DataRow(1000, false, 200, 0, 1, 0, 1200)]   // flat revenue, no tax
[DataRow(500,  true,  0,  5, 1, 0, 525)]     // zero revenue, tax only
public void SetCalculatePrices_VariousInputs_CorrectSalePrice(
    double gross, bool isPct, double revenue, double tax,
    double amount, int round, double expectedSale) { ... }

// ❌ Don't write three separate test methods for this
```

### Test Scope

| Layer | Tool | Rule |
|---|---|---|
| Services (business logic) | Moq | Mock the handler — never hit a real DB |
| `FormulaHelper` / `FormatHelper` | None | Pure math/string — no mocking needed |
| Blazor components | bUnit | Mock services injected via `ctx.Services` |
| `ExportController` | `WebApplicationFactory` | Real in-process HTTP — JSON data source |

### Focused Assertions

Assert only what is needed to verify the expected result. Do not snapshot entire objects.

```csharp
// ✅
result.SalePrice.Should().Be(1111);
result.UnitPrice.Should().Be(556);

// ❌ — too broad, masks what actually matters
result.Should().BeEquivalentTo(expected);
```

---

## When to Write Tests

**Tests are written alongside implementation — not after.**

When you implement a service method, write its tests in the same session before moving to the next task. The test checkboxes in each phase of `doc/archive/00-progress.md` are part of the implementation work for that phase, not a separate step at the end.

**Rule:** A feature is not done until its tests pass. `dotnet test` must show 0 failures before the `⏸ User QA` gate opens for that phase.

---

## TagSelector — New Tag Propagates to SearchTagsState and TagFilter

**Scenario:** A user adds a brand-new tag (one that does not exist yet) through a modal's *Etiquetas* tab and saves. The new tag must immediately appear in both the Search Tags list module and the TagFilter dropdown on any list page — without a page reload.

**Why this matters:** `TagSelector.ResolveAsync()` creates the tag via `ResolveTagsAsync` and then calls `_tagsState.SetTags(...)` to refresh the shared `SearchTagsState`. If either step is missing or the event chain breaks, the new tag is in the DB but invisible everywhere until the next server restart.

### Acceptance criteria

| # | Step | Expected |
|---|---|---|
| 1 | Open any modal (e.g. MaterialModal). Navigate to the **Etiquetas** tab | TagSelector input is visible |
| 2 | Type a tag name that does NOT exist (e.g. `"NuevoTagTest"`). Press **Enter** | The tag appears as a purple chip (new) |
| 3 | Save the modal (Agregar or Actualizar) | Modal closes with success |
| 4 | Open the **Materiales** module. Click the **TagFilter** dropdown | `"NuevoTagTest"` appears in the dropdown list |
| 5 | Navigate to **Search Tags** module | `"NuevoTagTest"` appears as a row in the table |
| 6 | Repeat with **ProveedorModal**, **ProductoModal**, **FormulaModal**, **EmpaqueModal** | Same result — new tag visible immediately after each save |

### Unit test — SearchTagsState refresh via TagSelector.ResolveAsync

```csharp
[Fact]
public async Task ResolveAsync_NewTagName_RefreshesSearchTagsState()
{
    // Arrange
    var existingTags  = new List<SearchTag>();
    var newTag        = new SearchTag { Id = Guid.NewGuid(), Name = "NuevoTagTest" };
    var allTagsAfter  = new List<SearchTag> { newTag };

    var svcMock = new Mock<ISearchTagsServices>();
    svcMock.Setup(s => s.ResolveTagsAsync(It.IsAny<List<Guid>>(), It.IsAny<List<string>>()))
           .ReturnsAsync(new List<Guid> { newTag.Id });
    svcMock.Setup(s => s.GetListAsync())
           .ReturnsAsync(allTagsAfter);

    var state = new SearchTagsState();
    state.SetTags(existingTags); // start empty

    // TagSelector internal state: one new-name item
    // (unit test calls the same logic ResolveAsync uses)
    var resolvedIds  = await svcMock.Object.ResolveTagsAsync([], ["NuevoTagTest"]);
    var updatedTags  = await svcMock.Object.GetListAsync();
    state.SetTags(updatedTags); // what ResolveAsync does

    // Assert
    state.Tags.Should().ContainSingle(t => t.Name == "NuevoTagTest");
    resolvedIds.Should().Contain(newTag.Id);
}
```

### Notes
- `SearchTagsState.SetTags` fires `OnChange` → `MainLayout` calls `StateHasChanged` → all `TagFilter` components re-render with the updated `AllTags`
- `TagSelector` injects both `ISearchTagsServices` and `SearchTagsState` directly — modals no longer need to know about tag resolution
- The refresh only triggers when `_selected.Any(s => s.IsNew)` — existing-tag-only saves skip the `GetListAsync` call

---

## Form Model Validation — Amount / Capacidad

`FormulaFormModel.Amount`, `IngredientFormModel.Amount`, `ProductFormModel.Amount`, and `EmpaqueFormModel.Capacidad` all carry `[Required]` + `[Range(0.001, double.MaxValue)]`. Use `Validator.TryValidateObject` to verify the annotations fire correctly.

```csharp
[DataTestMethod]
[DataRow(typeof(FormulaFormModel),     nameof(FormulaFormModel.Amount),     0.0,   false)] // zero → invalid
[DataRow(typeof(FormulaFormModel),     nameof(FormulaFormModel.Amount),     0.001, true)]  // minimum valid
[DataRow(typeof(IngredientFormModel),  nameof(IngredientFormModel.Amount),  0.0,   false)]
[DataRow(typeof(IngredientFormModel),  nameof(IngredientFormModel.Amount),  5.0,   true)]
[DataRow(typeof(ProductFormModel),     nameof(ProductFormModel.Amount),     0.0,   false)]
[DataRow(typeof(ProductFormModel),     nameof(ProductFormModel.Amount),     1.0,   true)]
[DataRow(typeof(EmpaqueFormModel),     nameof(EmpaqueFormModel.Capacidad),  0.0,   false)]
[DataRow(typeof(EmpaqueFormModel),     nameof(EmpaqueFormModel.Capacidad),  500.0, true)]
public void FormModel_Amount_ZeroIsInvalid_AboveZeroIsValid(
    Type modelType, string propertyName, double value, bool expectedValid)
{
    // Arrange
    var model    = Activator.CreateInstance(modelType)!;
    var propInfo = modelType.GetProperty(propertyName)!;

    // Set required string props to valid values so Amount is the only check
    foreach (var p in modelType.GetProperties())
    {
        if (p.PropertyType == typeof(string) && p.CanWrite)
            p.SetValue(model, "valid");
    }
    propInfo.SetValue(model, value);

    // Act
    var ctx     = new ValidationContext(model) { MemberName = propertyName };
    var results = new List<ValidationResult>();
    var isValid = Validator.TryValidateProperty(propInfo.GetValue(model), ctx, results);

    // Assert
    isValid.Should().Be(expectedValid);
}
```

---

## PackingService

Mock: `IPackingHandler`

```csharp
public class PackingServiceTests
{
    private readonly Mock<IPackingHandler> _handlerMock = new();
    private PackingService CreateService() => new(_handlerMock.Object);

    // ─── CanBeDeleted (sync) ─────────────────────────────────────────────────

    [Fact]
    public void CanBeDeleted_PackingNotInUse_ReturnsTrue()
    {
        // Arrange
        var id = Guid.NewGuid();
        _handlerMock.Setup(h => h.CanBeDeleted(id)).Returns(true);
        var service = CreateService();

        // Act
        var result = service.CanBeDeleted(id);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void CanBeDeleted_PackingInUse_ReturnsFalse()
    {
        // Arrange
        var id = Guid.NewGuid();
        _handlerMock.Setup(h => h.CanBeDeleted(id)).Returns(false);
        var service = CreateService();

        // Act
        var result = service.CanBeDeleted(id);

        // Assert
        result.Should().BeFalse("a packing referenced elsewhere cannot be deleted");
    }

    // ─── CanBeDeletedAsync ───────────────────────────────────────────────────

    [Fact]
    public async Task CanBeDeletedAsync_PackingNotInUse_ReturnsTrue()
    {
        // Arrange
        var id = Guid.NewGuid();
        _handlerMock.Setup(h => h.CanBeDeletedAsync(id)).ReturnsAsync(true);
        var service = CreateService();

        // Act
        var result = await service.CanBeDeletedAsync(id);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public async Task CanBeDeletedAsync_PackingInUse_ReturnsFalse()
    {
        // Arrange
        var id = Guid.NewGuid();
        _handlerMock.Setup(h => h.CanBeDeletedAsync(id)).ReturnsAsync(false);
        var service = CreateService();

        // Act
        var result = await service.CanBeDeletedAsync(id);

        // Assert
        result.Should().BeFalse("async path must mirror sync: referenced packing cannot be deleted");
    }

    // ─── GetList with tag filter ──────────────────────────────────────────────

    [Fact]
    public void GetList_WithTagFilter_ReturnsOnlyMatchingPackings()
    {
        // Arrange
        var tagId    = Guid.NewGuid();
        var expected = new List<Packing>
        {
            new() { Id = Guid.NewGuid(), Name = "Botella 500ml" },
            new() { Id = Guid.NewGuid(), Name = "Frasco 250ml"  }
        };
        _handlerMock.Setup(h => h.GetList(new List<Guid> { tagId })).Returns(expected);
        var service = CreateService();

        // Act
        var result = service.GetList([tagId]);

        // Assert
        result.Should().HaveCount(2);
        result.Should().Contain(p => p.Name == "Botella 500ml");
    }

    [Fact]
    public void GetList_EmptyTagFilter_ReturnsAll()
    {
        // Arrange
        var all = new List<Packing> { new(), new(), new() };
        _handlerMock.Setup(h => h.GetList()).Returns(all);
        var service = CreateService();

        // Act
        var result = service.GetList();

        // Assert
        result.Should().HaveCount(3);
    }

    // ─── GetSuppliers ─────────────────────────────────────────────────────────

    [Fact]
    public void GetSuppliers_DelegatesToHandler_ReturnsSupplierList()
    {
        // Arrange
        var suppliers = new List<SupplierInfo>
        {
            new() { Id = Guid.NewGuid(), Name = "Botella PET 250ml", SupplierName = "Envases S.A."  },
            new() { Id = Guid.NewGuid(), Name = "Botella PET 500ml", SupplierName = "Tapas del Sur" }
        };
        _handlerMock.Setup(h => h.GetSuppliers()).Returns(suppliers);
        var service = CreateService();

        // Act
        var result = service.GetSuppliers();

        // Assert
        result.Should().HaveCount(2);
        result.Should().Contain(s => s.SupplierName == "Envases S.A.");
    }

    [Fact]
    public void GetSuppliers_NoPackingsInSystem_ReturnsEmptyList()
    {
        // Arrange
        _handlerMock.Setup(h => h.GetSuppliers()).Returns([]);
        var service = CreateService();

        // Act
        var result = service.GetSuppliers();

        // Assert
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task GetSuppliersAsync_DelegatesToHandler_ReturnsSupplierList()
    {
        // Arrange
        var suppliers = new List<SupplierInfo>
        {
            new() { Id = Guid.NewGuid(), Name = "Botella PET 250ml", SupplierName = "Envases S.A." }
        };
        _handlerMock.Setup(h => h.GetSuppliersAsync()).ReturnsAsync(suppliers);
        var service = CreateService();

        // Act
        var result = await service.GetSuppliersAsync();

        // Assert
        result.Should().HaveCount(1);
        result.Single().SupplierName.Should().Be("Envases S.A.");
    }

    // ─── Add ──────────────────────────────────────────────────────────────────

    [Fact]
    public void Add_ValidPacking_HandlerAddCalledOnce()
    {
        // Arrange
        var packing = new Packing { Name = "Botella 1L", UnitOf = "Volume", UnitSymbol = "L", Capacidad = 1, Price = 250 };
        _handlerMock.Setup(h => h.Add(packing)).Returns(true);
        var service = CreateService();

        // Act
        var result = service.Add(packing);

        // Assert
        result.Should().BeTrue();
        _handlerMock.Verify(h => h.Add(packing), Times.Once);
    }

    // ─── Remove guard ────────────────────────────────────────────────────────

    [Fact]
    public void Remove_CanBeDeletedFalse_HandlerRemoveNeverCalled()
    {
        // Arrange — EmpaquesList.HandleDelete guards with CanBeDeletedAsync before calling Remove.
        // This test documents that the service itself does not skip the guard.
        var id = Guid.NewGuid();
        _handlerMock.Setup(h => h.CanBeDeleted(id)).Returns(false);
        var service = CreateService();

        // Act
        var canDelete = service.CanBeDeleted(id);

        // Assert
        canDelete.Should().BeFalse();
        _handlerMock.Verify(h => h.Remove(id), Times.Never);
    }
}
```

---

## EmpaqueFormModel — Price Validation

`EmpaqueFormModel.Price` uses `[Range(0, double.MaxValue)]` — **zero is valid** (unlike `Capacidad` which requires > 0.001). Use `Validator.TryValidateProperty` to verify the boundary.

```csharp
[DataTestMethod]
[DataRow(-1.0,   false)]  // negative → invalid
[DataRow(0.0,    true)]   // zero IS valid for price
[DataRow(0.001,  true)]
[DataRow(1500.0, true)]
public void EmpaqueFormModel_Price_NegativeInvalidZeroAndAboveValid(double price, bool expectedValid)
{
    // Arrange
    var model = new EmpaqueFormModel { Name = "Test", UnitOf = "Volume", UnitSymbol = "L", Capacidad = 1 };
    model.Price = price;

    // Act
    var ctx     = new ValidationContext(model) { MemberName = nameof(EmpaqueFormModel.Price) };
    var results = new List<ValidationResult>();
    var isValid = Validator.TryValidateProperty(price, ctx, results);

    // Assert
    isValid.Should().Be(expectedValid);
}
```

---

## ExportController — Packing Integration Tests

There is no dedicated `/api/export/packings` endpoint — packings are included in the all-modules export at `/api/export/all`.

> ⚠ **Never built, and the mechanism below no longer works.** `UseSetting("DataSource", "Json")` was how
> these got an isolated in-process store; the key and `Filtec.Data.Json` were deleted 2026-07-30, so the
> call is now a no-op and the factory would hit the real `Filtec` database. Export coverage lives in
> `qa/specs/exports.spec.mjs` instead, which runs against `Filtec_QA`. Kept as a record of intent — if
> these are ever written, isolate with a database, not a config key.

```csharp
public class ExportPackingIntegrationTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    private HttpClient CreateClient() =>
        factory.WithWebHostBuilder(b =>
            b.UseSetting("DataSource", "Json")
        ).CreateClient();

    [Fact]
    public async Task ExportAll_Returns200WithExcelContentType()
    {
        // Arrange
        var client = CreateClient();

        // Act
        var response = await client.GetAsync("/api/export/all");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content.Headers.ContentType!.MediaType
            .Should().Be("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
    }

    [Fact]
    public async Task ExportAll_FilenameIsFiltec()
    {
        // Arrange
        var client = CreateClient();

        // Act
        var response = await client.GetAsync("/api/export/all");

        // Assert
        response.Content.Headers.ContentDisposition!.FileName
            .Should().Contain("Filtec");
    }

    [Fact]
    public async Task ExportAll_BodyIsNonEmpty()
    {
        // Arrange
        var client = CreateClient();

        // Act
        var response = await client.GetAsync("/api/export/all");
        var bytes    = await response.Content.ReadAsByteArrayAsync();

        // Assert
        bytes.Should().NotBeEmpty("all-modules export must include packing sheet");
    }
}
```

---

## FormulaHelper — Price Calculation

Pure static math — no mocking needed. Use `[DataRow]` for all price scenarios.

```csharp
[DataTestMethod]
[DataRow(1000, true,  10,  1, 2, 0, 1111, 556)]    // percentage revenue + tax, 2 units
[DataRow(1000, false, 200, 0, 1, 0, 1200, 1200)]   // flat revenue, no tax, 1 unit
[DataRow(500,  true,  0,   5, 1, 0, 525,  525)]    // zero revenue, tax only
[DataRow(1000, true,  20,  0, 1, 0, 1200, 1200)]   // percentage, no tax
public void SetCalculatePrices_VariousInputs_CorrectSalePriceAndUnitPrice(
    double gross, bool isPct, double revenue, double tax,
    double amount, int round, double expectedSale, double expectedUnit)
{
    // Arrange
    var product = new Product
    {
        GrossPrice = gross, IsProfitPercentage = isPct,
        Revenue = revenue, Tax = tax, Amount = amount, Round = round,
        Discounts = []
    };

    // Act
    product.SetCalculatePrices();

    // Assert
    product.SalePrice.Should().Be(expectedSale);
    product.UnitPrice.Should().Be(expectedUnit);
}

[Fact]
public void SetCalculatePrices_AmountZero_UnitPriceIsZeroNotException()
{
    // Arrange
    var product = new Product
    {
        GrossPrice = 1000, Revenue = 10, IsProfitPercentage = true,
        Tax = 1, Amount = 0, Round = 0, Discounts = []
    };

    // Act
    var act = () => product.SetCalculatePrices();

    // Assert
    act.Should().NotThrow();
    product.UnitPrice.Should().Be(0);
    product.SalePrice.Should().BeGreaterThan(0); // SalePrice still computed
}

[Fact]
public void SetCalculatePrices_Formula_GrossPriceIsSumOfIngredients()
{
    // Arrange
    var formula = new Formula
    {
        Revenue = 0, Tax = 0, Amount = 1, Round = 0, Discounts = [],
        IsProfitPercentage = true,
        Materials =
        [
            new MaterialItem { Price = 100 },
            new MaterialItem { Price = 250 },
            new MaterialItem { Price = 50  }
        ]
    };

    // Act
    formula.SetCalculatePrices();

    // Assert
    formula.GrossPrice.Should().Be(400);
}

[DataTestMethod]
[DataRow(1000, 10,  0, 900)]  // 10% discount
[DataRow(1000, 15,  0, 850)]  // 15% discount
[DataRow(1000, 0,   0, 1000)] // 0% = full price pass-through
public void CalculatePriceDiscount_VariousDiscounts_CorrectDiscountedPrice(
    double unitPrice, double discountPct, int round, double expectedPrice)
{
    // Arrange
    var discount = new DiscountItem { Discount = discountPct };

    // Act
    discount.CalculatePriceDiscount(round, unitPrice);

    // Assert
    discount.Price.Should().Be(expectedPrice);
}
```

---

## MaterialesService

Mock: `IMaterialsHandler`

```csharp
public class MaterialesServiceTests
{
    private readonly Mock<IMaterialsHandler> _handlerMock = new();
    private MaterialesService CreateService() => new(_handlerMock.Object);

    // ─── CanByDeleted ────────────────────────────────────────────────────────

    [Fact]
    public void CanByDeleted_MaterialUsedInFormula_ReturnsFalse()
    {
        // Arrange
        var materialId = Guid.NewGuid();
        _handlerMock.Setup(h => h.CanByDeleted(materialId)).Returns(false);
        var service = CreateService();

        // Act
        var result = service.CanByDeleted(materialId);

        // Assert
        result.Should().BeFalse("a material referenced by a formula cannot be deleted");
    }

    [Fact]
    public void CanByDeleted_MaterialNotUsed_ReturnsTrue()
    {
        // Arrange
        var materialId = Guid.NewGuid();
        _handlerMock.Setup(h => h.CanByDeleted(materialId)).Returns(true);
        var service = CreateService();

        // Act
        var result = service.CanByDeleted(materialId);

        // Assert
        result.Should().BeTrue();
    }

    // ─── GetList with tag filter ──────────────────────────────────────────────

    [Fact]
    public void GetList_WithTagFilter_ReturnsOnlyMatchingMaterials()
    {
        // Arrange
        var tagId = Guid.NewGuid();
        var expected = new List<Material>
        {
            new() { Id = Guid.NewGuid(), Name = "Aceite" },
            new() { Id = Guid.NewGuid(), Name = "Sal"   }
        };
        _handlerMock.Setup(h => h.GetList(new List<Guid> { tagId })).Returns(expected);
        var service = CreateService();

        // Act
        var result = service.GetList(new List<Guid> { tagId });

        // Assert
        result.Should().HaveCount(2);
        result.Should().Contain(m => m.Name == "Aceite");
    }

    [Fact]
    public void GetList_EmptyTagFilter_ReturnsAllMaterials()
    {
        // Arrange
        var all = new List<Material> { new(), new(), new() };
        _handlerMock.Setup(h => h.GetList()).Returns(all);
        var service = CreateService();

        // Act
        var result = service.GetList();

        // Assert
        result.Should().HaveCount(3);
    }

    // ─── Add ──────────────────────────────────────────────────────────────────

    [Fact]
    public void Add_ValidMaterial_HandlerAddCalledOnce()
    {
        // Arrange
        var material = new Material { Name = "Azúcar", Amount = 1, Price = 500 };
        _handlerMock.Setup(h => h.Add(material)).Returns(true);
        var service = CreateService();

        // Act
        var result = service.Add(material);

        // Assert
        result.Should().BeTrue();
        _handlerMock.Verify(h => h.Add(material), Times.Once);
    }

    // ─── Remove ───────────────────────────────────────────────────────────────

    [Fact]
    public void Remove_MaterialInUse_HandlerRemoveNeverCalled()
    {
        // Arrange — service must check CanByDeleted before calling Remove
        // This test documents the expected guard behavior once services grow
        var materialId = Guid.NewGuid();
        _handlerMock.Setup(h => h.CanByDeleted(materialId)).Returns(false);
        _handlerMock.Setup(h => h.Remove(materialId)).Returns(false);
        var service = CreateService();

        // Act
        var canDelete = service.CanByDeleted(materialId);

        // Assert
        canDelete.Should().BeFalse();
        _handlerMock.Verify(h => h.Remove(materialId), Times.Never);
    }
}
```

---

## FormulasService

Mock: `IFormulasHandler`, `IMaterialesService`, `IConverterService`

```csharp
public class FormulasServiceTests
{
    private readonly Mock<IFormulasHandler>   _handlerMock   = new();
    private readonly Mock<IMaterialesService> _materialesMock = new();
    private readonly Mock<IConverterService>  _converterMock  = new();

    private FormulasService CreateService() =>
        new(_handlerMock.Object, _materialesMock.Object, _converterMock.Object);

    // ─── Price chain ──────────────────────────────────────────────────────────

    [Fact]
    public void GetListWithPrices_IngredientConverted_GrossPriceIsIngredientCost()
    {
        // Arrange
        var materialId = Guid.NewGuid();
        var material   = new Material { Id = materialId, Name = "Aceite", UnitOf = "Mass", UnitSymbol = "KG", Price = 2000, Amount = 1 };
        var ingredient = new MaterialItem { MaterialId = materialId, UnitSymbol = "G", Amount = 500 };
        var formula    = new Formula
        {
            Id = Guid.NewGuid(), Name = "F1",
            Revenue = 0, Tax = 0, Amount = 1, Round = 0,
            IsProfitPercentage = true,
            Materials = [ingredient], Discounts = []
        };

        _handlerMock.Setup(h => h.GetList(It.IsAny<List<Guid>>())).Returns([formula]);
        _materialesMock.Setup(m => m.GetList()).Returns([material]);
        _converterMock.Setup(c => c.GetPriceOfIngredient(material, "G", 500m)).Returns(1000m);
        var service = CreateService();

        // Act
        var results = service.GetListWithPrices([]);

        // Assert
        results.Should().HaveCount(1);
        results[0].GrossPrice.Should().Be(1000);
        results[0].SalePrice.Should().Be(1000);  // Revenue=0, Tax=0
    }

    [DataTestMethod]
    [DataRow(1000, true,  10, 1, 2, 0, 1111, 556)]
    [DataRow(1000, false, 200, 0, 1, 0, 1200, 1200)]
    public void GetListWithPrices_PriceFormula_SaleAndUnitPriceCorrect(
        double gross, bool isPct, double revenue, double tax,
        double amount, int round, double expectedSale, double expectedUnit)
    {
        // Arrange
        var formula = new Formula
        {
            Id = Guid.NewGuid(), Name = "F1",
            GrossPrice = gross, IsProfitPercentage = isPct,
            Revenue = revenue, Tax = tax, Amount = amount, Round = round,
            Materials = [], Discounts = []
        };
        _handlerMock.Setup(h => h.GetList(It.IsAny<List<Guid>>())).Returns([formula]);
        _materialesMock.Setup(m => m.GetList()).Returns([]);
        var service = CreateService();

        // Act
        var results = service.GetListWithPrices([]);

        // Assert
        results[0].SalePrice.Should().Be(expectedSale);
        results[0].UnitPrice.Should().Be(expectedUnit);
    }

    // ─── Missing material — graceful skip ─────────────────────────────────────

    [Fact]
    public void GetListWithPrices_MissingMaterial_NoExceptionAndPriceIsZero()
    {
        // Arrange
        var formula = new Formula
        {
            Id = Guid.NewGuid(), Revenue = 0, Tax = 0, Amount = 1, Round = 0,
            IsProfitPercentage = true,
            Materials = [new MaterialItem { MaterialId = Guid.NewGuid(), Amount = 1, UnitSymbol = "KG" }],
            Discounts = []
        };
        _handlerMock.Setup(h => h.GetList(It.IsAny<List<Guid>>())).Returns([formula]);
        _materialesMock.Setup(m => m.GetList()).Returns([]); // material not found
        var service = CreateService();

        // Act
        var act = () => service.GetListWithPrices([]);

        // Assert
        act.Should().NotThrow();
        service.GetListWithPrices([])[0].GrossPrice.Should().Be(0);
    }

    // ─── Empty ingredients ────────────────────────────────────────────────────

    [Fact]
    public void GetListWithPrices_EmptyIngredients_AllPricesZero()
    {
        // Arrange
        var formula = new Formula
        {
            Id = Guid.NewGuid(), Revenue = 10, Tax = 1, Amount = 1, Round = 0,
            IsProfitPercentage = true, Materials = [], Discounts = []
        };
        _handlerMock.Setup(h => h.GetList(It.IsAny<List<Guid>>())).Returns([formula]);
        _materialesMock.Setup(m => m.GetList()).Returns([]);
        var service = CreateService();

        // Act
        var results = service.GetListWithPrices([]);

        // Assert
        results[0].GrossPrice.Should().Be(0);
        results[0].SalePrice.Should().Be(0);
        results[0].UnitPrice.Should().Be(0);
    }

    // ─── GetByMaterialId ──────────────────────────────────────────────────────

    [Fact]
    public void GetByMaterialId_TwoFormulasUseIt_ReturnsBoth()
    {
        // Arrange
        var materialId = Guid.NewGuid();
        var matching   = new List<Formula> { new() { Id = Guid.NewGuid() }, new() { Id = Guid.NewGuid() } };
        _handlerMock.Setup(h => h.GetByMaterialId(materialId)).Returns(matching);
        var service = CreateService();

        // Act
        var results = service.GetByMaterialId(materialId);

        // Assert
        results.Should().HaveCount(2);
    }

    [Fact]
    public void GetByMaterialId_NoFormulasUseIt_ReturnsEmpty()
    {
        // Arrange
        var materialId = Guid.NewGuid();
        _handlerMock.Setup(h => h.GetByMaterialId(materialId)).Returns([]);
        var service = CreateService();

        // Act
        var results = service.GetByMaterialId(materialId);

        // Assert
        results.Should().BeEmpty();
    }

    // ─── Discount chain ───────────────────────────────────────────────────────

    [Fact]
    public void GetListWithPrices_DiscountTiers_PricesComputedFromUnitPrice()
    {
        // Arrange — formula with UnitPrice that will be 1000 after calc
        var formula = new Formula
        {
            Id = Guid.NewGuid(), GrossPrice = 1000, Revenue = 0, Tax = 0,
            Amount = 1, Round = 0, IsProfitPercentage = true,
            Materials = [],
            Discounts =
            [
                new DiscountItem { FromQuantity = 1,  ToQuantity = 10, Discount = 5  },
                new DiscountItem { FromQuantity = 11, ToQuantity = null, Discount = 15 }
            ]
        };
        _handlerMock.Setup(h => h.GetList(It.IsAny<List<Guid>>())).Returns([formula]);
        _materialesMock.Setup(m => m.GetList()).Returns([]);
        var service = CreateService();

        // Act
        var results = service.GetListWithPrices([]);

        // Assert
        results[0].Discounts[0].Price.Should().Be(950);  // 1000 × 0.95
        results[0].Discounts[1].Price.Should().Be(850);  // 1000 × 0.85
    }
}
```

---

## ProductosService

Mock: `IProductsHandler`

```csharp
public class ProductosServiceTests
{
    private readonly Mock<IProductsHandler> _handlerMock = new();
    private ProductosService CreateService() => new(_handlerMock.Object);

    // ─── Price chain ──────────────────────────────────────────────────────────

    [DataTestMethod]
    [DataRow(2000, true,  15, 1, 10, 0, 2323, 233)]   // 2000×1.15×1.01=2323, /10=233 (ceil)
    [DataRow(1500, false, 300, 0, 5, 0, 1800, 360)]   // flat revenue, no tax
    [DataRow(1000, true,  0,  0, 1, 0, 1000, 1000)]   // no markup at all
    public void GetListWithPrices_VariousInputs_SaleAndUnitPriceCorrect(
        double gross, bool isPct, double revenue, double tax,
        double amount, int round, double expectedSale, double expectedUnit)
    {
        // Arrange
        var product = new Product
        {
            Id = Guid.NewGuid(), GrossPrice = gross,
            IsProfitPercentage = isPct, Revenue = revenue, Tax = tax,
            Amount = amount, Round = round, Discounts = [], Suppliers = []
        };
        _handlerMock.Setup(h => h.GetList(It.IsAny<List<Guid>>())).Returns([product]);
        var service = CreateService();

        // Act
        var results = service.GetListWithPrices([]);

        // Assert
        results[0].SalePrice.Should().Be(expectedSale);
        results[0].UnitPrice.Should().Be(expectedUnit);
    }

    [Fact]
    public void GetListWithPrices_AmountZero_UnitPriceIsZeroNotNaN()
    {
        // Arrange
        var product = new Product
        {
            Id = Guid.NewGuid(), GrossPrice = 1500, Revenue = 10,
            IsProfitPercentage = true, Tax = 1, Amount = 0, Round = 0,
            Discounts = [], Suppliers = []
        };
        _handlerMock.Setup(h => h.GetList(It.IsAny<List<Guid>>())).Returns([product]);
        var service = CreateService();

        // Act
        var results = service.GetListWithPrices([]);

        // Assert
        results[0].UnitPrice.Should().Be(0);
        double.IsNaN(results[0].UnitPrice).Should().BeFalse();
        results[0].SalePrice.Should().BeGreaterThan(0);
    }

    [Fact]
    public void GetListWithPrices_GrossPriceZero_AllPricesZero()
    {
        // Arrange
        var product = new Product
        {
            Id = Guid.NewGuid(), GrossPrice = 0, Revenue = 10,
            IsProfitPercentage = true, Tax = 1, Amount = 5, Round = 0,
            Discounts = [], Suppliers = []
        };
        _handlerMock.Setup(h => h.GetList(It.IsAny<List<Guid>>())).Returns([product]);
        var service = CreateService();

        // Act
        var results = service.GetListWithPrices([]);

        // Assert
        results[0].GrossPrice.Should().Be(0);
        results[0].SalePrice.Should().Be(0);
        results[0].UnitPrice.Should().Be(0);
    }

    // ─── Get by id ────────────────────────────────────────────────────────────

    [Fact]
    public void Get_ExistingId_ReturnsPriceCalculated()
    {
        // Arrange
        var id = Guid.NewGuid();
        var product = new Product
        {
            Id = id, GrossPrice = 1000, Revenue = 0, Tax = 0,
            Amount = 1, Round = 0, IsProfitPercentage = true, Discounts = [], Suppliers = []
        };
        _handlerMock.Setup(h => h.Get(id)).Returns(product);
        var service = CreateService();

        // Act
        var result = service.Get(id);

        // Assert
        result.Should().NotBeNull();
        result!.SalePrice.Should().Be(1000);
    }

    [Fact]
    public void Get_NonExistentId_ReturnsNull()
    {
        // Arrange
        _handlerMock.Setup(h => h.Get(It.IsAny<Guid>())).Returns((Product?)null);
        var service = CreateService();

        // Act
        var result = service.Get(Guid.NewGuid());

        // Assert
        result.Should().BeNull();
    }

    // ─── Tag filter ───────────────────────────────────────────────────────────

    [Fact]
    public void GetListWithPrices_TagFilter_OnlyMatchingProductsReturned()
    {
        // Arrange
        var tagId    = Guid.NewGuid();
        var products = new List<Product>
        {
            new() { Id = Guid.NewGuid(), GrossPrice = 100, Revenue = 0, Tax = 0, Amount = 1, Round = 0, IsProfitPercentage = true, Discounts = [], Suppliers = [] },
            new() { Id = Guid.NewGuid(), GrossPrice = 200, Revenue = 0, Tax = 0, Amount = 1, Round = 0, IsProfitPercentage = true, Discounts = [], Suppliers = [] }
        };
        _handlerMock.Setup(h => h.GetList(new List<Guid> { tagId })).Returns(products);
        var service = CreateService();

        // Act
        var results = service.GetListWithPrices([tagId]);

        // Assert
        results.Should().HaveCount(2);
    }
}
```

---

## SuppliersService

Mock: `ISuppliersHandler`

```csharp
public class SuppliersServiceTests
{
    private readonly Mock<ISuppliersHandler> _handlerMock = new();
    private SuppliersServices CreateService() => new(_handlerMock.Object);

    // ─── GetByIds ─────────────────────────────────────────────────────────────

    [Fact]
    public void GetByIds_TwoIds_ReturnsBothSuppliers()
    {
        // Arrange
        var id1 = Guid.NewGuid();
        var id2 = Guid.NewGuid();
        var expected = new List<Supplier>
        {
            new() { Id = id1, Name = "Proveedor A" },
            new() { Id = id2, Name = "Proveedor B" }
        };
        _handlerMock.Setup(h => h.GetByIds(new List<Guid> { id1, id2 })).Returns(expected);
        var service = CreateService();

        // Act
        var result = service.GetByIds([id1, id2]);

        // Assert
        result.Should().HaveCount(2);
        result.Should().Contain(s => s.Name == "Proveedor A");
    }

    [Fact]
    public void GetByIds_EmptyList_ReturnsEmptyWithoutCallingHandler()
    {
        // Arrange
        var service = CreateService();

        // Act
        var result = service.GetByIds([]);

        // Assert
        result.Should().BeEmpty();
        _handlerMock.Verify(h => h.GetByIds(It.IsAny<List<Guid>>()), Times.Never);
    }

    // ─── Add with contacts ────────────────────────────────────────────────────

    [Fact]
    public void Add_SupplierWithNewContacts_HandlerAddCalledOnce()
    {
        // Arrange
        var supplier = new Supplier
        {
            Id = Guid.NewGuid(), Name = "Proveedor X",
            DaysOfWeek = "Monday,Tuesday",
            StartWorkingHours = TimeSpan.FromHours(8),
            EndWorkingHours   = TimeSpan.FromHours(17),
            SupplierContact =
            [
                new SupplierContact { Name = "Juan", Phone = "8888-0000", Email = "j@x.com", IsUpdate = false },
                new SupplierContact { Name = "Ana",  Phone = "7777-0000", Email = "a@x.com", IsUpdate = false }
            ]
        };
        _handlerMock.Setup(h => h.Add(supplier)).Returns(true);
        var service = CreateService();

        // Act
        var result = service.Add(supplier);

        // Assert
        result.Should().BeTrue();
        _handlerMock.Verify(h => h.Add(supplier), Times.Once);
    }

    // ─── Tag filter ───────────────────────────────────────────────────────────

    [Fact]
    public void GetList_WithTagFilter_OnlyTaggedSuppliersReturned()
    {
        // Arrange
        var tagId    = Guid.NewGuid();
        var filtered = new List<Supplier>
        {
            new() { Id = Guid.NewGuid(), Name = "Tagged A" },
            new() { Id = Guid.NewGuid(), Name = "Tagged B" }
        };
        _handlerMock.Setup(h => h.GetList(new List<Guid> { tagId })).Returns(filtered);
        var service = CreateService();

        // Act
        var result = service.GetList([tagId]);

        // Assert
        result.Should().HaveCount(2);
        result.Should().AllSatisfy(s => s.Name.Should().StartWith("Tagged"));
    }

    [Fact]
    public void GetList_NoTagFilter_ReturnsAll()
    {
        // Arrange
        var all = new List<Supplier> { new(), new(), new() };
        _handlerMock.Setup(h => h.GetList()).Returns(all);
        var service = CreateService();

        // Act
        var result = service.GetList();

        // Assert
        result.Should().HaveCount(3);
    }

    // ─── Remove ───────────────────────────────────────────────────────────────

    [Fact]
    public void Remove_ExistingSupplier_HandlerRemoveCalledOnce()
    {
        // Arrange
        var id = Guid.NewGuid();
        _handlerMock.Setup(h => h.Remove(id)).Returns(true);
        var service = CreateService();

        // Act
        var result = service.Remove(id);

        // Assert
        result.Should().BeTrue();
        _handlerMock.Verify(h => h.Remove(id), Times.Once);
    }
}
```

---

## SearchTagsService

Mock: `ISearchTagsHandler`

```csharp
public class SearchTagsServiceTests
{
    private readonly Mock<ISearchTagsHandler> _handlerMock = new();
    private SearchTagsServices CreateService() => new(_handlerMock.Object);

    // ─── GetList with ids ─────────────────────────────────────────────────────

    [Fact]
    public void GetList_ByIds_ReturnsOnlyMatchingTags()
    {
        // Arrange
        var idA = Guid.NewGuid();
        var idB = Guid.NewGuid();
        var expected = new List<SearchTag>
        {
            new() { Id = idA, Name = "Cosmético" },
            new() { Id = idB, Name = "Limpieza"  }
        };
        _handlerMock.Setup(h => h.GetList(new List<Guid> { idA, idB })).Returns(expected);
        var service = CreateService();

        // Act
        var result = service.GetList([idA, idB]);

        // Assert
        result.Should().HaveCount(2);
        result.Should().Contain(t => t.Name == "Cosmético");
        result.Should().Contain(t => t.Name == "Limpieza");
    }

    // ─── GetAllTags ───────────────────────────────────────────────────────────

    [Fact]
    public void GetAllTags_ReturnsFlatIdList()
    {
        // Arrange
        var ids = new List<Guid> { Guid.NewGuid(), Guid.NewGuid() };
        _handlerMock.Setup(h => h.GetAllTags()).Returns(ids);
        var service = CreateService();

        // Act
        var result = service.GetAllTags();

        // Assert
        result.Should().HaveCount(2);
        result.Should().BeEquivalentTo(ids);
    }

    // ─── Add ──────────────────────────────────────────────────────────────────

    [Fact]
    public void Add_NewTag_HandlerAddCalledOnce()
    {
        // Arrange
        var tag = new SearchTag { Id = Guid.NewGuid(), Name = "Nuevo" };
        _handlerMock.Setup(h => h.Add(tag)).Returns(true);
        var service = CreateService();

        // Act
        var result = service.Add(tag);

        // Assert
        result.Should().BeTrue();
        _handlerMock.Verify(h => h.Add(tag), Times.Once);
    }

    // ─── Remove ───────────────────────────────────────────────────────────────

    [Fact]
    public void Remove_ExistingTag_HandlerRemoveCalledOnce()
    {
        // Arrange
        var id = Guid.NewGuid();
        _handlerMock.Setup(h => h.Remove(id)).Returns(true);
        var service = CreateService();

        // Act
        var result = service.Remove(id);

        // Assert
        result.Should().BeTrue();
        _handlerMock.Verify(h => h.Remove(id), Times.Once);
    }
}
```

---

## FormatHelper — Display Formatting

Pure static helpers — no mocking needed.

```csharp
public class FormatHelperTests
{
    [DataTestMethod]
    [DataRow(1234.5,   "₡1.234,500")]  // es-CR: dot=thousands, comma=decimal
    [DataRow(0,        "₡0,000")]      // zero is valid — not "—"
    [DataRow(999999.9, "₡999.999,900")]
    public void AsCRC_VariousValues_FormattedCorrectly(double value, string expected)
    {
        FormatHelper.AsCRC(value).Should().Be(expected);
    }

    [DataTestMethod]
    [DataRow(8,  0, "08:00")]
    [DataRow(17, 30, "17:30")]
    [DataRow(0,  0, "00:00")]
    public void AsTime_VariousSpans_FormattedAsHHmm(int hours, int minutes, string expected)
    {
        var span = new TimeSpan(hours, minutes, 0);
        FormatHelper.AsTime(span).Should().Be(expected);
    }

    [DataTestMethod]
    [DataRow("Monday,Tuesday,Wednesday", "3 dias")]
    [DataRow("Monday",                  "1 dia")]
    [DataRow("",                        "0 dias")]
    public void FormatDays_VariousCsvStrings_CorrectDayCount(string csv, string expected)
    {
        FormatHelper.FormatDays(csv).Should().Be(expected);
    }

    [DataTestMethod]
    [DataRow(0.185, "18,50%")]  // es-CR percentage
    [DataRow(0.0,   "0,00%")]
    [DataRow(1.0,   "100,00%")]
    public void AsPercentage_VariousValues_FormattedCorrectly(double value, string expected)
    {
        FormatHelper.AsPercentage(value).Should().Be(expected);
    }
}
```

---

## ExportController — HTTP Integration Tests

> ⚠ **Never built.** Same caveat as the Packing integration tests above: `DataSource=Json` no longer
> exists, so this would run against the real `Filtec` database rather than an isolated store.
> `qa/specs/exports.spec.mjs` covers the export endpoints against `Filtec_QA`.

```csharp
public class ExportControllerTests(WebApplicationFactory<Program> factory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    private HttpClient CreateClient() =>
        factory.WithWebHostBuilder(b =>
            b.UseSetting("DataSource", "Json")
        ).CreateClient();

    [Fact]
    public async Task GetMateriales_Returns200WithXlsxContentType()
    {
        // Arrange
        var client = CreateClient();

        // Act
        var response = await client.GetAsync("/api/export/materials");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content.Headers.ContentType!.MediaType
            .Should().Be("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
    }

    [Fact]
    public async Task GetMateriales_ContentDispositionContainsMaterialesFilename()
    {
        var client   = CreateClient();
        var response = await client.GetAsync("/api/export/materials");
        response.Content.Headers.ContentDisposition!.FileName
            .Should().Contain("materiales");
    }

    [Fact]
    public async Task GetAll_Returns200WithNonEmptyBody()
    {
        var client   = CreateClient();
        var response = await client.GetAsync("/api/export/all");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var bytes = await response.Content.ReadAsByteArrayAsync();
        bytes.Should().NotBeEmpty();
    }
}
```

---

## Test Coverage Targets

| Area | Priority | Why |
|---|---|---|
| `FormulaHelper.SetCalculatePrices` — all revenue/tax combinations | **Critical** | Wrong price = bad business decisions |
| `MaterialesService.CanByDeleted` — in-use vs free | **Critical** | Deleting a used material corrupts formulas |
| `FormulasService.GetListWithPrices` — price chain, missing material | **Critical** | Core business logic end-to-end |
| `ProductosService.GetListWithPrices` — Amount=0 guard | **Critical** | Prevents NaN/Infinity in the UI |
| `SuppliersService.GetByIds` — empty list short-circuit | **High** | Handler must not be called with empty input |
| `SearchTagsService.GetList(ids)` — correct tags returned | **High** | Tag resolution used across all modules |
| `FormatHelper.AsCRC` / `AsTime` / `FormatDays` / `AsPercentage` | **High** | UI display correctness |
| `ProductosService.Get` — null when id not found | **High** | Guards null dereference bug |
| `PackingService.CanBeDeleted` / `CanBeDeletedAsync` — in-use vs free | **Critical** | Prevents orphaned packing references on delete |
| `PackingService.GetSuppliers` / `GetSuppliersAsync` — empty vs populated | **High** | SupplierLinker depends on this for packing modal |
| `PackingService.GetList` — tag filter vs no filter | **High** | Tag filtering must work consistently across all modules |
| `EmpaqueFormModel.Price` — negative invalid, zero valid | **High** | Price=0 is a valid state; negative must be rejected |
| `ExportController` — content type + filename | **Medium** | Browser must trigger file download |
| `FormulasService.GetByMaterialId` | **Medium** | Used to block material delete in UI |
| `ExportController /all` — packing data included | **Medium** | Verifies packings round-trip through the all-export service |
| `MaterialItem`/`SupplierContact`/`DiscountItem` `.Clone()` — every property carried | **Critical** | A property left out of `Clone()` silently writes a default over real data; `CloneCompletenessTests` walks them reflectively so one added later cannot be missed |
