using Data.Json.Data.Dependency;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Services.Dependency;
using Prices.Calculation.Services;
using System.Diagnostics;
using Prices.Calculation.Formulas;
using System.Globalization;
using Prices.Calculation.Materials;
using Prices.Calculation.SearchTags;
using Prices.Calculation.Services.Export;

namespace Prices.Calculation
{
    public static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            var isDevelopMachine = Debugger.IsAttached;

            var configurationBuilder = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", true);

            if (isDevelopMachine)
                configurationBuilder.AddJsonFile("appsettings.local.json");

            var configuration = configurationBuilder.Build();

            var servicesCollection = new ServiceCollection();
            servicesCollection.RegistryServices();
            servicesCollection.RegistryHandlers(configuration);
            RegisterForms(servicesCollection);

            var service = servicesCollection.BuildServiceProvider();
            servicesCollection.AddSingleton(sp => service);
            
            var form = service.GetRequiredService<MainForm>();
            Application.Run(form);
        }

        private static void RegisterForms(IServiceCollection service)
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
            service.AddTransient<MainForm>();
        }
    }
}