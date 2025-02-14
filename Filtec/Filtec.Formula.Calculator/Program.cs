using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Globalization;
using Filtec.Data.Dependency;
using Filtec.Formula.Calculator.Export;
using Filtec.Formula.Calculator.Productos;
using Filtec.Services.Dependency;
using Prices.Calculation.Services;
using System.Diagnostics;
using Prices.Calculation.Materials;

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

            try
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

                var isDevelopMachine = Debugger.IsAttached;

                var configurationBuilder = new ConfigurationBuilder()
                    .AddJsonFile("appsettings.json", true);

                if (isDevelopMachine)
                    configurationBuilder.AddJsonFile("appsettings.local.json");

                var configuration = configurationBuilder.Build();
                var servicesCollection = new ServiceCollection();
                servicesCollection.RegistryServices();
                //servicesCollection.RegistryHandlers(configuration);
                Filtec.Data.Sql.Dependency.ServicesRegistry.RegistryHandlers(servicesCollection, configuration);

                servicesCollection.RegistryWindowsCommon();
                RegisterForms(servicesCollection);

                var service = servicesCollection.BuildServiceProvider();
                servicesCollection.AddSingleton(sp => service);

                var form = service.GetRequiredService<MaterialsList>();
                Application.Run(form);
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }

           

        }

        private static void RegisterForms(IServiceCollection servicesCollection)
        {
            servicesCollection.AddSingleton<IExportServices, ExportServices>();
            servicesCollection.AddSingleton<IIconSetUp, IconSetUp>();

            servicesCollection.AddTransient<FiltecMainForm>();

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