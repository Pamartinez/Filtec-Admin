using Filtec.Services.Interface;
using Models;
using Services.Interface;

namespace Filtec.Formula.Calculator.Export
{
    public interface IExportServices
    {
        void ExportAll();
        void ExportProduct();
    }

    internal class ExportServices : Prices.Calculation.Services.Export.ExportServices, IExportServices
    {
        private readonly IProductosService _productosService;
        private readonly IFormulasService _formulasService;
        public ExportServices(IUnitOfTypesService unitOfTypesServices, IFormulasService formulasService, IProductosService productosService) : base(unitOfTypesServices, formulasService)
        {
            _formulasService = formulasService;
            _productosService = productosService;
        }

        public void ExportAll()
        {

            SaveDialog((savePath) =>
            {
                var configuration = new List<ExportSheet<IProduct>>
                {
                    new()
                    {
                        Items = _formulasService.GetListWithPrices(new List<Guid>()).ToList<IProduct>(),
                        Name = "Formulas"
                    },
                    new()
                    {
                        Items = _productosService.GetListWithPrices(new List<Guid>()).ToList<IProduct>(),
                        Name = "Productos"
                    }
                };
                ExportIProducts(configuration, savePath);
            });
        }

        public void ExportProduct()
        {

            SaveDialog((savePath) =>
            {
                var configuration = new List<ExportSheet<IProduct>>
                {
                    new()
                    {
                        Items = _productosService.GetListWithPrices(new List<Guid>()).ToList<IProduct>(),
                        Name = "Productos"
                    }
                };
                ExportIProducts(configuration, savePath);
            });
        }
    }
}
