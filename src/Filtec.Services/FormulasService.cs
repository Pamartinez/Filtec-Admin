using System.Collections.Concurrent;
using Filtec.Data.Interface;
using Filtec.Models;
using Filtec.Services.BaseServices;
using Filtec.Services.Interface;

namespace Filtec.Services;

internal class FormulasService(IFormulasHandler handler, IMaterialesService materialesService, IConverterService converterService, IAccessContext access) :
    SaveGuardServiceWithTags<Formula, IFormulasHandler>(handler, access), IFormulasService
{
    protected override string DuplicateMessage => "Ya existe una fórmula con ese nombre.";

    protected override string CanDeleteMessage => "La fórmula no se puede eliminar porque es parte de una presentación.";

    public override async Task<List<Formula>> GetListAsync(List<Guid> tags)
    {
        var itemsTask     = Handler.GetListAsync(tags);
        var materialsTask = materialesService.GetListAsync();
        await Task.WhenAll(itemsTask, materialsTask);
        var cache = new ConcurrentDictionary<Guid, Material>();
        itemsTask.Result.ForEach(item => EnrichIngredients(item, cache, materialsTask.Result));
        return itemsTask.Result;
    }

    /// <summary>
    /// A single fórmula, enriched the same way the list is. Without this override the base returns the
    /// handler's row untouched: ingredient <c>Name</c>/<c>Price</c>/<c>UnitOf</c> are derived at read
    /// time and map to no column, so the caller gets blank names and <c>Cost = 0</c>.
    /// </summary>
    public override async Task<Formula?> GetAsync(Guid id)
    {
        // Independent reads — the fórmula and the material catalogue don't depend on each other.
        var itemTask      = Handler.GetAsync(id);
        var materialsTask = materialesService.GetListAsync();
        await Task.WhenAll(itemTask, materialsTask);

        var item = itemTask.Result;
        if (item is null) return null;

        EnrichIngredients(item, new ConcurrentDictionary<Guid, Material>(), materialsTask.Result);
        return item;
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