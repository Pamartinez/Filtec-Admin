using Models;
using Models.Const;
using UnitOf;

namespace Library.Converters
{
    public class VolumeConverter : IConverter
    {
        public double ConvertNow(MaterialItem item, string fromName, double amount)
        {
            var unitOf = new Volume();
            var toName = item.UnitSymbol;
            
            if (fromName == toName)
                return amount;
            
            switch (fromName)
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

            switch (toName)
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
}