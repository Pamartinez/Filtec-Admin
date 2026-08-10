using Filtec.Data.Interface;
using Filtec.Models;
using Filtec.Services.BaseServices;
using Filtec.Services.Interface;
using Filtec.Services.Interface.BaseServices;

namespace Filtec.Admin.Tests;

/// <summary>
/// A presentación carries no stored prices — <c>CostoFormula</c>, <c>CostoEmpaque</c>,
/// <c>CostoTotal</c> and <c>SalePrice</c> are all computed by the service, along with the
/// <c>FormulaNombre</c>/<c>PackingDisplay</c> labels. So any fetch that skips enrichment returns a row
/// that looks free rather than one that looks broken. <c>GetListAsync(tags)</c> used to be declared
/// <c>new</c> and <c>GetAsync(id)</c> had no override at all; both are covered here.
/// </summary>
public class PresentacionesServiceTests
{
    private readonly Mock<IPresentacionesHandler> _handler   = new();
    private readonly Mock<IFormulasService>       _formulas  = new();
    private readonly Mock<IPackingServices>       _packings  = new();
    private readonly Mock<IConverterService>      _converter = new();

    private readonly Guid _formulaId = Guid.NewGuid();
    private readonly Guid _packingId = Guid.NewGuid();

    private PresentacionesService CreateService() =>
        new(_handler.Object, _formulas.Object, _packings.Object, _converter.Object, TestAccess.Admin);

    /// <summary>
    /// Formula cost converts to ₡500 for the packing's capacity, packing itself costs ₡150.
    /// Revenue and Tax are 0, so SalePrice is just the total: ₡650.
    /// </summary>
    private Presentacion Arrange()
    {
        var item = new Presentacion
        {
            Id       = Guid.NewGuid(),
            Name     = "Desengrasante 1L",
            FormulaId = _formulaId,
            PackingId = _packingId,
            Revenue  = 0,
            Tax      = 0,
            Round    = 2
        };
        var formula = new Formula
        {
            Id = _formulaId, Name = "Desengrasante", UnitOf = "Volume", UnitSymbol = "L",
            Cost = 1000, Amount = 1
        };
        var packing = new Packing
        {
            Id = _packingId, Name = "Botella 1L", UnitOf = "Volume", UnitSymbol = "L",
            Capacidad = 1, Price = 150
        };

        _handler.Setup(h => h.GetListAsync(It.IsAny<List<Guid>>())).ReturnsAsync([item]);
        _handler.Setup(h => h.GetAsync(item.Id)).ReturnsAsync(item);
        _formulas.Setup(f => f.GetListAsync(It.IsAny<List<Guid>>())).ReturnsAsync([formula]);
        _packings.Setup(p => p.GetListAsync(It.IsAny<List<Guid>>())).ReturnsAsync([packing]);
        // The service wraps the formula in a throwaway Material to reuse the converter, so match on any.
        _converter.Setup(c => c.GetPriceOfIngredient(It.IsAny<Material>(), "L", 1d)).Returns(500d);

        return item;
    }

    [Fact]
    public async Task GetAsync_Enriches_CostsAndLabels()
    {
        // Arrange
        var item    = Arrange();
        var service = CreateService();

        // Act
        var result = await service.GetAsync(item.Id);

        // Assert
        result.Should().NotBeNull();
        result!.CostoFormula.Should().Be(500);
        result.CostoEmpaque.Should().Be(150);
        result.CostoTotal.Should().Be(650);
        result.SalePrice.Should().Be(650);
        result.FormulaNombre.Should().Be("Desengrasante");
        result.PackingDisplay.Should().Be("Botella 1L");
        // CostingError defaults to "" and the model reads it via string.IsNullOrEmpty, so assert the
        // property that actually drives the "No calculable" cell rather than the raw string.
        result.CanBeCosted.Should().BeTrue();
    }

    [Fact]
    public async Task GetAsync_NotFound_ReturnsNull()
    {
        // Arrange
        var missingId = Guid.NewGuid();
        Arrange();
        _handler.Setup(h => h.GetAsync(missingId)).ReturnsAsync((Presentacion?)null);
        var service = CreateService();

        // Act
        var result = await service.GetAsync(missingId);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetListAsync_ThroughBaseClassType_StillEnriches()
    {
        // Arrange
        Arrange();
        SaveGuardServiceWithTags<Presentacion, IPresentacionesHandler> asBase = CreateService();

        // Act
        var results = await asBase.GetListAsync([]);

        // Assert — an unenriched row would come back with SalePrice 0 and no labels
        results[0].SalePrice.Should().Be(650);
        results[0].FormulaNombre.Should().Be("Desengrasante");
    }

    [Fact]
    public async Task GetListAsync_ThroughBaseInterface_StillEnriches()
    {
        // Arrange
        Arrange();
        IBaseServiceWitTags<Presentacion> asInterface = CreateService();

        // Act
        var results = await asInterface.GetListAsync([]);

        // Assert
        results[0].SalePrice.Should().Be(650);
    }

    [Fact]
    public async Task GetAsync_MissingFormula_LeavesPricesAtZeroWithoutThrowing()
    {
        // Arrange — presentación points at a formula that no longer exists
        var item = new Presentacion
        {
            Id = Guid.NewGuid(), Name = "Huérfana",
            FormulaId = Guid.NewGuid(), PackingId = _packingId, Round = 2
        };
        _handler.Setup(h => h.GetAsync(item.Id)).ReturnsAsync(item);
        _formulas.Setup(f => f.GetListAsync(It.IsAny<List<Guid>>())).ReturnsAsync([]);
        _packings.Setup(p => p.GetListAsync(It.IsAny<List<Guid>>())).ReturnsAsync([]);
        var service = CreateService();

        // Act
        var act = async () => await service.GetAsync(item.Id);

        // Assert
        await act.Should().NotThrowAsync();
        (await service.GetAsync(item.Id))!.SalePrice.Should().Be(0);
    }

    // ─── The uniqueness override exists and forwards ───────────────────────────
    //
    // CanAddUpdateAsync defaults to `true` on BaseService, so a module that wants uniqueness and forgets
    // the override silently gets none — the compiler cannot catch it. This fact is that guard. Asserted
    // through AddAsync because the override is protected.
    [Fact]
    public async Task AddAsync_NameTaken_RefusedByTheGuard()
    {
        _handler.Setup(h => h.CanAddUpdateAsync(It.IsAny<Presentacion>())).ReturnsAsync(false);

        var result = await CreateService().AddAsync(new Presentacion { Name = "Desengrasante 20 L" });

        result.Success.Should().BeFalse("the service must forward to the handler's CanAddUpdateAsync");
        // This Verify is what exposed the real bug: Presentacion re-declared `public new string Name`,
        // and BaseService reads `item.Name` through its `T : BaseItem` constraint — so it saw the base
        // property (always null), short-circuited on "empty name", and never asked the handler at all.
        // Presentación uniqueness had never worked on either backend. Kept because it distinguishes
        // "the override is missing" from "the message is wrong".
        _handler.Verify(h => h.CanAddUpdateAsync(It.IsAny<Presentacion>()), Times.Once);
        result.Error.Should().Contain("presentación");
        _handler.Verify(h => h.AddAsync(It.IsAny<Presentacion>()), Times.Never);
    }
}
