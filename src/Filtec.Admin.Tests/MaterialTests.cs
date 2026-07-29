using Filtec.Library;
using Filtec.Models;

namespace Filtec.Admin.Tests;

public class MaterialTests
{
    [Fact]
    public void PriceByUnit_NormalAmount_DividesPriceByAmount()
    {
        new Material { Price = 12000, Amount = 20 }.PriceByUnit.Should().Be(600);
    }

    [Fact]
    public void PriceByUnit_ZeroAmount_ReturnsZeroInsteadOfInfinity()
    {
        // Price / 0 is double.Infinity, which flowed through the converter into every fórmula cost and
        // sale price, and then threw OverflowException on the decimal cast inside ToRoundUp. The
        // modal's [Range(0.001, …)] is a UI rule only — rows written straight to the file or the DB
        // reach this property too.
        var material = new Material { Price = 12000, Amount = 0 };

        material.PriceByUnit.Should().Be(0);
        double.IsInfinity(material.PriceByUnit).Should().BeFalse();
    }

    [Fact]
    public void PriceByUnit_ZeroAmount_NoLongerOverflowsTheRoundingHelper()
    {
        // The concrete crash: ToRoundUp casts to decimal, and (decimal)double.PositiveInfinity throws.
        var material = new Material { Price = 12000, Amount = 0 };

        var act = () => ((decimal)material.PriceByUnit).ToRoundUp(2);

        act.Should().NotThrow<OverflowException>();
    }
}
