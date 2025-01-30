using Microsoft.Extensions.DependencyInjection;
using Telerik.Windows.Documents.Model.Drawing.Charts;
using Windows.Common.Materials;
using Windows.Common.Products;

namespace Windows.Common.Services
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
