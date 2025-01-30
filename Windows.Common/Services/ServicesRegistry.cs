using Microsoft.Extensions.DependencyInjection;
using Windows.Common.Materials;

namespace Windows.Common.Services
{
     public static class ServicesRegistry
    {
        public static void RegistryWindowsCommon(this IServiceCollection service)
        {
            service.AddSingleton<IFormDependencyInjectionInvoker, FormDependencyInjectionInvoker>();
            service.AddTransient<MaterialesLista>();
            service.AddTransient<Material>();
        }
    }
}
