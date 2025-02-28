using Converters.Converters;
using Filtec.Models;
using Filtec.Services.Interface;
using Library;

namespace Filtec.Services;

internal class ConverterService : IConverterService
{
    private readonly Dictionary<string, IConverter> _converters = new()
    {
        { Converters.Const.UnitOf.Mass, new MassConverter() },
        { Converters.Const.UnitOf.Volume, new VolumeConverter() },
        { Converters.Const.UnitOf.Units, new UnitConverter() }
    };

    public decimal GetPriceOfIngredient(Material item, string toName, decimal amount)
    {
        var converter = _converters[item.UnitOf];
        var newAmount = converter.ConvertNow(item.UnitSymbol, toName, amount.ToType<double>());
        var price = newAmount.ToType<decimal>() * item.PriceByUnit.ToType<decimal>();
        return price;
    }

    public double GetPriceOfIngredient(Material item, string toName, double amount)
    {
        var converter = _converters[item.UnitOf];
        var newAmount = converter.ConvertNow(item.UnitSymbol, toName, amount);
        var price = newAmount * item.PriceByUnit;
        return price;
    }
}