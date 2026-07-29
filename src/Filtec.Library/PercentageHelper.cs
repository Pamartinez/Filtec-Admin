namespace Filtec.Library;

public static class PercentageHelper
{
    // Percent in decimal form (0.10 = 10%) → "10%", (0.105 = 10.5%) → "10,5%"
    // Guard: very small positives that round to "0%" show as "0,01%"
    public static string FormatPercent(this double value)
    {
        if (value == 0) return "0%";
        var formatted = (value * 100).ToNumberFormat() + "%";
        return formatted == "0%" && value > 0 ? "0,01%" : formatted;
    }
}
