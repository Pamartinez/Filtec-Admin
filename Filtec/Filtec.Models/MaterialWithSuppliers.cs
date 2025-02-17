using System.Text.Json.Serialization;

namespace Filtec.Models
{
    public class MaterialWithSuppliers: Prices.Calculation.Models.Material
    {
        [JsonIgnore]
        public int SuppliersCount { get; set; }
        public List<Guid> Suppliers { get; set; }
    }
}
