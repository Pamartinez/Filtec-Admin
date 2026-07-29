using Filtec.Library;

namespace Filtec.Admin.Tests;

public class CedulaHelperTests
{
    // ── StripDigits ──────────────────────────────────────────────────────────

    [Theory]
    [InlineData("1-0479-0037", "104790037")]
    [InlineData("155-815958029", "155815958029")]
    [InlineData("abc1-2x", "12")]
    [InlineData("", "")]
    [InlineData(null, "")]
    public void StripDigits_KeepsDigitsOnly(string? input, string expected)
    {
        CedulaHelper.StripDigits(input).Should().Be(expected);
    }

    [Fact]
    public void StripDigits_CapsAtTwelveDigits()
    {
        CedulaHelper.StripDigits("1234567890123456").Should().Be("123456789012");
    }

    // ── FormatCedula ─────────────────────────────────────────────────────────

    [Theory]
    [InlineData("104790037", "1-0479-0037")]   // nacional, full
    [InlineData("50376246", "5-0376-246")]      // nacional, 8 digits (progressive)
    [InlineData("155815958029", "155-815958029")] // DIMEX, 12 digits
    [InlineData("15581577040", "155-81577040")]  // DIMEX, 11 digits
    public void FormatCedula_GroupsByLength(string digits, string expected)
    {
        CedulaHelper.FormatCedula(digits).Should().Be(expected);
    }

    [Theory]
    [InlineData("1", "1")]
    [InlineData("10", "1-0")]
    [InlineData("104", "1-04")]
    [InlineData("10479", "1-0479")]
    [InlineData("104790", "1-0479-0")]
    public void FormatCedula_NacionalReflowsWhileTyping(string digits, string expected)
    {
        CedulaHelper.FormatCedula(digits).Should().Be(expected);
    }

    [Fact]
    public void FormatCedula_ReflowsFromNacionalToDimexAtTenDigits()
    {
        // 9 digits → nacional grouping
        CedulaHelper.FormatCedula("123456789").Should().Be("1-2345-6789");
        // 10th digit → DIMEX grouping
        CedulaHelper.FormatCedula("1234567890").Should().Be("123-4567890");
    }

    [Fact]
    public void FormatCedula_EmptyStaysEmpty()
    {
        CedulaHelper.FormatCedula("").Should().BeEmpty();
        CedulaHelper.FormatCedula(null).Should().BeEmpty();
    }

    // ── IsValidCedula ────────────────────────────────────────────────────────

    [Theory]
    [InlineData("1-0479-0037")]
    [InlineData("5-0376-0246")]
    [InlineData("155-815958029")]  // 12-digit DIMEX
    [InlineData("155-81577040")]   // 11-digit DIMEX
    public void IsValidCedula_AcceptsValidShapes(string value)
    {
        CedulaHelper.IsValidCedula(value).Should().BeTrue();
    }

    [Theory]
    [InlineData("10479-0037")]     // missing first dash
    [InlineData("1-047-0037")]     // middle group too short
    [InlineData("1-0479-003")]     // last group too short
    [InlineData("155-8159")]       // DIMEX too short
    [InlineData("A-0479-0037")]    // letters
    [InlineData("104790037")]      // no dashes
    [InlineData("")]
    [InlineData(null)]
    public void IsValidCedula_RejectsInvalid(string? value)
    {
        CedulaHelper.IsValidCedula(value).Should().BeFalse();
    }
}
