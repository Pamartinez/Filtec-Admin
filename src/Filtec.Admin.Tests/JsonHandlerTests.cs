using Filtec.Data.Interface;
using Filtec.Data.Json;
using Filtec.Data.Json.Store;
using Filtec.Models;
using Filtec.Services.Dependency;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;

namespace Filtec.Admin.Tests;

public abstract class JsonFolderTest : IDisposable
{
    protected string Folder { get; } = Path.Combine(Path.GetTempPath(), "filtec-json-tests-" + Guid.NewGuid());

    protected JsonFolderTest() => Directory.CreateDirectory(Folder);

    public void Dispose()
    {
        Directory.Delete(Folder, recursive: true);
        GC.SuppressFinalize(this);
    }

    private protected JsonStore NewStore() => new(Folder, NullLogger<JsonStore>.Instance);
}

/// <summary>Each fact is a behaviour the SQL handlers have and the JSON ones must share.</summary>
public class JsonHandlerTests : JsonFolderTest
{
    private readonly JsonStore _store;

    public JsonHandlerTests() => _store = NewStore();

    private async Task<T> Added<T>(Data.Interface.Handlers.IHandler<T> handler, T item) where T : Models.BaseItems.BaseItem
    {
        (await handler.AddAsync(item)).Should().BeTrue();
        return item;
    }

    // ─── Writes ────────────────────────────────────────────────────────────────

    [Fact]
    public async Task Data_SurvivesANewStore()
    {
        var tag = await Added(new SearchTagsHandler(_store), new SearchTag { Name = "Granel" });

        var reloaded = await new SearchTagsHandler(NewStore()).GetAsync(tag.Id);

        reloaded!.Name.Should().Be("Granel");
    }

    [Fact]
    public async Task EditingWhatWasRead_DoesNotChangeTheStoreUntilSaved()
    {
        var handler = new SearchTagsHandler(_store);
        var tag = await Added(handler, new SearchTag { Name = "Original" });

        (await handler.GetAsync(tag.Id))!.Name = "Cancelada";
        tag.Name = "Cancelada";

        (await handler.GetListAsync()).Single().Name.Should().Be("Original");
    }

    [Fact]
    public async Task Update_PreservesCreateDateTime_AndRefusesUnknownIds()
    {
        var handler = new SearchTagsHandler(_store);
        var tag = await Added(handler, new SearchTag { Name = "Original" });

        (await handler.UpdateAsync(new SearchTag { Id = tag.Id, Name = "Nueva" })).Should().BeTrue();
        (await handler.UpdateAsync(new SearchTag { Id = Guid.NewGuid(), Name = "Fantasma" })).Should().BeFalse();

        var stored = (await handler.GetListAsync()).Single();
        stored.Name.Should().Be("Nueva");
        stored.CreateDateTime.Should().Be(tag.CreateDateTime);
    }

    [Fact]
    public async Task CorruptFile_FailsReadsAndWrites_AndIsLeftAlone()
    {
        var path = Path.Combine(Folder, "searchtags.json");
        File.WriteAllText(path, "{ not json");
        var handler = new SearchTagsHandler(_store);

        await handler.Invoking(h => h.GetListAsync()).Should().ThrowAsync<System.Text.Json.JsonException>();
        (await handler.AddAsync(new SearchTag { Name = "x" })).Should().BeFalse();

        File.ReadAllText(path).Should().Be("{ not json");
    }

    [Fact]
    public async Task FieldsSqlDoesNotStore_AreNotWritten()
    {
        await Added(new EmployeesHandler(_store), new Employee { FirstName = "Ana", Account = new UserAccount { Password = "secreto" } });
        await Added(new FormulasHandler(_store), new Formula { Name = "F", Materials = [new MaterialItem { Name = "calculado", Price = 9 }] });
        await Added(new PresentacionesHandler(_store), new Presentacion { Name = "P", SalePrice = 5, FormulaNombre = "F" });

        File.ReadAllText(Path.Combine(Folder, "empleados.json")).Should().NotContain("secreto").And.NotContain("\"Account\"");
        File.ReadAllText(Path.Combine(Folder, "formulas.json")).Should().NotContain("calculado").And.NotContain("\"Price\"");
        File.ReadAllText(Path.Combine(Folder, "presentaciones.json")).Should().NotContain("\"SalePrice\"").And.NotContain("\"FormulaNombre\"").And.NotContain("\"CostoTotal\"");
    }

    // ─── Sorting ───────────────────────────────────────────────────────────────

    [Fact]
    public async Task Lists_AreSortedAsSqlSortsThem()
    {
        var tags = new SearchTagsHandler(_store);
        await Added(tags, new SearchTag { Name = "beta" });
        await Added(tags, new SearchTag { Name = "Alfa" });

        var absences = new AusenciasHandler(_store);
        await Added(absences, new Ausencia { Date = new DateTime(2026, 1, 1) });
        await Added(absences, new Ausencia { Date = new DateTime(2026, 3, 1, 14, 30, 0) });

        var employees = new EmployeesHandler(_store);
        await Added(employees, new Employee { FirstName = "Berta", LastName = "A" });
        await Added(employees, new Employee { FirstName = "Ana", LastName = "Z" });

        var products = new ProductsHandler(_store);
        await Added(products, new Product { Name = "P", Discounts = [new() { FromQuantity = 11 }, new() { FromQuantity = 1 }] });

        (await tags.GetListAsync()).Select(t => t.Name).Should().Equal("Alfa", "beta");
        (await absences.GetListAsync()).Select(a => a.Date).Should().Equal(new DateTime(2026, 3, 1), new DateTime(2026, 1, 1));
        (await employees.GetListAsync()).Select(e => e.FirstName).Should().Equal("Ana", "Berta");
        (await products.GetListAsync()).Single().Discounts.Select(d => d.FromQuantity).Should().Equal(1, 11);
    }

    [Fact]
    public async Task SupplierContacts_AreStampedAndSorted()
    {
        var handler = new SuppliersHandler(_store);
        var supplier = await Added(handler, new Supplier { Name = "S", SupplierContact = [new() { Name = "Zoe" }, new() { Name = "Ana" }] });

        var contacts = (await handler.GetAsync(supplier.Id))!.SupplierContact;

        contacts.Select(c => c.Name).Should().Equal("Ana", "Zoe");
        contacts.Should().OnlyContain(c => c.SupplierId == supplier.Id && c.CreateDateTime != default);
    }

    // ─── Uniqueness ────────────────────────────────────────────────────────────

    [Fact]
    public async Task Name_IsUniqueIgnoringCase_ExceptForTheRowItself()
    {
        var handler = new MaterialsHandler(_store);
        var material = await Added(handler, new Material { Name = "Cloro" });

        (await handler.CanAddUpdateAsync(new Material { Name = "CLORO" })).Should().BeFalse();
        (await handler.CanAddUpdateAsync(material)).Should().BeTrue();
    }

    [Fact]
    public async Task Ausencia_IsUniquePerEmployeeAndDay()
    {
        var handler = new AusenciasHandler(_store);
        var employee = Guid.NewGuid();
        await Added(handler, new Ausencia { EmployeeId = employee, Date = new DateTime(2026, 7, 8) });

        (await handler.CanAddUpdateAsync(new Ausencia { EmployeeId = employee, Date = new DateTime(2026, 7, 8, 14, 0, 0) })).Should().BeFalse();
        (await handler.CanAddUpdateAsync(new Ausencia { EmployeeId = Guid.NewGuid(), Date = new DateTime(2026, 7, 8) })).Should().BeTrue();
    }

    [Theory]
    [InlineData("104790037", false)]
    [InlineData("2-0479-0037", true)]
    [InlineData("", true)]
    [InlineData(null, true)]
    public async Task Employee_IsUniqueByCedulaDigits(string? cedula, bool permitted)
    {
        var handler = new EmployeesHandler(_store);
        await Added(handler, new Employee { FirstName = "Ana", Cedula = "1-0479-0037" });
        await Added(handler, new Employee { FirstName = "Sin cédula", Cedula = "" });

        (await handler.CanAddUpdateAsync(new Employee { Cedula = cedula })).Should().Be(permitted);
    }

    // ─── Delete guards ─────────────────────────────────────────────────────────

    [Fact]
    public async Task RowsInUse_CannotBeDeleted()
    {
        Guid material = Guid.NewGuid(), formula = Guid.NewGuid(), packing = Guid.NewGuid(), employee = Guid.NewGuid();
        await Added(new FormulasHandler(_store), new Formula { Name = "F", Materials = [new() { MaterialId = material }] });
        await Added(new PresentacionesHandler(_store), new Presentacion { Name = "P", FormulaId = formula, PackingId = packing });
        await Added(new AusenciasHandler(_store), new Ausencia { EmployeeId = employee });

        (await new MaterialsHandler(_store).CanBeDeletedAsync(material)).Should().BeFalse();
        (await new FormulasHandler(_store).CanBeDeletedAsync(formula)).Should().BeFalse();
        (await new PackingHandler(_store).CanBeDeletedAsync(packing)).Should().BeFalse();
        (await new EmployeesHandler(_store).CanBeDeletedAsync(employee)).Should().BeFalse();
        (await new MaterialsHandler(_store).CanBeDeletedAsync(Guid.NewGuid())).Should().BeTrue();
    }

    [Theory]
    [InlineData("material")]
    [InlineData("packing")]
    [InlineData("product")]
    public async Task Supplier_InUse_CannotBeDeleted(string usedBy)
    {
        var supplier = Guid.NewGuid();
        var added = usedBy switch
        {
            "material" => new MaterialsHandler(_store).AddAsync(new Material { Suppliers = [supplier] }),
            "packing"  => new PackingHandler(_store).AddAsync(new Packing { Suppliers = [supplier] }),
            _          => new ProductsHandler(_store).AddAsync(new Product { Suppliers = [supplier] }),
        };
        await added;

        (await new SuppliersHandler(_store).CanBeDeletedAsync(supplier)).Should().BeFalse();
    }

    // ─── Cascades ──────────────────────────────────────────────────────────────

    [Fact]
    public async Task RemovingAnEmployee_RemovesTheAccount()
    {
        var employees = new EmployeesHandler(_store);
        var accounts = new UserAccountsHandler(_store);
        var employee = await Added(employees, new Employee { FirstName = "Ana" });
        await Added(accounts, new UserAccount { EmployeeId = employee.Id, UserName = "ana" });

        (await employees.RemoveAsync(employee.Id)).Should().BeTrue();

        (await employees.GetListAsync()).Should().BeEmpty();
        (await accounts.GetListAsync()).Should().BeEmpty();
    }

    [Fact]
    public async Task RemovingASupplier_RemovesItsLinks()
    {
        var suppliers = new SuppliersHandler(_store);
        var supplier = await Added(suppliers, new Supplier { Name = "S" });
        var materials = new MaterialsHandler(_store);
        await Added(materials, new Material { Name = "M", Suppliers = [supplier.Id] });

        (await materials.GetSuppliersAsync()).Single().SupplierName.Should().Be("S");
        await suppliers.RemoveAsync(supplier.Id);

        (await materials.GetListAsync()).Single().Suppliers.Should().BeEmpty();
    }

    [Fact]
    public async Task RemovingATag_UnlinksItFromEveryTaggedEntity()
    {
        var tags = new SearchTagsHandler(_store);
        var tag = await Added(tags, new SearchTag { Name = "T" });
        var suppliers = new SuppliersHandler(_store);
        var materials = new MaterialsHandler(_store);
        var formulas = new FormulasHandler(_store);
        var products = new ProductsHandler(_store);
        var packings = new PackingHandler(_store);
        var presentaciones = new PresentacionesHandler(_store);
        await Added(suppliers, new Supplier { SearchTagsIds = [tag.Id] });
        await Added(materials, new Material { SearchTagsIds = [tag.Id] });
        await Added(formulas, new Formula { SearchTagsIds = [tag.Id] });
        await Added(products, new Product { SearchTagsIds = [tag.Id] });
        await Added(packings, new Packing { SearchTagsIds = [tag.Id] });
        await Added(presentaciones, new Presentacion { SearchTagsIds = [tag.Id] });

        (await materials.GetListAsync([tag.Id])).Should().HaveCount(1);
        await tags.RemoveAsync(tag.Id);

        (await suppliers.GetAllTagsAsync()).Should().BeEmpty();
        (await materials.GetAllTagsAsync()).Should().BeEmpty();
        (await formulas.GetAllTagsAsync()).Should().BeEmpty();
        (await products.GetAllTagsAsync()).Should().BeEmpty();
        (await packings.GetAllTagsAsync()).Should().BeEmpty();
        (await presentaciones.GetAllTagsAsync()).Should().BeEmpty();
    }
}

public class JsonSampleDataTests : JsonFolderTest
{
    [Fact]
    public async Task SampleData_LoadsWithResolvableReferences()
    {
        SampleData.CopyIfEmpty(Folder);
        var store = NewStore();

        var tags = Ids(store.Load<SearchTag>());
        var suppliers = Ids(store.Load<Supplier>());
        var materials = Ids(store.Load<Material>());
        var formulas = Ids(store.Load<Formula>());
        var packings = Ids(store.Load<Packing>());
        var employees = Ids(store.Load<Employee>());

        store.Load<Material>().SelectMany(m => m.Suppliers).Should().BeSubsetOf(suppliers);
        store.Load<Packing>().SelectMany(p => p.Suppliers).Should().BeSubsetOf(suppliers);
        store.Load<Product>().Should().NotBeEmpty().And.Subject.SelectMany(p => p.Suppliers).Should().BeSubsetOf(suppliers);
        store.Load<Material>().SelectMany(m => m.SearchTagsIds).Should().BeSubsetOf(tags);
        store.Load<Formula>().SelectMany(f => f.Materials).Select(m => m.MaterialId).Should().BeSubsetOf(materials);
        store.Load<Presentacion>().Select(p => p.FormulaId).Should().NotBeEmpty().And.BeSubsetOf(formulas);
        store.Load<Presentacion>().Select(p => p.PackingId).Should().BeSubsetOf(packings);
        store.Load<Ausencia>().Select(a => a.EmployeeId).Should().NotBeEmpty().And.BeSubsetOf(employees);
        store.Load<UserAccount>().Select(a => a.EmployeeId).Should().ContainSingle().And.BeSubsetOf(employees);

        var account = await new LoginService(new UserAccountsHandler(store)).ValidateCredentialsAsync("admin", "admin");
        account!.Access.Should().Be(AccessLevel.Admin);
    }

    [Fact]
    public void SampleData_NeverOverwritesExistingFiles()
    {
        File.WriteAllText(Path.Combine(Folder, "searchtags.json"), "[]");

        SampleData.CopyIfEmpty(Folder);

        Directory.GetFiles(Folder).Should().ContainSingle();
        File.ReadAllText(Path.Combine(Folder, "searchtags.json")).Should().Be("[]");
    }

    private static List<Guid> Ids(IEnumerable<Models.BaseItems.BaseItem> items) => items.Select(i => i.Id).ToList();
}

public class DataSourceSelectionTests : JsonFolderTest
{
    private IServiceCollection Register(string? dataSource)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["DataSource"] = dataSource, ["FolderPath"] = Folder })
            .Build();

        var services = new ServiceCollection();
        services.RegistryServices(configuration);
        return services;
    }

    private static string ImplementationAssembly(IServiceCollection services) =>
        services.Single(s => s.ServiceType == typeof(IMaterialsHandler)).ImplementationType!.Assembly.GetName().Name!;

    [Theory]
    [InlineData(null, "Filtec.Data.Json")]
    [InlineData("json", "Filtec.Data.Json")]
    [InlineData("Sql", "Filtec.Data.Sql")]
    public void DataSource_PicksTheBackend(string? dataSource, string assembly)
        => ImplementationAssembly(Register(dataSource)).Should().Be(assembly);

    [Fact]
    public void UnknownDataSource_StopsStartup()
        => FluentActions.Invoking(() => Register("Sqlite")).Should().Throw<InvalidOperationException>().WithMessage("*Sqlite*");
}
