namespace Filtec.Converters;

public class UnitConverter : IConverter
{
    public double ConvertNow(string fromName, string toName, double amount)
    {
        return amount;
    }

    public bool Supports(string symbol) => true;
}