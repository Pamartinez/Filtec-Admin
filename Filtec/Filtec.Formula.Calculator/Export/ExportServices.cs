using Filtec.Services.Interface;
using Prices.Calculation.Models;
using Services.Interface;

namespace Filtec.Formula.Calculator.Export
{
    public interface IExportServices
    {
        void ExportAll();
        void ExportProduct();
    }

    internal class ExportServices(IUnitOfTypesService unitOfTypesServices, IFormulasService formulasService, IProductosService productosService)
        : Prices.Calculation.Services.Export.ExportServices(unitOfTypesServices, formulasService), IExportServices
    {
        private readonly IFormulasService _formulasService = formulasService;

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
                        Items = productosService.GetListWithPrices(new List<Guid>()).ToList<IProduct>(),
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
                        Items = productosService.GetListWithPrices(new List<Guid>()).ToList<IProduct>(),
                        Name = "Productos"
                    }
                };
                ExportIProducts(configuration, savePath);
            });
        }
    }
}
