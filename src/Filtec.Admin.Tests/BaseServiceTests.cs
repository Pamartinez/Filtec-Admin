using Filtec.Data.Interface;
using Filtec.Models;
using Filtec.Services.BaseServices;

namespace Filtec.Admin.Tests;

/// <summary>
/// The delete guard lives in <see cref="BaseService{T,H}.RemoveAsync"/>: services declare only
/// <c>CanByDeletedAsync</c> and <c>CanDeleteMessage</c>. These cover the base behaviour that every
/// module inherits.
/// </summary>
public class BaseServiceTests
{
    private readonly Mock<ISearchTagsHandler> _handlerMock = new();

    private sealed class Guarded(ISearchTagsHandler handler, bool canBeDeleted)
        : BaseService<SearchTag, ISearchTagsHandler>(handler, TestAccess.Admin)
    {
        public override Task<bool> CanByDeletedAsync(Guid id) => Task.FromResult(canBeDeleted);
        public override string CanDeleteMessage => "El registro está en uso.";
    }

    [Fact]
    public async Task RemoveAsync_NoOverride_DeletesRecord()
    {
        // Arrange — an entity nothing else references never overrides the guard
        var id = Guid.NewGuid();
        _handlerMock.Setup(h => h.RemoveAsync(id)).ReturnsAsync(true);
        var service = new BaseService<SearchTag, ISearchTagsHandler>(_handlerMock.Object, TestAccess.Admin);

        // Act
        var result = await service.RemoveAsync(id);

        // Assert
        result.Success.Should().BeTrue();
        _handlerMock.Verify(h => h.RemoveAsync(id), Times.Once);
    }

    [Fact]
    public async Task RemoveAsync_GuardBlocks_ReturnsCanDeleteMessageAndSkipsHandler()
    {
        // Arrange
        var id = Guid.NewGuid();
        var service = new Guarded(_handlerMock.Object, canBeDeleted: false);

        // Act
        var result = await service.RemoveAsync(id);

        // Assert
        result.Success.Should().BeFalse();
        result.Error.Should().Be("El registro está en uso.");
        _handlerMock.Verify(h => h.RemoveAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task RemoveAsync_GuardPassesButHandlerFails_ReturnsDeleteError()
    {
        // Arrange — a failed delete must not be reported as "in use"
        var id = Guid.NewGuid();
        _handlerMock.Setup(h => h.RemoveAsync(id)).ReturnsAsync(false);
        var service = new Guarded(_handlerMock.Object, canBeDeleted: true);

        // Act
        var result = await service.RemoveAsync(id);

        // Assert
        result.Success.Should().BeFalse();
        result.Error.Should().Be("Error al eliminar el registro.");
    }
}
