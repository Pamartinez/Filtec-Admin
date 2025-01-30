using Models;

namespace Library.Converters
{
    public interface IConverter
    {
        double ConvertNow(MaterialItem item, string fromName, double amount);
    }
}