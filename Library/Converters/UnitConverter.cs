using Models;

namespace Library.Converters
{
    public class UnitConverter : IConverter
    {
        public double ConvertNow(MaterialItem item, string fromName, double amount)
        {
            return amount;
        }
    }
}