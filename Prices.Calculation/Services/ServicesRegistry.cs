using Microsoft.Extensions.DependencyInjection;
using Telerik.Windows.Documents.Model.Drawing.Charts;
using Prices.Calculation.Materials;
using Prices.Calculation.Products;

namespace Prices.Calculation.Services
{
     public static class ServicesRegistry
    {
        public static void RegistryWindowsCommon(this IServiceCollection service)
        {
            service.AddSingleton<IFormDependencyInjectionInvoker, FormDependencyInjectionInvoker>();
            service.AddTransient<MaterialesLista>();
            service.AddTransient<Material>();


            service.AddTransient<ProductosLista>();
        }
    }
}
