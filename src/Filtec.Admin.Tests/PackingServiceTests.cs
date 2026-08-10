using Filtec.Data.Interface;
using Filtec.Models;

namespace Filtec.Admin.Tests;

public class PackingServiceTests
{
    private readonly Mock<IPackingHandler> _handlerMock = new();

    private PackingService CreateService() => new(_handlerMock.Object, TestAccess.Admin);

    /// <summary>
    /// True = PERMITTED, so the mocks fail closed: an unstubbed Moq <c>Task&lt;bool&gt;</c> is false, which
    /// now refuses. A test that forgets its stub breaks loudly instead of quietly allowing the delete.
    /// </summary>
    private void ArrangeDeletable(Guid packingId, bool deletable) =>
        _handlerMock.Setup(h => h.CanBeDeletedAsync(packingId)).ReturnsAsync(deletable);

    [Fact]
    public async Task RemoveAsync_PackingUsedByPresentacion_ReturnsFail()
    {
        // Arrange
        var packingId = Guid.NewGuid();
        ArrangeDeletable(packingId, deletable: false);
        var service = CreateService();

        // Act
        var result = await service.RemoveAsync(packingId);

        // Assert
        result.Success.Should().BeFalse("an empaque used by a presentación cannot be deleted");
        result.Error.Should().Contain("presentación");
        _handlerMock.Verify(h => h.RemoveAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task RemoveAsync_PackingNotUsed_ReturnsSuccess()
    {
        // Arrange
        var packingId = Guid.NewGuid();
        ArrangeDeletable(packingId, deletable: true);
        _handlerMock.Setup(h => h.RemoveAsync(packingId)).ReturnsAsync(true);
        var service = CreateService();

        // Act
        var result = await service.RemoveAsync(packingId);

        // Assert
        result.Success.Should().BeTrue();
        _handlerMock.Verify(h => h.RemoveAsync(packingId), Times.Once);
    }

    // ─── The service really reaches the handler's guard ────────────────────────
    //
    // Deriving SaveGuardServiceWithTags is what wires it; on plain BaseService the default is `true` and
    // there is no compiler error. Asserted through AddAsync because the guard is protected.
    [Fact]
    public async Task AddAsync_NameTaken_RefusedByTheGuard()
    {
        _handlerMock.Setup(h => h.CanAddUpdateAsync(It.IsAny<Packing>())).ReturnsAsync(false);

        var result = await CreateService().AddAsync(new Packing { Name = "Bidón" });

        result.Success.Should().BeFalse("the service must forward to the handler's CanAddUpdateAsync");
        result.Error.Should().Contain("empaque");
        _handlerMock.Verify(h => h.AddAsync(It.IsAny<Packing>()), Times.Never);
    }
}
