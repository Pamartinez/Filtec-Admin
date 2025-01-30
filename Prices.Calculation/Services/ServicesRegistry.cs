using Microsoft.Extensions.DependencyInjection;
using Prices.Calculation.Formulas;
using Prices.Calculation.Materials;
using Prices.Calculation.Materils;

namespace Prices.Calculation.Services
{
     public static class ServicesRegistry
    {
        public static void RegistryWindowsCommon(this IServiceCollection service)
        {
            service.AddSingleton<IFormDependencyInjectionInvoker, FormDependencyInjectionInvoker>();
            service.AddTransient<MaterialsList>();
            service.AddTransient<Material>();


            service.AddTransient<FormulaLista>();
            service.AddTransient<Formula>();
            service.AddTransient<Items>();
        }
    }
}
