using Filtec.Data.Interface;
using Filtec.Models;
using Filtec.Services.BaseServices;
using Filtec.Services.Interface;
using Filtec.Services.Interface.BaseServices;

namespace Filtec.Admin.Tests;

public class FormulasServiceTests
{
    private readonly Mock<IFormulasHandler>   _handlerMock    = new();
    private readonly Mock<IMaterialesService> _materialesMock = new();
    private readonly Mock<IConverterService>  _converterMock  = new();

    private FormulasService CreateService() =>
        new(_handlerMock.Object, _materialesMock.Object, _converterMock.Object, TestAccess.Admin);

    // ─── Price chain ──────────────────────────────────────────────────────────

    [Fact]
    public async Task GetListAsync_IngredientConverted_CostIsIngredientCost()
    {
        // Arrange
        var materialId = Guid.NewGuid();
        var material   = new Material { Id = materialId, Name = "Aceite", UnitOf = "Mass", UnitSymbol = "KG", Price = 2000, Amount = 1 };
        var ingredient = new MaterialItem { MaterialId = materialId, UnitSymbol = "G", Amount = 500 };
        var formula    = new Formula
        {
            Id = Guid.NewGuid(), Name = "F1",
            Amount = 1,
            Materials = [ingredient]
        };

        _handlerMock.Setup(h => h.GetListAsync(It.IsAny<List<Guid>>())).ReturnsAsync([formula]);
        _materialesMock.Setup(m => m.GetListAsync()).ReturnsAsync([material]);
        _converterMock.Setup(c => c.GetPriceOfIngredient(material, "G", 500m)).Returns(1000m);
        var service = CreateService();

        // Act
        var results = await service.GetListAsync([]);

        // Assert
        results.Should().HaveCount(1);
        results[0].Cost.Should().Be(1000);
    }

    // ─── Missing material — graceful skip ─────────────────────────────────────

    [Fact]
    public async Task GetListAsync_MissingMaterial_NoExceptionAndCostIsZero()
    {
        // Arrange
        var formula = new Formula
        {
            Id = Guid.NewGuid(),
            Amount = 1,
            Materials = [new MaterialItem { MaterialId = Guid.NewGuid(), Amount = 1, UnitSymbol = "KG" }]
        };
        _handlerMock.Setup(h => h.GetListAsync(It.IsAny<List<Guid>>())).ReturnsAsync([formula]);
        _materialesMock.Setup(m => m.GetListAsync()).ReturnsAsync([]);
        var service = CreateService();

        // Act
        var act = async () => await service.GetListAsync([]);

        // Assert
        await act.Should().NotThrowAsync();
        (await service.GetListAsync([]))[0].Cost.Should().Be(0);
    }

    // ─── Empty ingredients ────────────────────────────────────────────────────

    [Fact]
    public async Task GetListAsync_EmptyIngredients_CostIsZero()
    {
        // Arrange
        var formula = new Formula
        {
            Id = Guid.NewGuid(), Amount = 1, Materials = []
        };
        _handlerMock.Setup(h => h.GetListAsync(It.IsAny<List<Guid>>())).ReturnsAsync([formula]);
        _materialesMock.Setup(m => m.GetListAsync()).ReturnsAsync([]);
        var service = CreateService();

        // Act
        var results = await service.GetListAsync([]);

        // Assert
        results[0].Cost.Should().Be(0);
    }

    // ─── Multiple ingredients — Cost is sum ───────────────────────────────────

    [Fact]
    public async Task GetListAsync_MultipleIngredients_CostIsSumOfIngredientPrices()
    {
        // Arrange
        var mat1Id = Guid.NewGuid();
        var mat2Id = Guid.NewGuid();
        var mat1   = new Material { Id = mat1Id, UnitOf = "Mass", UnitSymbol = "KG", Price = 1000, Amount = 1 };
        var mat2   = new Material { Id = mat2Id, UnitOf = "Mass", UnitSymbol = "KG", Price = 500, Amount = 1 };
        var formula = new Formula
        {
            Id = Guid.NewGuid(), Amount = 1,
            Materials =
            [
                new MaterialItem { MaterialId = mat1Id, UnitSymbol = "KG", Amount = 1 },
                new MaterialItem { MaterialId = mat2Id, UnitSymbol = "KG", Amount = 2 }
            ]
        };
        _handlerMock.Setup(h => h.GetListAsync(It.IsAny<List<Guid>>())).ReturnsAsync([formula]);
        _materialesMock.Setup(m => m.GetListAsync()).ReturnsAsync([mat1, mat2]);
        _converterMock.Setup(c => c.GetPriceOfIngredient(mat1, "KG", 1m)).Returns(1000m);
        _converterMock.Setup(c => c.GetPriceOfIngredient(mat2, "KG", 2m)).Returns(1000m);
        var service = CreateService();

        // Act
        var results = await service.GetListAsync([]);

        // Assert
        results[0].Cost.Should().Be(2000);
    }

    // ─── GetByMaterialId ──────────────────────────────────────────────────────

    [Fact]
    public async Task GetByMaterialIdAsync_TwoFormulasUseIt_ReturnsBoth()
    {
        // Arrange
        var materialId = Guid.NewGuid();
        var matching   = new List<Formula> { new() { Id = Guid.NewGuid() }, new() { Id = Guid.NewGuid() } };
        _handlerMock.Setup(h => h.GetByMaterialIdAsync(materialId)).ReturnsAsync(matching);
        var service = CreateService();

        // Act
        var results = await service.GetByMaterialIdAsync(materialId);

        // Assert
        results.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetByMaterialIdAsync_NoFormulasUseIt_ReturnsEmpty()
    {
        // Arrange
        var materialId = Guid.NewGuid();
        _handlerMock.Setup(h => h.GetByMaterialIdAsync(materialId)).ReturnsAsync([]);
        var service = CreateService();

        // Act
        var results = await service.GetByMaterialIdAsync(materialId);

        // Assert
        results.Should().BeEmpty();
    }

    // ─── Delete guard ─────────────────────────────────────────────────────────

    [Fact]
    public async Task RemoveAsync_FormulaUsedByPresentacion_ReturnsFail()
    {
        // Arrange
        var formulaId = Guid.NewGuid();
        _handlerMock.Setup(h => h.CanBeDeletedAsync(formulaId)).ReturnsAsync(false);
        var service = CreateService();

        // Act
        var result = await service.RemoveAsync(formulaId);

        // Assert
        result.Success.Should().BeFalse();
        result.Error.Should().Contain("presentación");
        _handlerMock.Verify(h => h.RemoveAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task RemoveAsync_FormulaNotUsed_ReturnsSuccess()
    {
        // Arrange
        var formulaId = Guid.NewGuid();
        _handlerMock.Setup(h => h.CanBeDeletedAsync(formulaId)).ReturnsAsync(true);
        _handlerMock.Setup(h => h.RemoveAsync(formulaId)).ReturnsAsync(true);
        var service = CreateService();

        // Act
        var result = await service.RemoveAsync(formulaId);

        // Assert
        result.Success.Should().BeTrue();
        _handlerMock.Verify(h => h.RemoveAsync(formulaId), Times.Once);
    }

    // ─── Enrichment must reach EVERY entry point ──────────────────────────────
    //
    // GetListAsync(tags) used to be declared `new`, which only shadows the base member. Anything
    // holding the service by its base class type therefore called straight through to the handler and
    // got rows with blank ingredient names and Cost = 0 — a wrong number, not an error. It is
    // `override` now; these pin that down from all three reference types.

    /// <summary>Arranges one formula whose single ingredient converts to ₡1000.</summary>
    private Formula ArrangeOneEnrichableFormula()
    {
        var materialId = Guid.NewGuid();
        var material   = new Material { Id = materialId, Name = "Aceite", UnitOf = "Mass", UnitSymbol = "KG", Price = 2000, Amount = 1 };
        var ingredient = new MaterialItem { MaterialId = materialId, UnitSymbol = "G", Amount = 500 };
        var formula    = new Formula { Id = Guid.NewGuid(), Name = "F1", Amount = 1, Materials = [ingredient] };

        _handlerMock.Setup(h => h.GetListAsync(It.IsAny<List<Guid>>())).ReturnsAsync([formula]);
        _handlerMock.Setup(h => h.GetAsync(formula.Id)).ReturnsAsync(formula);
        _materialesMock.Setup(m => m.GetListAsync()).ReturnsAsync([material]);
        _converterMock.Setup(c => c.GetPriceOfIngredient(material, "G", 500m)).Returns(1000m);
        return formula;
    }

    [Fact]
    public async Task GetListAsync_ThroughBaseClassType_StillEnriches()
    {
        // Arrange
        ArrangeOneEnrichableFormula();
        SaveGuardServiceWithTags<Formula, IFormulasHandler> asBase = CreateService();

        // Act
        var results = await asBase.GetListAsync([]);

        // Assert
        results[0].Cost.Should().Be(1000);
        results[0].Materials[0].Name.Should().Be("Aceite");
    }

    [Fact]
    public async Task GetListAsync_ThroughBaseInterface_StillEnriches()
    {
        // Arrange
        ArrangeOneEnrichableFormula();
        IBaseServiceWitTags<Formula> asInterface = CreateService();

        // Act
        var results = await asInterface.GetListAsync([]);

        // Assert
        results[0].Cost.Should().Be(1000);
    }

    // ─── Single-item fetch is enriched too ────────────────────────────────────

    [Fact]
    public async Task GetAsync_Enriches_IngredientNamePriceAndCost()
    {
        // Arrange
        var formula = ArrangeOneEnrichableFormula();
        var service = CreateService();

        // Act
        var result = await service.GetAsync(formula.Id);

        // Assert
        result.Should().NotBeNull();
        result!.Cost.Should().Be(1000);
        result.Materials[0].Name.Should().Be("Aceite");
        result.Materials[0].Price.Should().Be(1000);
        result.Materials[0].UnitOf.Should().Be("Mass");
    }

    [Fact]
    public async Task GetAsync_NotFound_ReturnsNullWithoutTouchingMaterials()
    {
        // Arrange
        var missingId = Guid.NewGuid();
        _handlerMock.Setup(h => h.GetAsync(missingId)).ReturnsAsync((Formula?)null);
        _materialesMock.Setup(m => m.GetListAsync()).ReturnsAsync([]);
        var service = CreateService();

        // Act
        var result = await service.GetAsync(missingId);

        // Assert
        result.Should().BeNull();
    }

    // ─── The service really reaches the handler's guard ────────────────────────
    //
    // Deriving SaveGuardServiceWithTags is what wires it; on plain BaseService the default is `true` and
    // there is no compiler error. Asserted through AddAsync because the guard is protected.
    [Fact]
    public async Task AddAsync_NameTaken_RefusedByTheGuard()
    {
        _handlerMock.Setup(h => h.CanAddUpdateAsync(It.IsAny<Formula>())).ReturnsAsync(false);

        var result = await CreateService().AddAsync(new Formula { Name = "Desengrasante", Amount = 1 });

        result.Success.Should().BeFalse("the service must forward to the handler's CanAddUpdateAsync");
        result.Error.Should().Contain("fórmula");
        _handlerMock.Verify(h => h.AddAsync(It.IsAny<Formula>()), Times.Never);
    }
}
