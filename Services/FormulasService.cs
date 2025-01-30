using Data.Interface;
using Services.Interface;
using Models;
using System.Collections.Concurrent;
using Library;

namespace Services
{
    internal class FormulasService: BaseService<Formula, IFormulasHandler>, IFormulasService
    {
        private readonly IMaterialesService _materialesService;
        private readonly IConverterService _converterService;
        public FormulasService(IFormulasHandler handler, IMaterialesService materialesService, IConverterService converterService, IUnitOfTypesService unitOfTypesService) : base(handler)
        {
            _materialesService = materialesService;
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
            var products = _materialesService.GetList();
            var cache = new ConcurrentDictionary<Guid, MaterialItem>();
            SetMoreInformation(recipe, cache, products);
            return recipe;
        }

        public List<Formula> GetListWithPrices(HashSet<string> tags)
        {
            var items = Handler.GetList(tags);
            var products = _materialesService.GetList();
            var cache = new ConcurrentDictionary<Guid, MaterialItem>();
            foreach (var item in items)
            {
                SetMoreInformation(item, cache, products);
            }

            return items.ToList();
        }
    }
}