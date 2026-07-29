namespace Filtec.Library;

public static class RoundingHelper
{
    public static decimal ToRoundUp(this decimal value, int decimalPlaces)
    {
        var scale = (decimal)Math.Pow(10, decimalPlaces);
        return Math.Ceiling(value * scale) / scale;
    }

    public static double ToRoundUp(this double value, int decimalPlaces)
    {
        var scale = (decimal)Math.Pow(10, decimalPlaces);
        return (double)(Math.Ceiling((decimal)value * scale) / scale);
    }
}