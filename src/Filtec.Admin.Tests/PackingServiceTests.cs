using Filtec.Data.Interface;

namespace Filtec.Admin.Tests;

public class PackingServiceTests
{
    private readonly Mock<IPackingHandler> _handlerMock = new();

    private PackingService CreateService() => new(_handlerMock.Object, TestAccess.Admin);

    [Fact]
    public async Task RemoveAsync_PackingUsedByPresentacion_ReturnsFail()
    {
        // Arrange
        var packingId = Guid.NewGuid();
        _handlerMock.Setup(h => h.CanBeDeletedAsync(packingId)).ReturnsAsync(false);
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
        _handlerMock.Setup(h => h.CanBeDeletedAsync(packingId)).ReturnsAsync(true);
        _handlerMock.Setup(h => h.RemoveAsync(packingId)).ReturnsAsync(true);
        var service = CreateService();

        // Act
        var result = await service.RemoveAsync(packingId);

        // Assert
        result.Success.Should().BeTrue();
        _handlerMock.Verify(h => h.RemoveAsync(packingId), Times.Once);
    }
}
