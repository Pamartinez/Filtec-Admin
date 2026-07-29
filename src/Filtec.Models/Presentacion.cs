using System.Text.Json.Serialization;
using Filtec.Models.BaseItems;

namespace Filtec.Models;

public class Presentacion : BaseItemWithTags
{
    // ── Stored in DB / JSON ───────────────────────────────────────────────────
    public new string  Name               { get; set; } = "";
    public string?     Description        { get; set; }
    public double      Revenue            { get; set; }
    public bool        IsProfitPercentage { get; set; } = true;
    public double      Tax                { get; set; }
    public int         Round              { get; set; }
    public List<DiscountItem> Discounts   { get; set; } = [];
    public Guid        FormulaId          { get; set; }
    public Guid        PackingId          { get; set; }

    // ── Computed at runtime — NEVER stored ────────────────────────────────────
    [JsonIgnore] public double CostoFormula  { get; set; }
    [JsonIgnore] public double CostoEmpaque  { get; set; }
    [JsonIgnore] public double CostoTotal    => CostoFormula + CostoEmpaque;
    [JsonIgnore] public double SalePrice     { get; set; }
    [JsonIgnore] public string FormulaNombre { get; set; } = "";
    [JsonIgnore] public string PackingDisplay{ get; set; } = "";

    [JsonIgnore] public string CostingError  { get; set; } = "";
    [JsonIgnore] public bool   CanBeCosted   => string.IsNullOrEmpty(CostingError);
}
