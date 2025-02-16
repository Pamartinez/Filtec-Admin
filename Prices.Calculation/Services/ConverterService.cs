using Converters.Converters;
using Services.Interface;
using Library;
using Prices.Calculation.Models;

namespace Services
{
    internal class ConverterService : IConverterService
    {
        private readonly Dictionary<string, IConverter> _converters;

        public ConverterService()
        {
            _converters = new Dictionary<string, IConverter>
            {
                { Converters.Const.UnitOf.Mass, new MassConverter() },
                { Converters.Const.UnitOf.Volume, new VolumeConverter() },
                { Converters.Const.UnitOf.Units, new UnitConverter() }
            };
        }

        public decimal GetPriceOfIngredient(Material item, string toName, decimal amount)
        {
            var converter = _converters[item.UnitOf];
            var newAmount = converter.ConvertNow(item.UnitSymbol, toName, amount.ToType<double>());
            var price = newAmount.ToType<decimal>() * item.PriceByUnit;
            return price;
        }
    }
}
