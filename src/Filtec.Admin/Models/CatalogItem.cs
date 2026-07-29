namespace Filtec.Admin.Models;

public class CatalogItem
{
    public Guid       Id            { get; set; }
    public string     Tipo          { get; set; } = "";   // "Producto" | "Presentación"
    public string     Nombre        { get; set; } = "";
    public double     PrecioCom     { get; set; }  // GrossPrice or CostoTotal
    public double     PrecioVenta   { get; set; }  // SalePrice (computed)
    public int        Descuentos    { get; set; }  // Discounts.Count
    public List<Guid> SearchTagsIds { get; set; } = [];
}
