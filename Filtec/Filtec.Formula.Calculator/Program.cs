using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Globalization;
using Filtec.Data.Dependency;
using Filtec.Formula.Calculator.Export;
using Filtec.Formula.Calculator.Productos;
using Filtec.Services.Dependency;
using Prices.Calculation.Services;

namespace Filtec.Formula.Calculator
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            var culture = new CultureInfo("es-CR")
            {
                NumberFormat =
                {
                    CurrencyDecimalSeparator = ".",
                    CurrencyGroupSeparator = ","
                }
            };
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;

            var configuration = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", true).Build();
            var servicesCollection = new ServiceCollection();
            servicesCollection.RegistryServices();
            servicesCollection.RegistryHandlers(configuration);
            servicesCollection.RegistryWindowsCommon();
            RegisterForms(servicesCollection);

            var service = servicesCollection.BuildServiceProvider();
            servicesCollection.AddSingleton(sp => service);

            var form = service.GetRequiredService<FilterMainForm>();
            Application.Run(form);

        }

        private static void RegisterForms(IServiceCollection servicesCollection)
        {
            servicesCollection.AddSingleton<IExportServices, ExportServices>();
            servicesCollection.AddSingleton<IIconSetUp, IconSetUp>();

            servicesCollection.AddTransient<FilterMainForm>();

            servicesCollection.AddTransient<ProductosLista>();
            servicesCollection.AddTransient<Producto>();
        }
    }

    class IconSetUp : IIconSetUp
    {
        public Icon GetIcon()
        {
            var icon = new Icon(new MemoryStream(Properties.Resources.Icon));
            return icon;
        }
    }
}