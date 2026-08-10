using Filtec.Data.Interface;
using Filtec.Models;
using Filtec.Services.BaseServices;

namespace Filtec.Admin.Tests;

/// <summary>
/// The guard pipeline lives in <see cref="BaseService{T,H}"/> — it must, because the access check has to
/// run strictly before either guard — while the forwarding to the handler lives one level up in
/// <see cref="SaveGuardService{T,H}"/>. These cover the base behaviour every module inherits, including
/// the fact that staying on <c>BaseService</c> means no guard runs at all, which is the correct answer for
/// the entities nothing references.
/// <para>
/// The doubles below sit on real handler mocks rather than overriding the hooks, so they exercise the same
/// path the modules use. Overriding the hooks directly would test a seam nothing calls any more.
/// </para>
/// </summary>
public class BaseServiceTests
{
    private readonly Mock<ISearchTagsHandler> _handlerMock = new();

    /// <summary>Supplies the message; the guard itself comes from the handler, as in every module.</summary>
    private sealed class Guarded(ISearchTagsHandler handler)
        : SaveGuardService<SearchTag, ISearchTagsHandler>(handler, TestAccess.Admin)
    {
        protected override string CanDeleteMessage => "El registro está en uso.";
    }

    [Fact]
    public async Task RemoveAsync_PlainBaseService_DeletesWithoutAskingTheHandler()
    {
        // Arrange — an entity nothing references stays on BaseService, so the guard is never wired
        var id = Guid.NewGuid();
        _handlerMock.Setup(h => h.RemoveAsync(id)).ReturnsAsync(true);
        var service = new BaseService<SearchTag, ISearchTagsHandler>(_handlerMock.Object, TestAccess.Admin);

        // Act
        var result = await service.RemoveAsync(id);

        // Assert
        result.Success.Should().BeTrue();
        _handlerMock.Verify(h => h.RemoveAsync(id), Times.Once);
        // Choosing the unguarded base IS the opt-out — not a permissive stub somewhere.
        _handlerMock.Verify(h => h.CanBeDeletedAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task RemoveAsync_GuardBlocks_ReturnsCanDeleteMessageAndSkipsHandler()
    {
        // Arrange
        var id = Guid.NewGuid();
        _handlerMock.Setup(h => h.CanBeDeletedAsync(id)).ReturnsAsync(false);
        var service = new Guarded(_handlerMock.Object);

        // Act
        var result = await service.RemoveAsync(id);

        // Assert
        result.Success.Should().BeFalse();
        result.Error.Should().Be("El registro está en uso.");
        _handlerMock.Verify(h => h.RemoveAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task RemoveAsync_GuardReadFails_RefusesAndDeletesNothing()
    {
        // Reads rethrow (Handler.ExecuteAsync), so an unreadable guard arrives here as an exception. It
        // must be a refusal, never a permit: if this try/catch goes away, or the guard ever starts
        // swallowing its own read failure, a database hiccup begins deleting referenced records.
        var id = Guid.NewGuid();
        _handlerMock.Setup(h => h.CanBeDeletedAsync(id))
                    .ThrowsAsync(new InvalidOperationException("connection failed"));
        var service = new Guarded(_handlerMock.Object);

        var result = await service.RemoveAsync(id);

        result.Success.Should().BeFalse();
        result.Error.Should().Be("Error al eliminar el registro.");
        _handlerMock.Verify(h => h.RemoveAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task RemoveAsync_GuardPassesButHandlerFails_ReturnsDeleteError()
    {
        // Arrange — a failed delete must not be reported as "in use"
        var id = Guid.NewGuid();
        _handlerMock.Setup(h => h.CanBeDeletedAsync(id)).ReturnsAsync(true);
        _handlerMock.Setup(h => h.RemoveAsync(id)).ReturnsAsync(false);
        var service = new Guarded(_handlerMock.Object);

        // Act
        var result = await service.RemoveAsync(id);

        // Assert
        result.Success.Should().BeFalse();
        result.Error.Should().Be("Error al eliminar el registro.");
    }
}
