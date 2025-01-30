using Models;
using Models.Const;
using UnitOf;

namespace Library.Converters
{
    public class MassConverter : IConverter
    {
        private readonly Dictionary<string, Anything> _customAnything;
        
        public MassConverter()
        {
            _customAnything = new Dictionary<string, Anything>
            {
                {
                    UnitOfSymbol.Mass.Pounds, new Anything(UnitOfSymbol.Mass.Pounds, 1,
                        new Dictionary<object, double>
                        {
                            { UnitOfSymbol.Mass.Tablespoons, 57.987836278741 },
                            { UnitOfSymbol.Mass.Teaspoons, 173.96350883622 },
                            { UnitOfSymbol.Mass.Cups, 3.624239767851 }
                        })
                },
                {
                    UnitOfSymbol.Mass.Kilograms, new Anything(UnitOfSymbol.Mass.Kilograms, 1,
                        new Dictionary<object, double>
                        {
                            { UnitOfSymbol.Mass.Tablespoons, 128 },
                            { UnitOfSymbol.Mass.Teaspoons, 384.006144 },
                            { UnitOfSymbol.Mass.Cups, 8 }
                        })
                },
                {
                    UnitOfSymbol.Mass.Grams, new Anything(UnitOfSymbol.Mass.Grams, 1,
                        new Dictionary<object, double>
                        {
                            { UnitOfSymbol.Mass.Tablespoons, 0.127841295652 },
                            { UnitOfSymbol.Mass.Teaspoons, 0.383523886957 },
                            { UnitOfSymbol.Mass.Cups, 0.007990080979 }
                        })
                },
                {
                    UnitOfSymbol.Mass.Milligrams, new Anything(UnitOfSymbol.Mass.Milligrams, 1,
                        new Dictionary<object, double>
                        {
                            { UnitOfSymbol.Mass.Tablespoons, 0.00012784121 },
                            { UnitOfSymbol.Mass.Teaspoons, 0.000383523887 },
                            { UnitOfSymbol.Mass.Cups, 0.00000799017 }
                        })
                }
            };
        }
        public double ConvertNow(MaterialItem item, string toName, double amount)
        {
            var unitOf = new Mass();
            var fromName = item.UnitSymbol;
            
            if (fromName == toName)
                return amount;

            if(_customAnything.TryGetValue(fromName, out Anything customAnything))
            {
                if (customAnything.Contains(toName))
                {
                    return customAnything.ConvertNow(amount, fromName, toName);
                }
            }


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
}