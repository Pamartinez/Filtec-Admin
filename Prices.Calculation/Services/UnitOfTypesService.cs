using Converters.Const;
using Prices.Calculation.Models;
using Services.Interface;
namespace Services
{
    public class UnitOfTypesService: IUnitOfTypesService
    {
        private readonly Dictionary<string, string> _types = new()
        {
            { Converters.Const.UnitOf.Mass, Resources.Resources.Mass },
            { Converters.Const.UnitOf.Volume, Resources.Resources.Volume },
            { Converters.Const.UnitOf.Units, Resources.Resources.Units }
        };

        private readonly Dictionary<string, Dictionary<string, string>> _typeSymbols;

        public UnitOfTypesService()
        {
            _typeSymbols = new Dictionary<string, Dictionary<string, string>>();

            var mass = new Dictionary<string, string>
            {
                { UnitOfSymbol.Mass.Kilograms, Resources.Resources.Kilograms },
                { UnitOfSymbol.Mass.Milligrams, Resources.Resources.Milligrams },
                { UnitOfSymbol.Mass.Pounds,  Resources.Resources.Pounds },
                { UnitOfSymbol.Mass.Grams, Resources.Resources.Grams },
                { UnitOfSymbol.Mass.Tablespoons,  Resources.Resources.Tablespoons },
                { UnitOfSymbol.Mass.Teaspoons,  Resources.Resources.Teaspoons },
                { UnitOfSymbol.Mass.Cups, Resources.Resources.Cups }
            };

            _typeSymbols.Add(Converters.Const.UnitOf.Mass, mass);

            var volume = new Dictionary<string, string>
            {
                { UnitOfSymbol.Volume.Liters, Resources.Resources.Liters },
                { UnitOfSymbol.Volume.Milliliter, Resources.Resources.Milliliter},
                { UnitOfSymbol.Volume.Gallons, Resources.Resources.Gallons },
                { UnitOfSymbol.Volume.Tablespoons, Resources.Resources.Tablespoons },
                { UnitOfSymbol.Volume.Teaspoons, Resources.Resources.Teaspoons  },
                { UnitOfSymbol.Volume.Cups, Resources.Resources.Cups },
                { UnitOfSymbol.Volume.Drops, Resources.Resources.Drops }
            };

            _typeSymbols.Add(Converters.Const.UnitOf.Volume, volume);

            var units = new Dictionary<string, string>
            {
                { UnitOfSymbol.Unit.Units, Resources.Resources.Units}
            };

            _typeSymbols.Add(Converters.Const.UnitOf.Units, units);


        }

        public string GetUnitOfSymbolDisplayName(IProduct product)
        {
            return _typeSymbols.TryGetValue(product.UnitOf, out var unitType) && unitType.TryGetValue(product.UnitSymbol, out var name) ? name : string.Empty;
        }

        public string GetUnitOfSymbolDisplayName(string unitOf, string unitOfSymbol)
        {
            return _typeSymbols.TryGetValue(unitOf, out var unitType) && unitType.TryGetValue(unitOfSymbol, out var name) ? name : string.Empty;
        }

        public Dictionary<string, string> GetUnitTypes()
        {
            return _types;
        }
        public Dictionary<string, Dictionary<string, string>> GetUnitTypesSymbols ()
        {
            return _typeSymbols;
        }
    }
}
