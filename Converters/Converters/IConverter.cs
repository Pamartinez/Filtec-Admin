namespace Converters.Converters
{
    public interface IConverter
    {
        double ConvertNow(string fromName, string toName, double amount);
    }
}