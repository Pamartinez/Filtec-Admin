using Filtec.Models.BaseItems;

namespace Filtec.Models;

public class Presentacion : BaseItemWithTags
{
    // ── Stored in DB / JSON ───────────────────────────────────────────────────
    // Name is inherited from BaseItem. It used to be re-declared here as `public new string Name` for the
    // non-null default, which silently disabled name uniqueness for presentaciones — BaseService reads
    // `item.Name` through its `T : BaseItem` constraint, so it saw the base property while everything
    // else wrote the shadow. BaseItem.Name now carries the default.
    public string?     Description        { get; set; }
    public double      Revenue            { get; set; }
    public bool        IsProfitPercentage { get; set; } = true;
    public double      Tax                { get; set; }
    public int         Round              { get; set; }
    public List<DiscountItem> Discounts   { get; set; } = [];
    public Guid        FormulaId          { get; set; }
    public Guid        PackingId          { get; set; }

    // ── Computed at runtime — NEVER stored ────────────────────────────────────
    public double CostoFormula  { get; set; }
    public double CostoEmpaque  { get; set; }
    public double CostoTotal    => CostoFormula + CostoEmpaque;
    public double SalePrice     { get; set; }
    public string FormulaNombre { get; set; } = "";
    public string PackingDisplay{ get; set; } = "";

    public string CostingError  { get; set; } = "";
    public bool   CanBeCosted   => string.IsNullOrEmpty(CostingError);
}
