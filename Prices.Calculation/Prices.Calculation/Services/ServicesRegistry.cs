using Microsoft.Extensions.DependencyInjection;
using Prices.Calculation.Formulas;
using Prices.Calculation.Materials;
using Prices.Calculation.SearchTags;
using Prices.Calculation.Services.Export;

namespace Prices.Calculation.Services
{
     public static class ServicesRegistry
    {
        public static void RegistryWindowsCommon(this IServiceCollection service)
        {
            service.AddSingleton<IFormDependencyInjectionInvoker, FormDependencyInjectionInvoker>();
            service.AddSingleton<IExportServices, ExportServices>();
            
            service.AddTransient<MaterialsList>();
            service.AddTransient<Material>();
            service.AddTransient<UnionList>(); 


            service.AddTransient<FormulaList>();
            service.AddTransient<Formula>();
            service.AddTransient<Items>();

            service.AddTransient<SearchTagsList>();
            service.AddTransient<SearchTag>();

        }
    }
}
