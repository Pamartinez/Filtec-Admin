using Filtec.Data.Interface;
using Filtec.Models;
using Filtec.Services.Interface;

namespace Filtec.Admin.Tests;

public class FormulasServiceTests
{
    private readonly Mock<IFormulasHandler>      _handlerMock              = new();
    private readonly Mock<IMaterialesService>    _materialesMock           = new();
    private readonly Mock<IConverterService>     _converterMock            = new();
    private readonly Mock<IPresentacionesHandler> _presentacionesMock      = new();

    private FormulasService CreateService() =>
        new(_handlerMock.Object, _materialesMock.Object, _converterMock.Object, _presentacionesMock.Object,
            TestAccess.Admin);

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
        _presentacionesMock.Setup(h => h.IsFormulaUsedAsync(formulaId)).ReturnsAsync(true);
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
        _presentacionesMock.Setup(h => h.IsFormulaUsedAsync(formulaId)).ReturnsAsync(false);
        _handlerMock.Setup(h => h.RemoveAsync(formulaId)).ReturnsAsync(true);
        var service = CreateService();

        // Act
        var result = await service.RemoveAsync(formulaId);

        // Assert
        result.Success.Should().BeTrue();
        _handlerMock.Verify(h => h.RemoveAsync(formulaId), Times.Once);
    }
}
