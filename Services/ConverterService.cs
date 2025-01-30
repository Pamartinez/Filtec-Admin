using Library;
using Library.Converters;
using Models;
using Services.Interface;

namespace Services
{
    internal class ConverterService : IConverterService
    {
        private readonly Dictionary<string, IConverter> _converters;

        public ConverterService()
        {
            _converters = new Dictionary<string, IConverter>
            {
                { Models.Const.UnitOf.Mass, new MassConverter() },
                { Models.Const.UnitOf.Volume, new VolumeConverter() },
                { Models.Const.UnitOf.Units, new UnitConverter() }
            };
        }

        public decimal GetPriceOfIngredient(MaterialItem item, string fromName, decimal amount)
        {
            var converter = _converters[item.UnitOf];
            var newAmount = converter.ConvertNow(item, fromName, amount.ToType<double>());
            var price = newAmount.ToType<decimal>() * item.PriceByUnit;
            return price;
        }
    }
}
