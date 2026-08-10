using Filtec.Data.Interface;
using Filtec.Models;

namespace Filtec.Admin.Tests;

public class SearchTagsServiceTests
{
    private readonly Mock<ISearchTagsHandler> _handlerMock = new();
    private SearchTagsServices CreateService() => new(_handlerMock.Object, TestAccess.Admin);

    [Fact]
    public async Task GetListAsync_ByIds_ReturnsOnlyMatchingTags()
    {
        // Arrange
        var idA = Guid.NewGuid();
        var idB = Guid.NewGuid();
        var expected = new List<SearchTag>
        {
            new() { Id = idA, Name = "Cosmético" },
            new() { Id = idB, Name = "Limpieza"  }
        };
        _handlerMock.Setup(h => h.GetListAsync(new List<Guid> { idA, idB })).ReturnsAsync(expected);
        var service = CreateService();

        // Act
        var result = await service.GetListAsync([idA, idB]);

        // Assert
        result.Should().HaveCount(2);
        result.Should().Contain(t => t.Name == "Cosmético");
        result.Should().Contain(t => t.Name == "Limpieza");
    }

    [Fact]
    public async Task AddAsync_NewTag_HandlerAddCalledOnce()
    {
        // Arrange
        var tag = new SearchTag { Id = Guid.NewGuid(), Name = "Nuevo" };
        // Name is free. true = permitted, so the service forwards without negating.
        _handlerMock.Setup(h => h.CanAddUpdateAsync(It.IsAny<SearchTag>())).ReturnsAsync(true);
        _handlerMock.Setup(h => h.AddAsync(tag)).ReturnsAsync(true);
        var service = CreateService();

        // Act
        var result = await service.AddAsync(tag);

        // Assert
        result.Success.Should().BeTrue();
        _handlerMock.Verify(h => h.AddAsync(tag), Times.Once);
    }

    [Fact]
    public async Task RemoveAsync_ExistingTag_HandlerRemoveCalledOnce()
    {
        // Arrange — nothing references a tag, so SqlCanBeDeleted is "" and the real guard always permits.
        // The mock has no such notion, and an unstubbed Task<bool> is false, which now means refused.
        var id = Guid.NewGuid();
        _handlerMock.Setup(h => h.CanBeDeletedAsync(id)).ReturnsAsync(true);
        _handlerMock.Setup(h => h.RemoveAsync(id)).ReturnsAsync(true);
        var service = CreateService();

        // Act
        var result = await service.RemoveAsync(id);

        // Assert
        result.Success.Should().BeTrue();
        _handlerMock.Verify(h => h.RemoveAsync(id), Times.Once);
    }

    [Fact]
    public async Task GetListAsync_AllTags_HandlerGetListCalledOnce()
    {
        // Arrange
        var all = new List<SearchTag> { new() { Name = "A" }, new() { Name = "B" } };
        _handlerMock.Setup(h => h.GetListAsync()).ReturnsAsync(all);
        var service = CreateService();

        // Act
        var result = await service.GetListAsync();

        // Assert
        result.Should().HaveCount(2);
        _handlerMock.Verify(h => h.GetListAsync(), Times.Once);
    }

    // ─── The uniqueness override exists and forwards ───────────────────────────
    //
    // CanAddUpdateAsync defaults to `true` on BaseService, so a module that wants uniqueness and forgets
    // the override silently gets none — the compiler cannot catch it. This fact is that guard. Asserted
    // through AddAsync because the override is protected.
    [Fact]
    public async Task AddAsync_NameTaken_RefusedByTheGuard()
    {
        _handlerMock.Setup(h => h.CanAddUpdateAsync(It.IsAny<SearchTag>())).ReturnsAsync(false);

        var result = await CreateService().AddAsync(new SearchTag { Name = "Granel" });

        result.Success.Should().BeFalse("the service must forward to the handler's CanAddUpdateAsync");
        result.Error.Should().Contain("etiqueta");
        _handlerMock.Verify(h => h.AddAsync(It.IsAny<SearchTag>()), Times.Never);
    }
}
