using Filtec.Admin.Helpers;
using Filtec.Admin.Models;
using Filtec.Admin.Services;
using Filtec.Admin.Components.BaseTable;
using Filtec.Library;
using Filtec.Models;
using Filtec.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Filtec.Admin.Controllers;

/// <summary>
/// Read-only data for the React and Vue Catálogo pages. Open without sign-in, like the Catálogo page itself.
/// Values are sent already formatted so both pages show the same text.
/// </summary>
[ApiController]
[AllowAnonymous]
[Route("api/catalog")]
public class CatalogController(ICatalogoService catalog, ISearchTagsServices tags) : ControllerBase
{
    private const string Producto = "Producto";
    private const string Presentacion = "Presentación";

    /// <summary>The numbers are for sorting; the texts are what is shown.</summary>
    public record Row(
        Guid Id, string Tipo, string Nombre,
        double PrecioCom, string PrecioComText,
        double PrecioVenta, string PrecioVentaText,
        int Descuentos);
    public record Field(string Label, string Value);
    public record Tier(string Cantidad, string Descuento, string Precio);
    public record Tag(Guid Id, string Name);
    public record Detail(
        string Tipo, string Nombre, string? Descripcion, bool EsProducto,
        List<Field> Stats, List<Field> Rows, List<Tier> Descuentos);

    [HttpGet]
    public async Task<List<Row>> GetList([FromQuery] List<Guid> tagIds)
    {
        var items = await catalog.GetListAsync(tagIds);
        return [.. items.Select(i => new Row(
            i.Id, i.Tipo, i.Nombre,
            i.PrecioCom, FormatHelper.Format(i.PrecioCom, ColumnType.Currency),
            i.PrecioVenta, FormatHelper.Format(i.PrecioVenta, ColumnType.Currency),
            i.Descuentos))];
    }

    [HttpGet("{tipo}/{id:guid}")]
    public async Task<ActionResult<Detail>> GetDetail(string tipo, Guid id)
    {
        if (tipo is not (Producto or Presentacion)) return NotFound();

        var detail = await catalog.GetDetailAsync(new CatalogItem { Id = id, Tipo = tipo });
        return detail is null ? NotFound() : Map(detail);
    }

    [HttpGet("tags")]
    public async Task<List<Tag>> GetTags() =>
        [.. (await tags.GetListAsync()).Select(t => new Tag(t.Id, t.Name))];

    private static Detail Map(CatalogDetail d) => new(
        d.Tipo, d.Nombre, d.Descripcion, d.EsProducto,
        [
            new("Precio de venta", d.PrecioVenta.AsCRC()),
            new(d.EsProducto ? "Precio de compra" : "Costo total",
                (d.EsProducto ? d.PrecioCompra : d.CostoTotal).AsCRC()),
            new("Utilidad", d.IsProfitPercentage ? d.Revenue.AsPercentage() : d.Revenue.AsCRC()),
            new("Impuesto", d.Tax.AsPercentage()),
        ],
        d.EsProducto
            ?
            [
                new("Unidad", Dash(d.Unidad)),
                new("Proveedores", d.Proveedores.ToString()),
            ]
            :
            [
                new("Fórmula", Dash(d.FormulaNombre)),
                new("Empaque", Dash(d.PackingDisplay)),
                new("Costo fórmula", d.CostoFormula.AsCRC()),
                new("Costo empaque", d.CostoEmpaque.AsCRC()),
            ],
        [.. d.Descuentos.Select(Map)]);

    private static Tier Map(DiscountItem d) => new(
        d.ToQuantity is null ? $"{d.FromQuantity} +" : $"{d.FromQuantity} – {d.ToQuantity}",
        d.Discount.AsPercentage(),
        d.Price.AsCRC());

    private static string Dash(string? value) => string.IsNullOrWhiteSpace(value) ? "—" : value;
}
