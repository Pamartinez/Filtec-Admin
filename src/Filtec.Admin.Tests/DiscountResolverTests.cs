using Filtec.Models;

namespace Filtec.Admin.Tests;

/// <summary>
/// <c>FormulaHelper.ResolveForQuantity</c> — picking the tier that applies to an order quantity.
/// <para>
/// The tiers were stored, displayed and exported for the whole life of the app without anything ever
/// using them to price an order. These facts pin the boundary semantics before a caller depends on
/// them: <c>FromQuantity</c> is a count of items, both ends are inclusive, and a null <c>ToQuantity</c>
/// is the open top tier.
/// </para>
/// </summary>
public class DiscountResolverTests
{
    /// <summary>1–10 at 0 %, 11–50 at 5 %, 51+ at 10 % — the shape the QA dataset seeds.</summary>
    private static List<DiscountItem> Tiers() =>
    [
        new() { FromQuantity = 1,  ToQuantity = 10,   Discount = 0.00, Price = 100 },
        new() { FromQuantity = 11, ToQuantity = 50,   Discount = 0.05, Price = 95  },
        new() { FromQuantity = 51, ToQuantity = null, Discount = 0.10, Price = 90  },
    ];

    [Theory]
    [InlineData(1, 100)]    // lower bound of the first tier
    [InlineData(10, 100)]   // upper bound is inclusive
    [InlineData(11, 95)]    // first quantity in the next tier
    [InlineData(50, 95)]
    [InlineData(51, 90)]
    [InlineData(9_999, 90)] // the open-ended tier has no ceiling
    public void ResolveForQuantity_PicksTheTierContainingTheQuantity(int quantity, double expectedPrice)
    {
        // Act
        var tier = Tiers().ResolveForQuantity(quantity);

        // Assert
        tier.Should().NotBeNull();
        tier!.Price.Should().Be(expectedPrice);
    }

    [Fact]
    public void ResolveForQuantity_ReturnsNull_WhenTheQuantityIsBelowEveryTier()
    {
        // Arrange — the lowest tier starts at 5, so 4 is not covered.
        List<DiscountItem> tiers = [new() { FromQuantity = 5, ToQuantity = null, Discount = 0.1, Price = 90 }];

        // Act + Assert — null means "no tier", which the caller reads as the undiscounted price.
        tiers.ResolveForQuantity(4).Should().BeNull();
    }

    [Fact]
    public void ResolveForQuantity_ReturnsNull_WhenThereAreNoTiersOrTheQuantityIsNotPositive()
    {
        new List<DiscountItem>().ResolveForQuantity(5).Should().BeNull();
        ((List<DiscountItem>?)null).ResolveForQuantity(5).Should().BeNull();
        Tiers().ResolveForQuantity(0).Should().BeNull();
        Tiers().ResolveForQuantity(-1).Should().BeNull();
    }

    [Fact]
    public void ResolveForQuantity_IgnoresTheOrderTheTiersAreStoredIn()
    {
        // Arrange — DiscountTable sorts on save, but nothing guarantees an older row's order.
        var shuffled = Tiers().AsEnumerable().Reverse().ToList();

        // Act + Assert
        shuffled.ResolveForQuantity(11)!.Price.Should().Be(95);
    }

    [Fact]
    public void ResolveForQuantity_PrefersTheMoreSpecificTier_WhenTwoOverlap()
    {
        // Arrange — DiscountTable refuses overlaps now, so this can only come from a row saved before
        // that rule. The higher FromQuantity is the more specific of the two.
        List<DiscountItem> overlapping =
        [
            new() { FromQuantity = 1,  ToQuantity = 100, Discount = 0.02, Price = 98 },
            new() { FromQuantity = 50, ToQuantity = 100, Discount = 0.10, Price = 90 },
        ];

        // Act + Assert
        overlapping.ResolveForQuantity(60)!.Price.Should().Be(90);
        overlapping.ResolveForQuantity(10)!.Price.Should().Be(98);
    }

    [Fact]
    public void UnitPriceForQuantity_FallsBackToTheUndiscountedPrice_WhenNoTierApplies()
    {
        // Arrange
        List<DiscountItem> tiers = [new() { FromQuantity = 10, ToQuantity = null, Discount = 0.1, Price = 90 }];

        // Act + Assert
        tiers.UnitPriceForQuantity(20, undiscountedUnitPrice: 100).Should().Be(90);
        tiers.UnitPriceForQuantity(2,  undiscountedUnitPrice: 100).Should().Be(100);
    }

    [Fact]
    public void UnitPriceForQuantity_UsesTheTierPrice_WhichRequiresPricesToHaveBeenCalculated()
    {
        // Arrange — a tier straight from the DB has Discount set but Price still 0, because Price is
        // derived and stored nowhere. Documented here so a caller does not read 0 as "free".
        List<DiscountItem> fromDb = [new() { FromQuantity = 1, ToQuantity = null, Discount = 0.10 }];

        // Act
        var before = fromDb.UnitPriceForQuantity(5, undiscountedUnitPrice: 100);

        // Assert
        before.Should().Be(0, "SetCalculatePrices has not run, so Price is still its default");

        // Act — the same list once the prices have been computed.
        fromDb[0].CalculatePriceDiscount(round: 2, unitPrice: 100);

        // Assert
        fromDb.UnitPriceForQuantity(5, undiscountedUnitPrice: 100).Should().Be(90);
    }
}
