using System.Collections.Concurrent;
using Filtec.Data.Interface;
using Filtec.Models;
using Filtec.Services.BaseServices;
using Filtec.Services.Interface;

namespace Filtec.Services;

internal class FormulasService(IFormulasHandler handler, IMaterialesService materialesService, IConverterService converterService, IPresentacionesHandler presentacionesHandler, IAccessContext access) :
    BaseServiceWitTags<Formula, IFormulasHandler>(handler, access), IFormulasService
{
    protected override string DuplicateNameMessage => "Ya existe una fórmula con ese nombre.";

    // Blocked while any presentación points at the fórmula (Presentaciones.FormulaId).
    public override async Task<bool> CanByDeletedAsync(Guid id)
        => !await presentacionesHandler.IsFormulaUsedAsync(id);

    public override string CanDeleteMessage => "La fórmula no se puede eliminar porque es parte de una presentación.";

    public new async Task<List<Formula>> GetListAsync(List<Guid> tags)
    {
        var itemsTask     = Handler.GetListAsync(tags);
        var materialsTask = materialesService.GetListAsync();
        await Task.WhenAll(itemsTask, materialsTask);
        var cache = new ConcurrentDictionary<Guid, Material>();
        itemsTask.Result.ForEach(item => EnrichIngredients(item, cache, materialsTask.Result));
        return itemsTask.Result;
    }

    public async Task<List<Formula>> GetByMaterialIdAsync(Guid materialId)
        => await Handler.GetByMaterialIdAsync(materialId);

    private void EnrichIngredients(Formula item, ConcurrentDictionary<Guid, Material> cache, IEnumerable<Material> materials)
    {
        if (item?.Materials is null) return;

        foreach (var ingredient in item.Materials)
        {
            var material = cache.GetOrAdd(ingredient.MaterialId, guid => materials.FirstOrDefault(m => m.Id == guid));
            if (material is not null)
            {
                ingredient.Name   = material.Name;
                ingredient.Price  = (double)(converterService.GetPriceOfIngredient(material, ingredient.UnitSymbol, (decimal)ingredient.Amount) ?? 0m);
                ingredient.UnitOf = material.UnitOf;
            }
        }

        item.Cost = item.Materials.Sum(m => m.Price);
    }
}