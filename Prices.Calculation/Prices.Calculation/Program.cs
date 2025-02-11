using Data.Json.Data.Dependency;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Services.Dependency;
using Prices.Calculation.Services;
using System.Diagnostics;
using Prices.Calculation.Formulas;
using System.Globalization;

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
            servicesCollection.RegistryWindowsCommon();
            RegisterForms(servicesCollection);

            var service = servicesCollection.BuildServiceProvider();
            servicesCollection.AddSingleton(sp => service);
            
            var form = service.GetRequiredService<FormulaList>();
            Application.Run(form);
        }

        private static void RegisterForms(IServiceCollection servicesCollection)
        {
            servicesCollection.AddSingleton<IIconSetUp, IconSetUp>(); 
            servicesCollection.AddTransient<MainForm>();
        }
    }

    class IconSetUp : IIconSetUp
    {
        public Icon GetIcon()
        {
            var icon = new Icon(new MemoryStream(Properties.Resources.recipe));
            return icon;
        }
    }
}