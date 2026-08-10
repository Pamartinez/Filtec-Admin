using Filtec.Converters.Const;
using UnitOf;

namespace Filtec.Converters;

public class MassConverter : IConverter
{

    // No Tablespoons/Teaspoons/Cups: converting a volume to a mass needs a density, which the product
    // does not do (doc/39 §15.13). They stay under Volumen.
    private static readonly HashSet<string> Supported = new(StringComparer.Ordinal)
    {
        UnitOfSymbol.Mass.Kilograms,
        UnitOfSymbol.Mass.Milligrams,
        UnitOfSymbol.Mass.Pounds,
        UnitOfSymbol.Mass.Grams,
        UnitOfSymbol.Mass.Ounces,
    };

    public bool Supports(string symbol) => symbol is not null && Supported.Contains(symbol);

    public double ConvertNow(string fromName, string toName, double amount)
    {
        var unitOf = new Mass();

        if (fromName == toName)
            return amount;

        switch (toName)
        {
            case UnitOfSymbol.Mass.Kilograms:
                unitOf.FromKilograms(amount);
                break;
            case UnitOfSymbol.Mass.Milligrams:
                unitOf.FromMilligrams(amount);
                break;
            case UnitOfSymbol.Mass.Pounds:
                unitOf.FromPounds(amount);
                break;
            case UnitOfSymbol.Mass.Grams:
                unitOf.FromGrams(amount);
                break;
            case UnitOfSymbol.Mass.Ounces:
                unitOf.FromOuncesUS(amount);
                break;
        }

        switch (fromName)
        {
            case UnitOfSymbol.Mass.Kilograms:
                return unitOf.ToKilograms();
            case UnitOfSymbol.Mass.Milligrams:
                return unitOf.ToMilligrams();
            case UnitOfSymbol.Mass.Pounds:
                return unitOf.ToPounds();
            case UnitOfSymbol.Mass.Grams:
                return unitOf.ToGrams();
            case UnitOfSymbol.Mass.Ounces:
                return unitOf.ToOuncesUS();
        }

        return 0;
    }
}