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
using Filtec.Formula.Calculator.ConfigurationModel;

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

        var culture = new CultureInfo("es-CR");
        culture.NumberFormat.CurrencyGroupSeparator = ".";
        culture.NumberFormat.NumberGroupSeparator = ".";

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
        RegisterForms(servicesCollection, configuration);

        var service = servicesCollection.BuildServiceProvider();
        servicesCollection.AddSingleton(_ => service);

        var form = service.GetRequiredService<MainForm>();
        Application.Run(form);

    }

    private static void RegisterForms(IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<NumberConfiguration>(configuration.GetSection("NumberConfiguration"));
        services.AddSingleton<IFormDependencyInjectionInvoker, FormDependencyInjectionInvoker>();
        services.AddSingleton<IExportServices, ExportServices>();
        services.AddTransient<MainForm>();

        services.AddTransient<ProductosList>();
        services.AddTransient<Producto>();

        services.AddTransient<MaterialsList>();
        services.AddTransient<Material>();
        services.AddTransient<ManageSuppliers>(); 
        services.AddTransient<UnionList>();

        services.AddTransient<FormulaList>();
        services.AddTransient<Formulas.Formula>();
        services.AddTransient<Items>();

        services.AddTransient<SearchTagsList>();
        services.AddTransient<SearchTag>();

        services.AddTransient<SuppliersList>();
        services.AddTransient<Supplier>();
    }
}