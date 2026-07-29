using Filtec.Converters;
using Filtec.Models;
using Filtec.Services.Interface;

namespace Filtec.Services;

internal class ConverterService : IConverterService
{
    private readonly Dictionary<string, IConverter> _converters = new()
    {
        { Filtec.Converters.Const.UnitOf.Mass, new MassConverter() },
        { Filtec.Converters.Const.UnitOf.Volume, new VolumeConverter() },
        { Filtec.Converters.Const.UnitOf.Units, new UnitConverter() }
    };

    public decimal? GetPriceOfIngredient(Material item, string toName, decimal amount)
    {
        var converted = Convert(item, toName, (double)amount);
        return converted is null ? null : (decimal)converted * (decimal)item.PriceByUnit;
    }

    public double? GetPriceOfIngredient(Material item, string toName, double amount)
    {
        var converted = Convert(item, toName, amount);
        return converted is null ? null : converted * item.PriceByUnit;
    }

    private double? Convert(Material item, string toName, double amount)
    {
        if (item is null || !_converters.TryGetValue(item.UnitOf ?? "", out var converter))
            return null;

        if (!converter.Supports(item.UnitSymbol) || !converter.Supports(toName))
            return null;

        return converter.ConvertNow(item.UnitSymbol, toName, amount);
    }
}
