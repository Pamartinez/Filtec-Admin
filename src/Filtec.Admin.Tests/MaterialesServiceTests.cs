using Filtec.Data.Interface;
using Filtec.Models;

namespace Filtec.Admin.Tests;

public class MaterialesServiceTests
{
    private readonly Mock<IMaterialsHandler> _handlerMock = new();

    private MaterialesService CreateService() => new(_handlerMock.Object, TestAccess.Admin);

    /// <summary>
    /// Both guards read true = PERMITTED, which makes the mocks fail CLOSED: Moq returns false for an
    /// unstubbed Task&lt;bool&gt;, so a test that forgets its stub is refused and breaks loudly rather than
    /// quietly permitting the thing the guard exists to stop.
    /// </summary>
    private void ArrangeDeletable(Guid materialId, bool deletable) =>
        _handlerMock.Setup(h => h.CanBeDeletedAsync(materialId)).ReturnsAsync(deletable);

    private void ArrangeNameFree(bool free) =>
        _handlerMock.Setup(h => h.CanAddUpdateAsync(It.IsAny<Material>())).ReturnsAsync(free);

    [Fact]
    public async Task RemoveAsync_MaterialUsedInFormula_ReturnsFail()
    {
        // Arrange
        var materialId = Guid.NewGuid();
        ArrangeDeletable(materialId, deletable: false);
        var service = CreateService();

        // Act
        var result = await service.RemoveAsync(materialId);

        // Assert
        result.Success.Should().BeFalse("a material referenced by a formula cannot be deleted");
        _handlerMock.Verify(h => h.RemoveAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task RemoveAsync_MaterialNotUsed_ReturnsSuccess()
    {
        // Arrange
        var materialId = Guid.NewGuid();
        ArrangeDeletable(materialId, deletable: true);
        _handlerMock.Setup(h => h.RemoveAsync(materialId)).ReturnsAsync(true);
        var service = CreateService();

        // Act
        var result = await service.RemoveAsync(materialId);

        // Assert
        result.Success.Should().BeTrue();
        _handlerMock.Verify(h => h.RemoveAsync(materialId), Times.Once);
    }

    [Fact]
    public async Task GetListAsync_WithTagFilter_ReturnsOnlyMatchingMaterials()
    {
        // Arrange
        var tagId = Guid.NewGuid();
        var expected = new List<Material>
        {
            new() { Id = Guid.NewGuid(), Name = "Aceite" },
            new() { Id = Guid.NewGuid(), Name = "Sal"   }
        };
        _handlerMock.Setup(h => h.GetListAsync(new List<Guid> { tagId })).ReturnsAsync(expected);
        var service = CreateService();

        // Act
        var result = await service.GetListAsync(new List<Guid> { tagId });

        // Assert
        result.Should().HaveCount(2);
        result.Should().Contain(m => m.Name == "Aceite");
    }

    [Fact]
    public async Task GetListAsync_NoTagFilter_ReturnsAllMaterials()
    {
        // Arrange
        var all = new List<Material> { new(), new(), new() };
        _handlerMock.Setup(h => h.GetListAsync()).ReturnsAsync(all);
        var service = CreateService();

        // Act
        var result = await service.GetListAsync();

        // Assert
        result.Should().HaveCount(3);
    }

    [Fact]
    public async Task AddAsync_ValidMaterial_HandlerAddCalledOnce()
    {
        // Arrange
        var material = new Material { Name = "Azúcar", Amount = 1, Price = 500 };
        ArrangeNameFree(true);
        _handlerMock.Setup(h => h.AddAsync(material)).ReturnsAsync(true);
        var service = CreateService();

        // Act
        var result = await service.AddAsync(material);

        // Assert
        result.Success.Should().BeTrue();
        _handlerMock.Verify(h => h.AddAsync(material), Times.Once);
    }

    [Fact]
    public async Task RemoveAsync_MaterialUsed_HandlerRemoveNeverCalled()
    {
        // Arrange
        var materialId = Guid.NewGuid();
        ArrangeDeletable(materialId, deletable: false);
        var service = CreateService();

        // Act
        var result = await service.RemoveAsync(materialId);

        // Assert
        result.Success.Should().BeFalse();
        _handlerMock.Verify(h => h.RemoveAsync(It.IsAny<Guid>()), Times.Never);
    }

    // ─── The service really reaches the handler's guards ───────────────────────
    //
    // Deriving SaveGuardServiceWithTags is what wires them; staying on BaseService would leave both
    // defaults at `true` and no compiler error. SaveGuardDriftTests catches that across the board, and
    // these two prove it end-to-end for this module. Asserted through Add/Remove: the guards are protected.

    [Fact]
    public async Task AddAsync_NameTaken_RefusedByTheGuard()
    {
        // Arrange
        ArrangeNameFree(false);

        // Act
        var result = await CreateService().AddAsync(new Material { Name = "Cloro" });

        // Assert
        result.Success.Should().BeFalse("the service must forward to the handler's CanAddUpdateAsync");
        result.Error.Should().Contain("material");
        _handlerMock.Verify(h => h.AddAsync(It.IsAny<Material>()), Times.Never);
    }

    [Fact]
    public async Task RemoveAsync_GuardRefuses_UsesThisModulesMessage()
    {
        // Arrange
        var materialId = Guid.NewGuid();
        ArrangeDeletable(materialId, deletable: false);

        // Act
        var result = await CreateService().RemoveAsync(materialId);

        // Assert
        result.Error.Should().Contain("material", "CanDeleteMessage must be this module's, not the base default");
    }
}
