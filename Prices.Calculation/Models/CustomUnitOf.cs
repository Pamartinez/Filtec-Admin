namespace Prices.Calculation.Models
{
    public class CustomUnitOf
    {
        public CustomUnitOf(string name, string unit, bool isCustomUnit= false) 
        {
            Name = name;
            Unit = unit;
            IsCustomUnit = isCustomUnit;
        }
       
        public string Name { get; internal set; }
        public string Unit { get; internal set; }

        public bool IsCustomUnit { get; internal set; }
    }
}