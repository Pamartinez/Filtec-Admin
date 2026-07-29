using Filtec.Data.Interface;
using Filtec.Models;

namespace Filtec.Admin.Tests;

public class MaterialesServiceTests
{
    private readonly Mock<IMaterialsHandler> _handlerMock = new();
    private MaterialesService CreateService() => new(_handlerMock.Object, TestAccess.Admin);

    [Fact]
    public async Task RemoveAsync_MaterialUsedInFormula_ReturnsFail()
    {
        // Arrange
        var materialId = Guid.NewGuid();
        _handlerMock.Setup(h => h.CanByDeletedAsync(materialId)).ReturnsAsync(false);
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
        _handlerMock.Setup(h => h.CanByDeletedAsync(materialId)).ReturnsAsync(true);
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
        _handlerMock.Setup(h => h.CanByDeletedAsync(materialId)).ReturnsAsync(false);
        var service = CreateService();

        // Act
        var result = await service.RemoveAsync(materialId);

        // Assert
        result.Success.Should().BeFalse();
        _handlerMock.Verify(h => h.RemoveAsync(It.IsAny<Guid>()), Times.Never);
    }
}
