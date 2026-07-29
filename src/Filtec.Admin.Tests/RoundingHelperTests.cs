using Filtec.Library;

namespace Filtec.Admin.Tests;

public class RoundingHelperTests
{
    // ── double overload ──────────────────────────────────────────────────────

    [Theory]
    [InlineData(10.111, 2, 10.12)]   // user's example: fractional tail → ceiling
    [InlineData(10.119, 2, 10.12)]   // larger tail, same ceiling target
    [InlineData(10.10,  2, 10.10)]   // already exact → no bump (float-noise guard)
    [InlineData(0.1,    2, 0.10)]    // 0.1*100 float trap → must not become 0.11
    [InlineData(10.1,   0, 11.0)]    // ceiling to whole number
    [InlineData(10.0,   0, 10.0)]    // already whole → unchanged
    [InlineData(10.005, 2, 10.01)]   // tiny fractional tail → ceiling
    [InlineData(0.0,    2, 0.0)]     // zero → zero
    public void ToRoundUp_Double_ReturnsCorrectCeiling(double value, int places, double expected)
    {
        value.ToRoundUp(places).Should().Be(expected);
    }

    // ── decimal overload ─────────────────────────────────────────────────────

    [Theory]
    [InlineData("10.111", 2, "10.12")]
    [InlineData("10.10",  2, "10.10")]
    [InlineData("10.1",   0, "11")]
    [InlineData("10.0",   0, "10")]
    [InlineData("0.0",    2, "0.0")]
    public void ToRoundUp_Decimal_ReturnsCorrectCeiling(string valueStr, int places, string expectedStr)
    {
        var value    = decimal.Parse(valueStr);
        var expected = decimal.Parse(expectedStr);

        value.ToRoundUp(places).Should().Be(expected);
    }
}
