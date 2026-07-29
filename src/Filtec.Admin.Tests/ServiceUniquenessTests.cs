using Filtec.Data.Interface;
using Filtec.Models;

namespace Filtec.Admin.Tests;

/// <summary>
/// Nothing stopped two records sharing a name: no UNIQUE constraint in either backend and no service
/// check, so "Cloro" could exist five times and the lists gave no way to tell them apart. Uniqueness
/// is case- and whitespace-insensitive, and skips the record being edited.
/// </summary>
public class ServiceUniquenessTests
{
    private readonly Mock<IMaterialsHandler> _materials = new();
    private readonly Mock<IEmployeesHandler> _employees = new();
    private readonly Mock<IUserAccountsHandler> _accounts = new();
    private readonly Mock<IAusenciasHandler> _ausencias = new();

    private static readonly Guid ExistingId = Guid.NewGuid();

    public ServiceUniquenessTests()
    {
        _materials.Setup(h => h.GetListAsync())
                  .ReturnsAsync([new Material { Id = ExistingId, Name = "Cloro" }]);
        _materials.Setup(h => h.AddAsync(It.IsAny<Material>())).ReturnsAsync(true);
        _materials.Setup(h => h.UpdateAsync(It.IsAny<Material>())).ReturnsAsync(true);

        _employees.Setup(h => h.AddAsync(It.IsAny<Employee>())).ReturnsAsync(true);
        _employees.Setup(h => h.UpdateAsync(It.IsAny<Employee>())).ReturnsAsync(true);
        _accounts.Setup(h => h.AddAsync(It.IsAny<UserAccount>())).ReturnsAsync(true);
        _accounts.Setup(h => h.GetListAsync()).ReturnsAsync([]);
        _employees.Setup(h => h.GetListAsync()).ReturnsAsync([]);
    }

    private MaterialesService Materiales() => new(_materials.Object, TestAccess.Admin);
    private EmpleadosService Empleados() => new(_employees.Object, _accounts.Object, _ausencias.Object, TestAccess.Admin);

    // ─── Entity names ──────────────────────────────────────────────────────────

    [Theory]
    [InlineData("Cloro")]
    [InlineData("cloro")]
    [InlineData("CLORO")]
    [InlineData("  Cloro  ")]
    public async Task AddAsync_NameAlreadyTaken_Refused(string name)
    {
        var result = await Materiales().AddAsync(new Material { Name = name });

        result.Success.Should().BeFalse();
        result.Error.Should().Be("Ya existe un material con ese nombre.");
        _materials.Verify(h => h.AddAsync(It.IsAny<Material>()), Times.Never);
    }

    [Fact]
    public async Task AddAsync_NameFree_Succeeds()
    {
        var result = await Materiales().AddAsync(new Material { Name = "Sosa Cáustica" });

        result.Success.Should().BeTrue();
        _materials.Verify(h => h.AddAsync(It.IsAny<Material>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_RecordKeepsItsOwnName_Succeeds()
    {
        // The clash check has to exclude the row being edited, or no record could ever be saved twice.
        var result = await Materiales().UpdateAsync(new Material { Id = ExistingId, Name = "Cloro" });

        result.Success.Should().BeTrue();
        _materials.Verify(h => h.UpdateAsync(It.IsAny<Material>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_RenamedOntoAnotherRecord_Refused()
    {
        var result = await Materiales().UpdateAsync(new Material { Id = Guid.NewGuid(), Name = "Cloro" });

        result.Success.Should().BeFalse();
        _materials.Verify(h => h.UpdateAsync(It.IsAny<Material>()), Times.Never);
    }

    [Fact]
    public async Task AddAsync_EmptyName_LeftToTheFormsRequiredRule()
    {
        // Reporting "already exists" for a field the user simply left blank would be misleading, and
        // emptiness is already the modal's [Required].
        var result = await Materiales().AddAsync(new Material { Name = "" });

        result.Success.Should().BeTrue();
    }

    // ─── Empleados: cédula and login, not name ─────────────────────────────────
    //
    // Two employees genuinely can be called "José Rodríguez", so the name is not the identity here.

    [Theory]
    [InlineData("1-0479-0037")]
    [InlineData("104790037")]
    public async Task Empleado_AddAsync_CedulaAlreadyRegistered_Refused(string cedula)
    {
        _employees.Setup(h => h.GetListAsync())
                  .ReturnsAsync([new Employee { Id = ExistingId, Cedula = "1-0479-0037" }]);

        var result = await Empleados().AddAsync(
            new Employee { FirstName = "Ana", LastName = "Ruiz", Cedula = cedula }, null, null);

        result.Success.Should().BeFalse();
        result.Error.Should().Be("Ya existe un empleado con esa cédula.");
        _employees.Verify(h => h.AddAsync(It.IsAny<Employee>()), Times.Never);
    }

    [Fact]
    public async Task Empleado_UpdateAsync_KeepsItsOwnCedula_Succeeds()
    {
        _employees.Setup(h => h.GetListAsync())
                  .ReturnsAsync([new Employee { Id = ExistingId, Cedula = "1-0479-0037" }]);

        var result = await Empleados().UpdateAsync(
            new Employee { Id = ExistingId, FirstName = "Ana", LastName = "Ruiz", Cedula = "1-0479-0037" },
            null, null);

        result.Success.Should().BeTrue();
    }

    [Fact]
    public async Task Empleado_TwoPeopleSameName_Allowed()
    {
        _employees.Setup(h => h.GetListAsync())
                  .ReturnsAsync([new Employee { Id = ExistingId, FirstName = "José", LastName = "Rodríguez", Cedula = "1-0479-0037" }]);

        var result = await Empleados().AddAsync(
            new Employee { FirstName = "José", LastName = "Rodríguez", Cedula = "2-0123-0456" }, null, null);

        result.Success.Should().BeTrue();
    }

    [Theory]
    [InlineData("aruiz")]
    [InlineData("ARuiz")]
    public async Task Empleado_AddAsync_UserNameTaken_Refused(string userName)
    {
        // UserAccounts.UserName has no UNIQUE constraint and GetByUserNameAsync returns whichever row
        // it finds first, so a shared login makes sign-in ambiguous rather than merely untidy.
        _accounts.Setup(h => h.GetListAsync())
                 .ReturnsAsync([new UserAccount { EmployeeId = ExistingId, UserName = "aruiz" }]);

        var result = await Empleados().AddAsync(
            new Employee { FirstName = "Ana", LastName = "Solís" },
            new UserAccount { UserName = userName, Access = AccessLevel.Viewer },
            "secret");

        result.Success.Should().BeFalse();
        result.Error.Should().Be("Ese nombre de usuario ya está en uso.");
        _employees.Verify(h => h.AddAsync(It.IsAny<Employee>()), Times.Never);
        _accounts.Verify(h => h.AddAsync(It.IsAny<UserAccount>()), Times.Never);
    }

    [Fact]
    public async Task Empleado_UpdateAsync_KeepsItsOwnUserName_Succeeds()
    {
        _accounts.Setup(h => h.GetListAsync())
                 .ReturnsAsync([new UserAccount { EmployeeId = ExistingId, UserName = "aruiz" }]);
        _accounts.Setup(h => h.GetByEmployeeAsync(ExistingId))
                 .ReturnsAsync(new UserAccount { EmployeeId = ExistingId, UserName = "aruiz", Password = "old" });
        _accounts.Setup(h => h.UpdateAsync(It.IsAny<UserAccount>())).ReturnsAsync(true);

        var result = await Empleados().UpdateAsync(
            new Employee { Id = ExistingId, FirstName = "Ana", LastName = "Ruiz" },
            new UserAccount { UserName = "aruiz", Access = AccessLevel.Viewer },
            null);

        result.Success.Should().BeTrue();
    }
}
