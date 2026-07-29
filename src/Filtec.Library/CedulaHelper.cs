using System.Text.RegularExpressions;

namespace Filtec.Library;

/// <summary>
/// Formatting + validation for Costa Rica identity numbers used in the Empleados module.
/// Two accepted shapes:
///   - Nacional (física): "#-####-####"  — 9 digits grouped 1-4-4  (e.g. 1-0479-0037)
///   - DIMEX / residencia: "###-#########" — 11–12 digits grouped 3-rest (e.g. 155-815958029)
/// </summary>
public static class CedulaHelper
{
    /// <summary>Max digits a cédula can hold (DIMEX is 11–12).</summary>
    public const int MaxDigits = 12;

    private static readonly Regex NacionalPattern = new(@"^\d-\d{4}-\d{4}$", RegexOptions.Compiled);
    private static readonly Regex DimexPattern    = new(@"^\d{3}-\d{8,9}$",  RegexOptions.Compiled);

    /// <summary>Keeps only digits from the input, capped at <see cref="MaxDigits"/>.</summary>
    public static string StripDigits(string? value)
    {
        if (string.IsNullOrEmpty(value)) return string.Empty;

        var digits = new string(value.Where(char.IsDigit).ToArray());
        return digits.Length > MaxDigits ? digits[..MaxDigits] : digits;
    }

    /// <summary>
    /// Formats raw input into the dashed cédula shape. Group boundaries re-flow when the digit
    /// count crosses 9→10: ≤9 digits use the nacional 1-4-4 grouping, ≥10 digits use DIMEX 3-rest.
    /// </summary>
    public static string FormatCedula(string? value)
    {
        var d = StripDigits(value);
        if (d.Length == 0) return string.Empty;

        // DIMEX: 3-rest.
        if (d.Length >= 10)
            return $"{d[..3]}-{d[3..]}";

        // Nacional: 1-4-4, applied progressively as the user types.
        if (d.Length <= 1) return d;
        if (d.Length <= 5) return $"{d[..1]}-{d[1..]}";
        return $"{d[..1]}-{d[1..5]}-{d[5..]}";
    }

    /// <summary>True when the (formatted) value is a complete, valid nacional or DIMEX cédula.</summary>
    public static bool IsValidCedula(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return false;
        var v = value.Trim();
        return NacionalPattern.IsMatch(v) || DimexPattern.IsMatch(v);
    }
}
