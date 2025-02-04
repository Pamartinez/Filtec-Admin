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
        
        private void SetMoreInformation(Formula item, ConcurrentDictionary<Guid, MaterialItem> cache, IEnumerable<MaterialItem> products)
        {
            if (item?.Productos != null)
            {
                foreach (var ingredient in item.Productos)
                {
                    var product = cache.GetOrAdd(ingredient.ProductId,
                        guid => { return products.FirstOrDefault(p => p.Id == guid); });
                    ingredient.Name = product.Name;
                    ingredient.Price = _converterService.GetPriceOfIngredient(product, ingredient.UnitSymbol, ingredient.Amount);
                    ingredient.UnitOf = product.UnitOf;
                }

                item.SetCalculatePrices();
            }
        }

        public override Formula Get(Guid id)
        {
            var recipe = base.Get(id);
            var products = materialesService.GetList();
            var cache = new ConcurrentDictionary<Guid, MaterialItem>();
            SetMoreInformation(recipe, cache, products);
            return recipe;
        }

        public List<Formula> GetListWithPrices(List<Guid> tags)
        {
            var items = Handler.GetList().Where(p=>p.SearchTagsIds.Contains());
            var products = materialesService.GetList();
            var cache = new ConcurrentDictionary<Guid, MaterialItem>();
            foreach (var item in items)
            {
                SetMoreInformation(item, cache, products);
            }

            return items.ToList();
        }
    }
}