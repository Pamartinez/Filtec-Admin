using Models.BaseItems;
using System.Text.Json.Serialization;

namespace Models
{
    public class Formula : BaseItemWithTags, IProducto
    {
        public int Round { get; set; }
        public decimal Ganancia { get; set; }
        public bool IsGananciaPorcentaje { get; set; }
        public int Cantidad { get; set; }
        public decimal Impuesto { get; set; }
        public string UnitSymbol { get; set; }
        public string UnitOf { get; set; }

        [JsonIgnore]
        public decimal PrecioBruto { get; set; }

        [JsonIgnore]
        public decimal PrecioVenta { get; set; }

        [JsonIgnore]
        public decimal PrecioPorUnidad { get; set; }
        public List<Producto> Productos { get; set; } = [];
        public List<DescuentoItem> Descuentos { get; set; } = [];
    }

    public class Producto
    {
        public Guid ProductId { get; set; }
        public string UnitSymbol { get; set; }
        public decimal Amount { get; set; }
        public int Round { get; set; }

        [JsonIgnore]
        public decimal Price { get; set; }

        [JsonIgnore]
        public string Name { get; set; }

        [JsonIgnore]
        public string UnitOf { get; set; }
    }

    public class DescuentoItem 
    {
        public decimal Desde { get; set; }
        public decimal? Hasta { get; set; }
        public decimal Descuento { get; set; }
    }
}