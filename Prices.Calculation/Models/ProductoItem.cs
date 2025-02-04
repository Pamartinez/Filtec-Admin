using Models.BaseItems;

namespace Models;

public class ProductoItem : BaseItemWithTags, IProducto
{
    public List<DescuentoItem> Descuentos { get; set; } = [];
    public int Round { get; set; }
    public decimal Ganancia { get; set; }
    public bool IsGananciaPorcentaje { get; set; }
    public int Cantidad { get; set; }
    public decimal Impuesto { get; set; }
    public string UnitSymbol { get; set; }
    public string UnitOf { get; set; }
    public decimal PrecioBruto { get; set; }
    public decimal PrecioVenta { get; set; }
    public decimal PrecioPorUnidad { get; set; }
}



public interface IProducto
{
    List<DescuentoItem> Descuentos { get; set; }
    int Round { get; set; }
     decimal Ganancia { get; set; }
     bool IsGananciaPorcentaje { get; set; }
     int Cantidad { get; set; }
     decimal Impuesto { get; set; }
     string UnitSymbol { get; set; }
     string UnitOf { get; set; }
     decimal PrecioBruto { get; set; }
     decimal PrecioVenta { get; set; }
     decimal PrecioPorUnidad { get; set; }
}