using System.Collections.Concurrent;
using Filtec.Data.Interface;
using Filtec.Models;
using Filtec.Services.BaseServices;
using Filtec.Services.Interface;
using Filtec.Library;

namespace Filtec.Services;

internal class PresentacionesService(
    IPresentacionesHandler handler,
    IFormulasService       formulasService,
    IPackingServices       packingService,
    IConverterService      converterService,
    IAccessContext         access)
    : BaseServiceWitTags<Presentacion, IPresentacionesHandler>(handler, access), IPresentacionesService
{
    protected override string DuplicateNameMessage => "Ya existe una presentación con ese nombre.";

    public Task<bool> IsPackingUsedAsync(Guid packingId) => Handler.IsPackingUsedAsync(packingId);
    public Task<bool> IsFormulaUsedAsync(Guid formulaId) => Handler.IsFormulaUsedAsync(formulaId);

    // ── Override GetListAsync to enrich prices on the fly ─────────────────────

    public new async Task<List<Presentacion>> GetListAsync(List<Guid> tagIds)
    {
        var itemsTask    = Handler.GetListAsync(tagIds);
        var formulasTask = formulasService.GetListAsync([]);
        var packingsTask = packingService.GetListAsync([]);
        await Task.WhenAll(itemsTask, formulasTask, packingsTask);

        var formulaCache = new ConcurrentDictionary<Guid, Formula>();
        var packingCache = new ConcurrentDictionary<Guid, Packing>();

        itemsTask.Result.ForEach(item =>
            EnrichPresentacion(item, formulaCache, packingCache,
                formulasTask.Result, packingsTask.Result));

        return itemsTask.Result;
    }

    // ── Single-item enriched fetch (same price math as the list) ───────────────

    public async Task<Presentacion?> GetEnrichedAsync(Guid id)
    {
        var itemTask     = Handler.GetAsync(id);
        var formulasTask = formulasService.GetListAsync([]);
        var packingsTask = packingService.GetListAsync([]);
        await Task.WhenAll(itemTask, formulasTask, packingsTask);

        var item = itemTask.Result;
        if (item is null) return null;

        EnrichPresentacion(item,
            new ConcurrentDictionary<Guid, Formula>(),
            new ConcurrentDictionary<Guid, Packing>(),
            formulasTask.Result, packingsTask.Result);

        return item;
    }

    // ── Enrichment ────────────────────────────────────────────────────────────

    private void EnrichPresentacion(
        Presentacion item,
        ConcurrentDictionary<Guid, Formula> formulaCache,
        ConcurrentDictionary<Guid, Packing> packingCache,
        IEnumerable<Formula>  formulas,
        IEnumerable<Packing>  packings)
    {
        var formula = formulaCache.GetOrAdd(item.FormulaId,
            id => formulas.FirstOrDefault(f => f.Id == id));
        var packing = packingCache.GetOrAdd(item.PackingId,
            id => packings.FirstOrDefault(p => p.Id == id));

        if (formula is null || packing is null) return;

        // Display names for the list — no DB storage needed
        item.FormulaNombre  = formula.Name;
        item.PackingDisplay = packing.Name;

        // Use formula as a virtual material to leverage the converter:
        // "how much does packing.Capacidad packing.UnitSymbol of this formula cost?"
        var virtualMaterial = new Material
        {
            UnitOf     = formula.UnitOf,
            UnitSymbol = formula.UnitSymbol,
            Price      = formula.Cost,
            Amount     = formula.Amount
        };

        var costoFormula = converterService.GetPriceOfIngredient(
            virtualMaterial, packing.UnitSymbol, packing.Capacidad);

        if (costoFormula is null)
        {
            item.CostoFormula = 0;
            item.CostoEmpaque = packing.Price;
            item.SalePrice    = 0;
            item.CostingError = $"La fórmula está en {formula.UnitSymbol} y el empaque en "
                                + $"{packing.UnitSymbol}: no se puede calcular el costo.";
            return;
        }

        item.CostoFormula = costoFormula.Value;
        item.CostoEmpaque = packing.Price;

        // Apply pricing parameters (same math as FormulaHelper.SetCalculatePrices)
        var costoTotal = item.CostoFormula + item.CostoEmpaque;
        if (costoTotal == 0) { item.SalePrice = 0; return; }

        var price    = (decimal)costoTotal;
        var ganancia = (decimal)item.Revenue;
        var impuesto = (decimal)item.Tax;

        decimal finalPrice = item.IsProfitPercentage
            ? price * (1 + ganancia)
            : price + ganancia;

        finalPrice *= (1 + impuesto);

        item.SalePrice = (double)finalPrice.ToRoundUp(item.Round);

        // Discount tier prices
        item.Discounts.ForEach(d => d.CalculatePriceDiscount(item.Round, item.SalePrice));
    }
}
