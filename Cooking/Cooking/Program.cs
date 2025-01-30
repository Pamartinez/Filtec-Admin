using Windows.Common.Services;
using Data.Dependency;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Services.Dependency;

namespace Cooking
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

            var configuration = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json", true).Build();
            var servicesCollection = new ServiceCollection();
            servicesCollection.RegistryServices();
            servicesCollection.RegistryHandlers(configuration);
            servicesCollection.RegistryWindowsCommon();
            RegisterForms(servicesCollection);

            var service = servicesCollection.BuildServiceProvider();
            servicesCollection.AddSingleton(sp => service);

            //var form = service.GetRequiredService<ProductosLista>();
            //Application.Run(form);

        }

        private static void RegisterForms(IServiceCollection servicesCollection)
        {
            //servicesCollection.AddSingleton<IFormDependencyInjectionInvoker>();

            //servicesCollection.AddTransient<MaterialesLista>();
            //servicesCollection.AddTransient<Material>();

            //servicesCollection.AddTransient<FormulaLista>();
            //servicesCollection.AddTransient<Formulas.Formula>();
            //servicesCollection.AddTransient<Items>();

            //servicesCollection.AddTransient<FormPrincipal>();

            //servicesCollection.AddTransient<Producto>();
            //servicesCollection.AddTransient<ProductosLista>();


            //servicesCollection.AddTransient<Form1>();
        }
    }
}