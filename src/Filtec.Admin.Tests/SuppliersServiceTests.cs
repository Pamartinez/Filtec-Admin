using Filtec.Data.Interface;
using Filtec.Models;

namespace Filtec.Admin.Tests;

public class SuppliersServiceTests
{
    private readonly Mock<ISuppliersHandler> _handlerMock = new();

    private SuppliersServices CreateService() => new(_handlerMock.Object, TestAccess.Admin);

    /// <summary>
    /// The three referrer handlers are gone: the guard is one read inside SuppliersHandler, so this layer
    /// can no longer tell WHICH of materiales/empaques/productos blocks the delete. Only
    /// <c>qa/specs/proveedores.spec.mjs</c> covers that, against the real statement — worth knowing, since
    /// a wrong table name in one of the three sub-selects would not fail any test in this project.
    /// </summary>
    private void SetupDeletable(bool deletable) =>
        _handlerMock.Setup(h => h.CanBeDeletedAsync(It.IsAny<Guid>())).ReturnsAsync(deletable);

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
        // Name is free. Without this the unstubbed guard returns false, meaning refused.
        _handlerMock.Setup(h => h.CanAddUpdateAsync(It.IsAny<Supplier>())).ReturnsAsync(true);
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
        SetupDeletable(true);
        _handlerMock.Setup(h => h.RemoveAsync(id)).ReturnsAsync(true);
        var service = CreateService();

        // Act
        var result = await service.RemoveAsync(id);

        // Assert
        result.Success.Should().BeTrue();
        _handlerMock.Verify(h => h.RemoveAsync(id), Times.Once);
    }

    [Fact]
    public async Task RemoveAsync_SupplierInUse_ReturnsFail()
    {
        // Arrange
        var supplierId = Guid.NewGuid();
        SetupDeletable(false);
        var service = CreateService();

        // Act
        var result = await service.RemoveAsync(supplierId);

        // Assert
        result.Success.Should().BeFalse();
        result.Error.Should().Contain("proveedor");
        _handlerMock.Verify(h => h.RemoveAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task RemoveAsync_SupplierNotInUse_CallsHandlerAndReturnsOk()
    {
        // Arrange
        var supplierId = Guid.NewGuid();
        SetupDeletable(true);
        _handlerMock.Setup(h => h.RemoveAsync(supplierId)).ReturnsAsync(true);
        var service = CreateService();

        // Act
        var result = await service.RemoveAsync(supplierId);

        // Assert
        result.Success.Should().BeTrue();
        _handlerMock.Verify(h => h.RemoveAsync(supplierId), Times.Once);
    }

    // ─── The service really reaches the handler's guard ────────────────────────
    //
    // Deriving SaveGuardServiceWithTags is what wires it; on plain BaseService the default is `true` and
    // there is no compiler error. Asserted through AddAsync because the guard is protected.
    [Fact]
    public async Task AddAsync_NameTaken_RefusedByTheGuard()
    {
        _handlerMock.Setup(h => h.CanAddUpdateAsync(It.IsAny<Supplier>())).ReturnsAsync(false);

        var result = await CreateService().AddAsync(new Supplier { Name = "Poás" });

        result.Success.Should().BeFalse("the service must forward to the handler's CanAddUpdateAsync");
        result.Error.Should().Contain("proveedor");
        _handlerMock.Verify(h => h.AddAsync(It.IsAny<Supplier>()), Times.Never);
    }
}
