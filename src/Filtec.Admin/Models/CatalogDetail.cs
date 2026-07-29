using Filtec.Models;

namespace Filtec.Admin.Models;

/// <summary>
/// Enriched, read-only detail for a single catalog item (Producto or Presentación).
/// Built by <c>CatalogoService.GetDetailAsync</c> from the fully-priced source entity.
/// </summary>
public class CatalogDetail
{
    public string  Tipo        { get; set; } = "";   // "Producto" | "Presentación"
    public string  Nombre      { get; set; } = "";
    public string? Descripcion { get; set; }

    // ── Pricing (common) ───────────────────────────────────────────────────────
    public double Revenue            { get; set; }   // margin: % (fraction) or net amount
    public bool   IsProfitPercentage { get; set; }
    public double Tax                { get; set; }   // fraction, e.g. 0.13
    public double PrecioVenta        { get; set; }   // SalePrice

    // ── Producto-only ──────────────────────────────────────────────────────────
    public double PrecioCompra { get; set; }         // GrossPrice
    public string Unidad       { get; set; } = "";   // resolved "10 kg"
    public int    Proveedores  { get; set; }

    // ── Presentación-only ──────────────────────────────────────────────────────
    public string FormulaNombre  { get; set; } = "";
    public string PackingDisplay { get; set; } = "";
    public double CostoFormula   { get; set; }
    public double CostoEmpaque   { get; set; }
    public double CostoTotal     { get; set; }

    public List<DiscountItem> Descuentos { get; set; } = [];

    public bool EsProducto => Tipo == "Producto";
}
