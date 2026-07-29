using Filtec.Converters.Const;
using UnitOf;

namespace Filtec.Converters;

public class VolumeConverter : IConverter
{

    private static readonly HashSet<string> Supported = new(StringComparer.Ordinal)
    {
        UnitOfSymbol.Volume.Liters,
        UnitOfSymbol.Volume.Milliliter,
        UnitOfSymbol.Volume.Gallons,
        UnitOfSymbol.Volume.Tablespoons,
        UnitOfSymbol.Volume.Teaspoons,
        UnitOfSymbol.Volume.Cups,
        UnitOfSymbol.Volume.Drops,
        UnitOfSymbol.Volume.Ounces,
    };

    public bool Supports(string symbol) => symbol is not null && Supported.Contains(symbol);
    public double ConvertNow(string fromName, string toName, double amount)
    {
        var unitOf = new Volume();
            
        if (fromName == toName)
            return amount;
            
        switch (toName)
        {
            case UnitOfSymbol.Volume.Liters:
                unitOf.FromLiters(amount);
                break;
            case UnitOfSymbol.Volume.Milliliter:
                unitOf.FromMilliliters(amount);
                break;
            case UnitOfSymbol.Volume.Gallons:
                unitOf.FromGallonsUS(amount);
                break;
            case UnitOfSymbol.Volume.Ounces:
                unitOf.FromFluidOuncesUS(amount);
                break;
            case UnitOfSymbol.Volume.Tablespoons:
                unitOf.FromTablespoonsUS(amount);
                break;
            case UnitOfSymbol.Volume.Teaspoons:
                unitOf.FromTeaspoonsUS(amount);
                break;
            case UnitOfSymbol.Volume.Cups:
                unitOf.FromCupsUS(amount);
                break;
            case UnitOfSymbol.Volume.Drops:
                unitOf.FromDrops(amount);
                break;
        }

        switch (fromName)
        {
            case UnitOfSymbol.Volume.Liters:
                return unitOf.ToLiters();
            case UnitOfSymbol.Volume.Milliliter:
                return unitOf.ToMilliliters();
            case UnitOfSymbol.Volume.Gallons:
                return unitOf.ToGallonsUS();
            case UnitOfSymbol.Volume.Ounces:
                return unitOf.ToFluidOuncesUS();
            case UnitOfSymbol.Volume.Tablespoons:
                return unitOf.ToTablespoonsUS();
            case UnitOfSymbol.Volume.Teaspoons:
                return unitOf.ToTeaspoonsUS();
            case UnitOfSymbol.Volume.Cups:
                return unitOf.ToCupsUS();
            case UnitOfSymbol.Volume.Drops:
                return unitOf.ToDrops();
        }


        return 0;
    }
}