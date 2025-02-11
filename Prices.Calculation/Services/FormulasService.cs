using Data.Interface;
using Services.Interface;
using Models;
using System.Collections.Concurrent;
using Services.BaseServices;

namespace Services
{
    internal class FormulasService: BaseServiceWitTags<Formula, IFormulasHandler>, IFormulasService
    {
        private readonly IMaterialesService materialesService;
        private readonly IConverterService _converterService;
        public FormulasService(IFormulasHandler handler, IMaterialesService materialesService, IConverterService converterService) : base(handler)
        {
            this.materialesService = materialesService;
            _converterService = converterService;
        }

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
            foreach (var item in items)
            {
                SetMoreInformation(item, cache, products);
            }

            return items.ToList();
        }

        public List<Formula> GetByMaterialId(Guid materialId)
        {
            return Handler.GetByMaterialId(materialId);
        }

        private void SetMoreInformation(Formula item, ConcurrentDictionary<Guid, Material> cache, IEnumerable<Material> products)
        {
            if (item?.Materials != null)
            {
                foreach (var ingredient in item.Materials)
                {
                    var product = cache.GetOrAdd(ingredient.MaterialId,
                        guid => { return products.FirstOrDefault(p => p.Id == guid); });
                    if (product != null)
                    {
                        ingredient.Name = product.Name;
                        ingredient.Price = _converterService.GetPriceOfIngredient(product, ingredient.UnitSymbol, ingredient.Amount);
                        ingredient.UnitOf = product.UnitOf;
                    }
                }

                item.SetCalculatePrices();
                item.Discounts.CalculatePriceDiscount(item);
            }
        }
    }
}