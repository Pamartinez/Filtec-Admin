namespace Library;

public static class RoundingHelper
{
    public static decimal ToRoundUp(this decimal value, int decimalPlaces)
    {
        // Scale the value based on the desired decimal places
        var scale = (decimal)Math.Pow(10, decimalPlaces);

        // Use Math.Ceiling to round up and then scale back down
        return Math.Ceiling(value * scale) / scale;
    }

    public static double ToRoundUp(this double value, int decimalPlaces)
    {
        // Scale the value based on the desired decimal places
        var scale = Math.Pow(10, decimalPlaces);

        // Use Math.Ceiling to round up and then scale back down
        return Math.Ceiling(value * scale) / scale;
    }
}