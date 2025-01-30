using Data.Dependency;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Services.Dependency;
using System.Globalization;
using Filtec.Formula.Calculator.Formulas;
using Filtec.Formula.Calculator.Productos;
using Prices.Calculation.Materils;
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
            //Thread.CurrentThread.CurrentCulture = culture;
            //Thread.CurrentThread.CurrentUICulture = culture;

            var configuration = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", true).Build();
            var servicesCollection = new ServiceCollection();
            servicesCollection.RegistryServices();
            servicesCollection.RegistryHandlers(configuration);
            servicesCollection.RegistryWindowsCommon();
            RegisterForms(servicesCollection);

            var service = servicesCollection.BuildServiceProvider();
            servicesCollection.AddSingleton(sp => service);

            var form = service.GetRequiredService<MaterialsList>();
            Application.Run(form);

        }

        private static void RegisterForms(IServiceCollection servicesCollection)
        {

            servicesCollection.AddSingleton<IIconSetUp, IconSetUp>();
            servicesCollection.AddTransient<FormulaLista>();
            servicesCollection.AddTransient<Formulas.Formula>();
            servicesCollection.AddTransient<Items>();

            servicesCollection.AddTransient<FormPrincipal>();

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