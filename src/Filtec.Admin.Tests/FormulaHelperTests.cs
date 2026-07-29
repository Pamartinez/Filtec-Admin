using Filtec.Models;
using Filtec.Services;

namespace Filtec.Admin.Tests;

public class FormulaHelperTests
{
    [Theory]
    [InlineData(1000, true,  0.10, 0.01, 2, 0, 1111, 556)]   // percentage revenue + tax, 2 units
    [InlineData(1000, false, 200,  0,    1, 0, 1200, 1200)]  // flat revenue, no tax, 1 unit
    [InlineData(500,  true,  0,    0.05, 1, 0, 525,  525)]   // zero revenue, tax only
    [InlineData(1000, true,  0.20, 0,    1, 0, 1200, 1200)]  // percentage, no tax
    public void SetCalculatePrices_VariousInputs_CorrectSalePriceAndUnitPrice(
        double gross, bool isPct, double revenue, double tax,
        double amount, int round, double expectedSale, double expectedUnit)
    {
        // Arrange
        var product = new Product
        {
            GrossPrice = gross, IsProfitPercentage = isPct,
            Revenue = revenue, Tax = tax, Amount = amount, Round = round,
            Discounts = []
        };

        // Act
        product.SetCalculatePrices();

        // Assert
        product.SalePrice.Should().Be(expectedSale);
        product.UnitPrice.Should().Be(expectedUnit);
    }

    [Fact]
    public void SetCalculatePrices_AmountZero_UnitPriceIsZeroNotException()
    {
        // Arrange
        var product = new Product
        {
            GrossPrice = 1000, Revenue = 10, IsProfitPercentage = true,
            Tax = 1, Amount = 0, Round = 0, Discounts = []
        };

        // Act
        var act = () => product.SetCalculatePrices();

        // Assert
        act.Should().NotThrow();
        product.UnitPrice.Should().Be(0);
        product.SalePrice.Should().BeGreaterThan(0);
    }

    [Theory]
    [InlineData(1000, 0.10, 0, 900)]   // 10% discount
    [InlineData(1000, 0.15, 0, 850)]   // 15% discount
    [InlineData(1000, 0,    0, 1000)]  // 0% = full price pass-through
    public void CalculatePriceDiscount_VariousDiscounts_CorrectDiscountedPrice(
        double unitPrice, double discountPct, int round, double expectedPrice)
    {
        // Arrange
        var discount = new DiscountItem { Discount = discountPct };

        // Act
        discount.CalculatePriceDiscount(round, unitPrice);

        // Assert
        discount.Price.Should().Be(expectedPrice);
    }

    [Fact]
    public void CalculatePriceDiscount_HundredPercentDiscount_PriceIsZero()
    {
        // Arrange
        var discount = new DiscountItem { Discount = 1.0 };

        // Act
        discount.CalculatePriceDiscount(round: 0, unitPrice: 1500);

        // Assert
        discount.Price.Should().Be(0);
    }

    [Theory]
    [InlineData(1000, 0.10, 2, 900)]  // already exact — rounding has no effect
    [InlineData(333,  0.10, 0, 300)]  // 333 × 0.90 = 299.7 → ceiling to whole = 300
    public void CalculatePriceDiscount_WithRounding_PriceRoundedCorrectly(
        double unitPrice, double discountPct, int round, double expectedPrice)
    {
        // Arrange
        var discount = new DiscountItem { Discount = discountPct };

        // Act
        discount.CalculatePriceDiscount(round, unitPrice);

        // Assert
        discount.Price.Should().Be(expectedPrice);
    }

    [Fact]
    public void SetCalculatePrices_WithDiscounts_AllDiscountTierPricesComputed()
    {
        // Arrange — product with two discount tiers (1–10 units and 11–∞)
        var product = new Product
        {
            GrossPrice = 1000, Revenue = 0, Tax = 0,
            Amount = 1, Round = 0, IsProfitPercentage = true,
            Discounts =
            [
                new DiscountItem { FromQuantity = 1,  ToQuantity = 10, Discount = 0.05 },
                new DiscountItem { FromQuantity = 11, ToQuantity = null, Discount = 0.10 },
            ]
        };

        // Act
        product.SetCalculatePrices();

        // Assert — unit price 1000; tiers should be 950 and 900
        product.Discounts[0].Price.Should().Be(950);
        product.Discounts[1].Price.Should().Be(900);
    }

    [Fact]
    public void SetCalculatePrices_WithOpenEndedDiscount_DiscountPriceComputed()
    {
        // Arrange — open-ended range: no upper limit (ToQuantity = null)
        var product = new Product
        {
            GrossPrice = 2000, Revenue = 0, Tax = 0,
            Amount = 1, Round = 0, IsProfitPercentage = true,
            Discounts = [ new DiscountItem { FromQuantity = 1, ToQuantity = null, Discount = 0.20 } ]
        };

        // Act
        product.SetCalculatePrices();

        // Assert — 20% off 2000 = 1600
        product.Discounts[0].Price.Should().Be(1600);
    }

    // ── ApplyFactor: backs the "Calcular Precio" popup (new price = cost × factor) ──

    [Theory]
    [InlineData(500,  2.5, 1250)]   // QA scenario: ₡500 × 2.5 = ₡1,250
    [InlineData(200,  1,   200)]    // factor 1 = identity (new price == base cost)
    [InlineData(1000, 0,   0)]      // factor 0 = zero price
    [InlineData(200,  0.5, 100)]    // fractional factor halves the cost
    [InlineData(0,    2.5, 0)]      // zero cost stays zero regardless of factor
    [InlineData(150,  3,   450)]    // whole-number multiple
    public void ApplyFactor_MultipliesCostByFactor(double cost, double factor, double expected)
    {
        // Act
        var result = FormulaHelper.ApplyFactor(cost, factor);

        // Assert
        result.Should().Be(expected);
    }

    [Fact]
    public void ApplyFactor_DecimalCostAndFactor_ComputesProduct()
    {
        // Arrange — a non-round cost with a fractional factor
        // Act
        var result = FormulaHelper.ApplyFactor(cost: 199.99, factor: 1.5);

        // Assert
        result.Should().BeApproximately(299.985, 0.0001);
    }
}
