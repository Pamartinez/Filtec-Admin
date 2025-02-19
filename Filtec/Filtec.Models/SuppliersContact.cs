using Prices.Calculation.Models.BaseItems;

namespace Filtec.Models
{
    public class SuppliersContact : BaseItem
    {
        public string Description { get; set; }
        public TimeSpan StartWorkingHours { get; set; }
        public TimeSpan EndWorkingHours { get; set; }
    }
}
