using Filtec.Data.Interface;
using Filtec.Models;

namespace Filtec.Admin.Tests;

public class SuppliersServiceTests
{
    private readonly Mock<ISuppliersHandler> _handlerMock        = new();
    private readonly Mock<IMaterialsHandler> _materialsHandlerMock = new();
    private readonly Mock<IPackingHandler>   _packingHandlerMock   = new();
    private readonly Mock<IProductsHandler>  _productsHandlerMock  = new();

    private SuppliersServices CreateService() => new(
        _handlerMock.Object,
        _materialsHandlerMock.Object,
        _packingHandlerMock.Object,
        _productsHandlerMock.Object,
        TestAccess.Admin);

    private void SetupNoUsages()
    {
        _materialsHandlerMock.Setup(h => h.IsSupplierUsedAsync(It.IsAny<Guid>())).ReturnsAsync(false);
        _packingHandlerMock.Setup(h  => h.IsSupplierUsedAsync(It.IsAny<Guid>())).ReturnsAsync(false);
        _productsHandlerMock.Setup(h => h.IsSupplierUsedAsync(It.IsAny<Guid>())).ReturnsAsync(false);
    }

    [Fact]
    public async Task GetByIdsAsync_TwoIds_ReturnsBothSuppliers()
    {
        // Arrange
        var id1 = Guid.NewGuid();
        var id2 = Guid.NewGuid();
        var expected = new List<Supplier>
        {
            new() { Id = id1, Name = "Proveedor A" },
            new() { Id = id2, Name = "Proveedor B" }
        };
        _handlerMock.Setup(h => h.GetByIdsAsync(new List<Guid> { id1, id2 })).ReturnsAsync(expected);
        var service = CreateService();

        // Act
        var result = await service.GetByIdsAsync([id1, id2]);

        // Assert
        result.Should().HaveCount(2);
        result.Should().Contain(s => s.Name == "Proveedor A");
    }

    [Fact]
    public async Task GetByIdsAsync_EmptyList_ReturnsEmptyWithoutCallingHandler()
    {
        // Arrange
        var service = CreateService();

        // Act
        var result = await service.GetByIdsAsync([]);

        // Assert
        result.Should().BeEmpty();
        _handlerMock.Verify(h => h.GetByIdsAsync(It.IsAny<List<Guid>>()), Times.Never);
    }

    [Fact]
    public async Task AddAsync_SupplierWithContacts_HandlerAddCalledOnce()
    {
        // Arrange
        var supplier = new Supplier
        {
            Id = Guid.NewGuid(), Name = "Proveedor X",
            DaysOfWeek = "Monday,Tuesday",
            StartWorkingHours = TimeSpan.FromHours(8),
            EndWorkingHours   = TimeSpan.FromHours(17),
            SupplierContact = []
        };
        _handlerMock.Setup(h => h.AddAsync(supplier)).ReturnsAsync(true);
        var service = CreateService();

        // Act
        var result = await service.AddAsync(supplier);

        // Assert
        result.Success.Should().BeTrue();
        _handlerMock.Verify(h => h.AddAsync(supplier), Times.Once);
    }

    [Fact]
    public async Task GetListAsync_WithTagFilter_OnlyTaggedSuppliersReturned()
    {
        // Arrange
        var tagId    = Guid.NewGuid();
        var filtered = new List<Supplier>
        {
            new() { Id = Guid.NewGuid(), Name = "Tagged A" },
            new() { Id = Guid.NewGuid(), Name = "Tagged B" }
        };
        _handlerMock.Setup(h => h.GetListAsync(new List<Guid> { tagId })).ReturnsAsync(filtered);
        var service = CreateService();

        // Act
        var result = await service.GetListAsync([tagId]);

        // Assert
        result.Should().HaveCount(2);
        result.Should().AllSatisfy(s => s.Name.Should().StartWith("Tagged"));
    }

    [Fact]
    public async Task GetListAsync_NoTagFilter_ReturnsAll()
    {
        // Arrange
        var all = new List<Supplier> { new(), new(), new() };
        _handlerMock.Setup(h => h.GetListAsync()).ReturnsAsync(all);
        var service = CreateService();

        // Act
        var result = await service.GetListAsync();

        // Assert
        result.Should().HaveCount(3);
    }

    [Fact]
    public async Task RemoveAsync_ExistingSupplier_HandlerRemoveCalledOnce()
    {
        // Arrange
        var id = Guid.NewGuid();
        _handlerMock.Setup(h => h.RemoveAsync(id)).ReturnsAsync(true);
        var service = CreateService();

        // Act
        var result = await service.RemoveAsync(id);

        // Assert
        result.Success.Should().BeTrue();
        _handlerMock.Verify(h => h.RemoveAsync(id), Times.Once);
    }

    [Fact]
    public async Task RemoveAsync_UsedByPacking_ReturnsFail()
    {
        // Arrange
        var supplierId = Guid.NewGuid();
        _materialsHandlerMock.Setup(h => h.IsSupplierUsedAsync(It.IsAny<Guid>())).ReturnsAsync(false);
        _packingHandlerMock.Setup(h  => h.IsSupplierUsedAsync(supplierId)).ReturnsAsync(true);
        _productsHandlerMock.Setup(h => h.IsSupplierUsedAsync(It.IsAny<Guid>())).ReturnsAsync(false);
        var service = CreateService();

        // Act
        var result = await service.RemoveAsync(supplierId);

        // Assert
        result.Success.Should().BeFalse();
        _handlerMock.Verify(h => h.RemoveAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task RemoveAsync_UsedByProduct_ReturnsFail()
    {
        // Arrange
        var supplierId = Guid.NewGuid();
        _materialsHandlerMock.Setup(h => h.IsSupplierUsedAsync(It.IsAny<Guid>())).ReturnsAsync(false);
        _packingHandlerMock.Setup(h  => h.IsSupplierUsedAsync(It.IsAny<Guid>())).ReturnsAsync(false);
        _productsHandlerMock.Setup(h => h.IsSupplierUsedAsync(supplierId)).ReturnsAsync(true);
        var service = CreateService();

        // Act
        var result = await service.RemoveAsync(supplierId);

        // Assert
        result.Success.Should().BeFalse();
        _handlerMock.Verify(h => h.RemoveAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task RemoveAsync_SupplierInUse_ReturnsFail()
    {
        // Arrange
        var supplierId = Guid.NewGuid();
        _materialsHandlerMock.Setup(h => h.IsSupplierUsedAsync(supplierId)).ReturnsAsync(true);
        _packingHandlerMock.Setup(h  => h.IsSupplierUsedAsync(It.IsAny<Guid>())).ReturnsAsync(false);
        _productsHandlerMock.Setup(h => h.IsSupplierUsedAsync(It.IsAny<Guid>())).ReturnsAsync(false);
        var service = CreateService();

        // Act
        var result = await service.RemoveAsync(supplierId);

        // Assert
        result.Success.Should().BeFalse();
        _handlerMock.Verify(h => h.RemoveAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task RemoveAsync_SupplierNotInUse_CallsHandlerAndReturnsOk()
    {
        // Arrange
        var supplierId = Guid.NewGuid();
        SetupNoUsages();
        _handlerMock.Setup(h => h.RemoveAsync(supplierId)).ReturnsAsync(true);
        var service = CreateService();

        // Act
        var result = await service.RemoveAsync(supplierId);

        // Assert
        result.Success.Should().BeTrue();
        _handlerMock.Verify(h => h.RemoveAsync(supplierId), Times.Once);
    }
}
