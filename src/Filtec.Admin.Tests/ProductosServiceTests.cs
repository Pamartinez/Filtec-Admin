using Filtec.Data.Interface;
using Filtec.Models;

namespace Filtec.Admin.Tests;

public class ProductosServiceTests
{
    private readonly Mock<IProductsHandler> _handlerMock = new();
    private ProductosService CreateService() => new(_handlerMock.Object, TestAccess.Admin);

    [Theory]
    [InlineData(2000, true,  0.15, 0.01, 10, 0, 2323, 233)]   // 2000×1.15×1.01=2323, /10→233
    [InlineData(1500, false, 300, 0,    5,  0, 1800, 360)]   // flat revenue, no tax
    [InlineData(1000, true,  0,   0,    1,  0, 1000, 1000)]  // no markup at all
    public async Task GetListWithPricesAsync_VariousInputs_SaleAndUnitPriceCorrect(
        double gross, bool isPct, double revenue, double tax,
        double amount, int round, double expectedSale, double expectedUnit)
    {
        // Arrange
        var product = new Product
        {
            Id = Guid.NewGuid(), GrossPrice = gross,
            IsProfitPercentage = isPct, Revenue = revenue, Tax = tax,
            Amount = amount, Round = round, Discounts = [], Suppliers = []
        };
        _handlerMock.Setup(h => h.GetListAsync(It.IsAny<List<Guid>>())).ReturnsAsync([product]);
        var service = CreateService();

        // Act
        var results = await service.GetListWithPricesAsync([]);

        // Assert
        results[0].SalePrice.Should().Be(expectedSale);
        results[0].UnitPrice.Should().Be(expectedUnit);
    }

    [Fact]
    public async Task GetListWithPricesAsync_AmountZero_UnitPriceIsZeroNotNaN()
    {
        // Arrange
        var product = new Product
        {
            Id = Guid.NewGuid(), GrossPrice = 1500, Revenue = 10,
            IsProfitPercentage = true, Tax = 1, Amount = 0, Round = 0,
            Discounts = [], Suppliers = []
        };
        _handlerMock.Setup(h => h.GetListAsync(It.IsAny<List<Guid>>())).ReturnsAsync([product]);
        var service = CreateService();

        // Act
        var results = await service.GetListWithPricesAsync([]);

        // Assert
        results[0].UnitPrice.Should().Be(0);
        double.IsNaN(results[0].UnitPrice).Should().BeFalse();
        results[0].SalePrice.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task GetListWithPricesAsync_GrossPriceZero_AllPricesZero()
    {
        // Arrange
        var product = new Product
        {
            Id = Guid.NewGuid(), GrossPrice = 0, Revenue = 10,
            IsProfitPercentage = true, Tax = 1, Amount = 5, Round = 0,
            Discounts = [], Suppliers = []
        };
        _handlerMock.Setup(h => h.GetListAsync(It.IsAny<List<Guid>>())).ReturnsAsync([product]);
        var service = CreateService();

        // Act
        var results = await service.GetListWithPricesAsync([]);

        // Assert
        results[0].GrossPrice.Should().Be(0);
        results[0].SalePrice.Should().Be(0);
        results[0].UnitPrice.Should().Be(0);
    }

    [Fact]
    public async Task GetAsync_ExistingId_ReturnsPriceCalculated()
    {
        // Arrange
        var id = Guid.NewGuid();
        var product = new Product
        {
            Id = id, GrossPrice = 1000, Revenue = 0, Tax = 0,
            Amount = 1, Round = 0, IsProfitPercentage = true, Discounts = [], Suppliers = []
        };
        _handlerMock.Setup(h => h.GetAsync(id)).ReturnsAsync(product);
        var service = CreateService();

        // Act
        var result = await service.GetAsync(id);

        // Assert
        result.Should().NotBeNull();
        result!.SalePrice.Should().Be(1000);
    }

    [Fact]
    public async Task GetAsync_NonExistentId_ReturnsNull()
    {
        // Arrange
        _handlerMock.Setup(h => h.GetAsync(It.IsAny<Guid>())).ReturnsAsync((Product?)null);
        var service = CreateService();

        // Act
        var result = await service.GetAsync(Guid.NewGuid());

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetListWithPricesAsync_TagFilter_OnlyMatchingProductsReturned()
    {
        // Arrange
        var tagId    = Guid.NewGuid();
        var products = new List<Product>
        {
            new() { Id = Guid.NewGuid(), GrossPrice = 100, Revenue = 0, Tax = 0, Amount = 1, Round = 0, IsProfitPercentage = true, Discounts = [], Suppliers = [] },
            new() { Id = Guid.NewGuid(), GrossPrice = 200, Revenue = 0, Tax = 0, Amount = 1, Round = 0, IsProfitPercentage = true, Discounts = [], Suppliers = [] }
        };
        _handlerMock.Setup(h => h.GetListAsync(new List<Guid> { tagId })).ReturnsAsync(products);
        var service = CreateService();

        // Act
        var results = await service.GetListWithPricesAsync([tagId]);

        // Assert
        results.Should().HaveCount(2);
    }

    // ─── The uniqueness override exists and forwards ───────────────────────────
    //
    // CanAddUpdateAsync defaults to `true` on BaseService, so a module that wants uniqueness and forgets
    // the override silently gets none — the compiler cannot catch it. This fact is that guard. Asserted
    // through AddAsync because the override is protected.
    [Fact]
    public async Task AddAsync_NameTaken_RefusedByTheGuard()
    {
        _handlerMock.Setup(h => h.CanAddUpdateAsync(It.IsAny<Product>())).ReturnsAsync(false);

        var result = await CreateService().AddAsync(new Product { Name = "Guantes" });

        result.Success.Should().BeFalse("the service must forward to the handler's CanAddUpdateAsync");
        result.Error.Should().Contain("producto");
        _handlerMock.Verify(h => h.AddAsync(It.IsAny<Product>()), Times.Never);
    }
}
