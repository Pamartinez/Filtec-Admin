using Filtec.Converters;
using Filtec.Models;
using Filtec.Services;

namespace Filtec.Admin.Tests;

// Convention: ConvertNow(fromUnit, toUnit, amount)
//   amount  = quantity measured in toUnit
//   returns = that same quantity expressed in fromUnit
//
// Example: ConvertNow("KG", "G", 500) = 0.5
//   → "500 grams expressed in kilograms = 0.5 KG"
//   ConverterService uses this to get the ingredient cost:
//   newAmount(KG) × pricePerKG = ingredient cost

public class ConverterServiceTests
{
    // ─── MassConverter ────────────────────────────────────────────────────────

    [Fact]
    public void MassConverter_SameUnit_ReturnsOriginalAmount()
    {
        // Arrange
        var converter = new MassConverter();

        // Act
        var result = converter.ConvertNow("KG", "KG", 5);

        // Assert
        result.Should().Be(5);
    }

    [Theory]
    [InlineData("KG", "G",    1000, 1)]       // 1000 G = 1 KG
    [InlineData("KG", "G",    500,  0.5)]     // 500 G = 0.5 KG
    [InlineData("KG", "LB",   2.20462, 1)]    // 2.20462 LB = 1 KG
    public void MassConverter_CrossUnit_CorrectConversion(
        string from, string to, double amount, double expected)
    {
        // Arrange
        var converter = new MassConverter();

        // Act
        var result = converter.ConvertNow(from, to, amount);

        // Assert
        result.Should().BeApproximately(expected, 0.001);
    }

    [Theory]
    [InlineData("KG", "TBSP",  128,        1)]   // 128 TBSP = 1 KG
    [InlineData("KG", "TBSP",  64,         0.5)] // 64 TBSP = 0.5 KG
    [InlineData("KG", "TSP",   384.006144, 1)]   // 384.006144 TSP = 1 KG
    public void MassConverter_CustomKitchenUnits_CorrectConversion(
        string from, string to, double amount, double expected)
    {
        // Arrange
        var converter = new MassConverter();

        // Act
        var result = converter.ConvertNow(from, to, amount);

        // Assert
        result.Should().BeApproximately(expected, 0.001);
    }

    // ─── VolumeConverter ──────────────────────────────────────────────────────

    [Fact]
    public void VolumeConverter_SameUnit_ReturnsOriginalAmount()
    {
        // Arrange
        var converter = new VolumeConverter();

        // Act
        var result = converter.ConvertNow("L", "L", 3);

        // Assert
        result.Should().Be(3);
    }

    [Theory]
    [InlineData("L",  "ML",    1000,   1)]      // 1000 ML = 1 L
    [InlineData("L",  "ML",    500,    0.5)]    // 500 ML = 0.5 L
    [InlineData("L",  "GALUS", 0.2642, 1)]      // 0.2642 US gal ≈ 1 L
    public void VolumeConverter_CrossUnit_CorrectConversion(
        string from, string to, double amount, double expected)
    {
        // Arrange
        var converter = new VolumeConverter();

        // Act
        var result = converter.ConvertNow(from, to, amount);

        // Assert
        result.Should().BeApproximately(expected, 0.01);
    }

    // ─── UnitConverter ────────────────────────────────────────────────────────

    [Theory]
    [InlineData(1)]
    [InlineData(10)]
    [InlineData(0.5)]
    public void UnitConverter_AnyConversion_ReturnsSameAmount(double amount)
    {
        // Arrange
        var converter = new UnitConverter();

        // Act
        var result = converter.ConvertNow("UNIT", "UNIT", amount);

        // Assert
        result.Should().Be(amount);
    }

    // ─── Supports ─────────────────────────────────────────────────────────────

    [Theory]
    [InlineData("KG", true)]
    [InlineData("G", true)]
    [InlineData("LB", true)]
    [InlineData("L", false)]
    [InlineData("ML", false)]
    [InlineData("NOPE", false)]
    [InlineData("", false)]
    public void MassConverter_Supports_OnlyMassSymbols(string symbol, bool expected)
    {
        new MassConverter().Supports(symbol).Should().Be(expected);
    }

    [Theory]
    [InlineData("L", true)]
    [InlineData("ML", true)]
    [InlineData("GALUS", true)]
    [InlineData("KG", false)]
    [InlineData("NOPE", false)]
    public void VolumeConverter_Supports_OnlyVolumeSymbols(string symbol, bool expected)
    {
        new VolumeConverter().Supports(symbol).Should().Be(expected);
    }

    [Fact]
    public void UnitConverter_Supports_Anything()
    {
        new UnitConverter().Supports("WHATEVER").Should().BeTrue();
    }

    // ─── ConverterService refuses instead of guessing ─────────────────────────

    private static Material Mat(string unitOf, string symbol, double amount = 10, double price = 1000)
        => new() { UnitOf = unitOf, UnitSymbol = symbol, Amount = amount, Price = price };

    [Fact]
    public void GetPriceOfIngredient_SameFamily_PricesTheConvertedAmount()
    {
        var service = new ConverterService();

        // 10 KG at 1000 total => 100 per KG. 500 G expressed in KG is 0.5 => 50.
        service.GetPriceOfIngredient(Mat("Mass", "KG"), "G", 500d)
            .Should().BeApproximately(50d, 0.001);
    }

    [Fact]
    public void GetPriceOfIngredient_CrossFamily_ReturnsNull()
    {
        var service = new ConverterService();

        service.GetPriceOfIngredient(Mat("Volume", "L", 200, 6900), "KG", 25d).Should().BeNull();
        service.GetPriceOfIngredient(Mat("Mass", "KG"), "L", 5d).Should().BeNull();
    }

    [Fact]
    public void GetPriceOfIngredient_UnknownSymbol_ReturnsNullRatherThanZero()
    {
        var service = new ConverterService();

        service.GetPriceOfIngredient(Mat("Mass", "KG"), "TYPO", 5d).Should().BeNull();
        service.GetPriceOfIngredient(Mat("Mass", "TYPO"), "KG", 5d).Should().BeNull();
    }

    [Fact]
    public void GetPriceOfIngredient_UnknownUnitFamily_ReturnsNullRatherThanThrowing()
    {
        var service = new ConverterService();

        service.GetPriceOfIngredient(Mat("Peso", "KG"), "KG", 5d).Should().BeNull();
        service.GetPriceOfIngredient(Mat("", "KG"), "KG", 5d).Should().BeNull();
        service.GetPriceOfIngredient(Mat(null!, "KG"), "KG", 5d).Should().BeNull();
    }

    [Fact]
    public void GetPriceOfIngredient_DecimalOverload_BehavesTheSame()
    {
        var service = new ConverterService();

        service.GetPriceOfIngredient(Mat("Mass", "KG"), "G", 500m).Should().NotBeNull();
        service.GetPriceOfIngredient(Mat("Mass", "KG"), "L", 500m).Should().BeNull();
    }

    [Fact]
    public void GetPriceOfIngredient_UnitsFamily_IgnoresSymbolsEntirely()
    {
        var service = new ConverterService();

        // UnitConverter is the identity function: a "Units" item is counted, not measured.
        service.GetPriceOfIngredient(Mat("Units", "UNIT", 100, 3500), "ANY", 10d)
            .Should().BeApproximately(350d, 0.001);
    }
}
