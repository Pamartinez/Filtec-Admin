using Data.Dependency;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Services.Dependency;
using Prices.Calculation.Services;
using System.Globalization;
using Prices.Calculation.Materials;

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

            var form = service.GetRequiredService<Material>();
            Application.Run(form);
        }

        private static void RegisterForms(IServiceCollection servicesCollection)
        {
            servicesCollection.AddSingleton<IIconSetUp, IconSetUp>(); 
            servicesCollection.AddTransient<FormPrincipal>();
        }
    }

    class IconSetUp : IIconSetUp
    {
        public Icon GetIcon()
        {
            return null;
        }
    }
}