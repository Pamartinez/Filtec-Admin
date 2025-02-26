using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Globalization;
using Filtec.Formula.Calculator.Productos;
using Filtec.Services.Dependency;
using System.Diagnostics;
using Filtec.Data.Sql.Dependency;
using Filtec.Formula.Calculator.Materials;
using Filtec.Formula.Calculator.Suppliers;
using Filtec.Formula.Calculator.Services;
using Filtec.Formula.Calculator.Formulas;
using Filtec.Formula.Calculator.SearchTags;

namespace Filtec.Formula.Calculator;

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
        RegisterForms(servicesCollection);

        var service = servicesCollection.BuildServiceProvider();
        servicesCollection.AddSingleton(_ => service);

        var form = service.GetRequiredService<FormulaList>();
        Application.Run(form);

    }

    private static void RegisterForms(IServiceCollection service)
    {
        service.AddSingleton<IFormDependencyInjectionInvoker, FormDependencyInjectionInvoker>();
        service.AddSingleton<IExportServices, ExportServices>();
        service.AddTransient<MainForm>();

        service.AddTransient<ProductosList>();
        service.AddTransient<Producto>();

        service.AddTransient<MaterialsList>();
        service.AddTransient<Material>();
        service.AddTransient<ManageSuppliers>(); 
        service.AddTransient<UnionList>();

        service.AddTransient<FormulaList>();
        service.AddTransient<Formulas.Formula>();
        service.AddTransient<Items>();

        service.AddTransient<SearchTagsList>();
        service.AddTransient<SearchTag>();

        service.AddTransient<SuppliersList>();
        service.AddTransient<Supplier>();
    }
}