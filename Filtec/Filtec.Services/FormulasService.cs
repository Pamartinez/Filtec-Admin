using System.Collections.Concurrent;
using Filtec.Data.Interface;
using Filtec.Models;
using Filtec.Services.BaseServices;
using Filtec.Services.Interface;
using Library;

namespace Filtec.Services;

internal class FormulasService(IFormulasHandler handler, IMaterialesService materialesService, IConverterService converterService) : 
    BaseServiceWitTags<Formula, IFormulasHandler>(handler), IFormulasService
{
    public override Formula Get(Guid id)
    {
        var recipe = base.Get(id);
        var products = materialesService.GetList();
        var cache = new ConcurrentDictionary<Guid, Material>();
        SetMoreInformation(recipe, cache, products);
        return recipe;
    }

    public List<Formula> GetListWithPrices(List<Guid> tags)
    {
        var items = Handler.GetList(tags);
        var products = materialesService.GetList();
        var cache = new ConcurrentDictionary<Guid, Material>();
        items.ForEach(item => SetMoreInformation(item, cache, products));
        return items.ToList();
    }

    public List<Formula> GetByMaterialId(Guid materialId)
    {
        return Handler.GetByMaterialId(materialId);
    }

    private void SetMoreInformation(Formula item, ConcurrentDictionary<Guid, Material> cache, IEnumerable<Material> products)
    {
        if (item?.Materials is not null)
        {
            foreach (var ingredient in item.Materials)
            {
                var product = cache.GetOrAdd(ingredient.MaterialId, guid => { return products.FirstOrDefault(p => p.Id == guid); });
                if (product is not null)
                {
                    ingredient.Name = product.Name;
                    ingredient.Price = converterService.GetPriceOfIngredient(product, ingredient.UnitSymbol, ingredient.Amount.ToType<decimal>()).ToType<double>();
                    ingredient.UnitOf = product.UnitOf;
                }
            }

            item.SetCalculatePrices();
        }
    }
}