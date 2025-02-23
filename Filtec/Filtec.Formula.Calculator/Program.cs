using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Globalization;
using Filtec.Formula.Calculator.Export;
using Filtec.Formula.Calculator.Productos;
using Filtec.Services.Dependency;
using Prices.Calculation.Services;
using System.Diagnostics;
using Filtec.Data.Sql.Dependency;
using Filtec.Formula.Calculator.Materials;
using Filtec.Formula.Calculator.Suppliers;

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
            servicesCollection.RegistryHandlers(configuration);

            servicesCollection.RegistryWindowsCommon();
            RegisterForms(servicesCollection);

            var service = servicesCollection.BuildServiceProvider();
            servicesCollection.AddSingleton(_ => service);

            var form = service.GetRequiredService<FiltecMainForm>();
            Application.Run(form);

        }

        private static void RegisterForms(IServiceCollection servicesCollection)
        {
            servicesCollection.AddSingleton<IExportServices, ExportServices>();
            servicesCollection.AddSingleton<IIconSetUp, IconSetUp>();
            servicesCollection.AddTransient<FiltecMainForm>();

            servicesCollection.AddTransient<ProductosLista>();
            servicesCollection.AddTransient<Producto>();

            servicesCollection.AddTransient<FiltecMaterialsList>();
            servicesCollection.AddTransient<FiltecMaterial>();
            servicesCollection.AddTransient<ManageSuppliers>();
            
            servicesCollection.AddTransient<SuppliersList>();
            servicesCollection.AddTransient<Supplier>();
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