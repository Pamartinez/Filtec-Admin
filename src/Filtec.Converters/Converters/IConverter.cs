namespace Filtec.Converters;

public interface IConverter
{
    double ConvertNow(string fromName, string toName, double amount);

    bool Supports(string symbol);
}
