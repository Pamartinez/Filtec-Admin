using Filtec.Data.Interface;
using Filtec.Models;

namespace Filtec.Admin.Tests;

/// <summary>
/// Nothing stopped two records sharing a name, so "Cloro" could exist five times and the lists gave no
/// way to tell them apart. Uniqueness is case- and whitespace-insensitive, and skips the record being
/// edited.
///
/// These cover the SERVICE side, which owns the message and the trimming. The comparison itself lives in
/// the handler as <c>CanAddUpdateAsync</c> — a single COUNT — so the mock stands in for a one-row table; it
/// compares EXACTLY, which is what makes the "  Cloro  " case prove the service trimmed before asking.
///
/// The handler side — casing and accent sensitivity — comes from the column collation
/// (SQL_Latin1_General_CP1_CI_AS) and is exercised only by <c>qa/specs/validation-guards.spec.mjs</c>. No
/// xUnit test constructs a SQL handler, so nothing here proves the collation behaves as assumed.
///
/// The guard takes the whole ITEM, not a name: the key is the name for the six tagged entities,
/// <c>(EmployeeId, Date)</c> for Ausencias and the cédula's digits for Empleados. Everything below that
/// used to compare keys in C# is therefore now a forwarding assertion — the comparison moved into each
/// handler's <c>SqlCanAddUpdate</c>, where only the browser suite can reach it.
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
        // Stands in for a table holding exactly one row, "Cloro", owned by ExistingId. Returns true =
        // PERMITTED, so the service never negates. Compares the name verbatim on purpose: the service is
        // responsible for trimming before it asks.
        _materials.Setup(h => h.CanAddUpdateAsync(It.IsAny<Material>()))
                  .ReturnsAsync((Material m) =>
                      !(string.Equals(m.Name, "Cloro", StringComparison.OrdinalIgnoreCase) && m.Id != ExistingId));
        _materials.Setup(h => h.AddAsync(It.IsAny<Material>())).ReturnsAsync(true);
        _materials.Setup(h => h.UpdateAsync(It.IsAny<Material>())).ReturnsAsync(true);

        // Moq's default for an unstubbed Task<bool> is FALSE, which now reads as "not permitted" and
        // refuses every save. Any handler reached through SaveGuardService therefore has to stub this.
        _employees.Setup(h => h.CanAddUpdateAsync(It.IsAny<Employee>())).ReturnsAsync(true);
        _ausencias.Setup(h => h.CanAddUpdateAsync(It.IsAny<Ausencia>())).ReturnsAsync(true);

        _employees.Setup(h => h.AddAsync(It.IsAny<Employee>())).ReturnsAsync(true);
        _employees.Setup(h => h.UpdateAsync(It.IsAny<Employee>())).ReturnsAsync(true);
        _accounts.Setup(h => h.AddAsync(It.IsAny<UserAccount>())).ReturnsAsync(true);
        _employees.Setup(h => h.GetListAsync()).ReturnsAsync([]);
        _ausencias.Setup(h => h.AddAsync(It.IsAny<Ausencia>())).ReturnsAsync(true);
    }

    private MaterialesService Materiales() => new(_materials.Object, TestAccess.Admin);
    private EmpleadosService Empleados() => new(_employees.Object, _accounts.Object, TestAccess.Admin);
    private AusenciasService Ausencias() => new(_ausencias.Object, _employees.Object, TestAccess.Admin);

    // ─── Entity names ──────────────────────────────────────────────────────────

    [Theory]
    [InlineData("Cloro")]
    [InlineData("cloro")]
    [InlineData("CLORO")]
    [InlineData("ClOrO")]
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
    public async Task AddAsync_EmptyName_ReachesTheGuardAndIsStillLeftToTheFormsRequiredRule()
    {
        // CHANGED DELIBERATELY. The service used to short-circuit on an empty name and never ask the
        // handler, so that a blank field reported [Required] rather than "already exists". That skip also
        // silently disabled the guard for any entity whose Name is ALWAYS empty — which is exactly
        // Ausencias, whose key is (EmployeeId, Date). The skip is gone; each entity's SqlCanAddUpdate is
        // now the whole rule.
        //
        // Emptiness is still the modal's [Required] — every name-keyed modal marks Nombre Required, so a
        // blank name does not reach the service in the app. What changed is only that nothing in the
        // SERVICE prevents it any more.
        var result = await Materiales().AddAsync(new Material { Name = "" });

        result.Success.Should().BeTrue("an empty name is not a clash — the one seeded row is \"Cloro\"");
        _materials.Verify(h => h.CanAddUpdateAsync(It.IsAny<Material>()), Times.Once);
    }

    // ─── The point of the whole change ─────────────────────────────────────────

    [Fact]
    public async Task AddAsync_AsksTheHandlerAndNeverLoadsTheWholeList()
    {
        // The duplicate check used to call GetListAsync(), which on SQL is a SELECT * plus one child-row
        // query PER ROW. If this assertion ever fails, that cost is back.
        var result = await Materiales().AddAsync(new Material { Name = "Sosa Cáustica" });

        result.Success.Should().BeTrue();
        _materials.Verify(h => h.CanAddUpdateAsync(It.Is<Material>(m => m.Name == "Sosa Cáustica")), Times.Once);
        _materials.Verify(h => h.GetListAsync(), Times.Never);
    }

    [Fact]
    public async Task AddAsync_SurroundingSpaces_TrimmedBeforeAskingAndBeforeStoring()
    {
        // Trimming has to happen on the way in, not just inside the comparison: the stored value is what
        // the SQL predicate and the UNIQUE indexes compare, and `=` ignores trailing blanks but not
        // leading ones. So "  Sosa  " must reach the handler AND the table as "Sosa".
        Material? saved = null;
        _materials.Setup(h => h.AddAsync(It.IsAny<Material>()))
                  .Callback<Material>(m => saved = m)
                  .ReturnsAsync(true);

        var result = await Materiales().AddAsync(new Material { Name = "  Sosa  " });

        result.Success.Should().BeTrue();
        saved!.Name.Should().Be("Sosa");
        _materials.Verify(h => h.CanAddUpdateAsync(It.Is<Material>(m => m.Name == "Sosa")), Times.Once);
    }

    [Fact]
    public async Task AddAsync_CheckThrows_NothingIsWritten()
    {
        // Reads rethrow (Handler.ExecuteAsync), so an unreadable guard surfaces as an exception rather
        // than as "the name is free". Failing the save is the point — BaseModal.HandleSave catches it and
        // shows a message. What must never happen is the write going ahead.
        _materials.Setup(h => h.CanAddUpdateAsync(It.IsAny<Material>()))
                  .ThrowsAsync(new InvalidOperationException("connection failed"));

        var act = async () => await Materiales().AddAsync(new Material { Name = "Sosa" });

        await act.Should().ThrowAsync<InvalidOperationException>();
        _materials.Verify(h => h.AddAsync(It.IsAny<Material>()), Times.Never);
    }

    // ─── Ausencias: a key that is not a name ───────────────────────────────────
    //
    // An absence has no Name, so it used to be the one module that opted OUT of the guards entirely.
    // Now it goes through the same SaveGuardService as everything else and the handler's statement keys
    // on (EmployeeId, Date). That comparison is SQL, so these two only prove the wiring.

    [Fact]
    public async Task Ausencia_AddAsync_DateFree_Succeeds()
    {
        var result = await Ausencias().AddAsync(new Ausencia { EmployeeId = Guid.NewGuid(), Days = 1m });

        result.Success.Should().BeTrue();
        _ausencias.Verify(h => h.AddAsync(It.IsAny<Ausencia>()), Times.Once);
        // Asked the handler rather than scanning the table — the whole point of the change.
        _ausencias.Verify(h => h.CanAddUpdateAsync(It.IsAny<Ausencia>()), Times.Once);
        _ausencias.Verify(h => h.GetListAsync(), Times.Never);
    }

    [Fact]
    public async Task Ausencia_AddAsync_DateTaken_RefusedWithItsOwnMessage()
    {
        // The message is the entity's, not "Ya existe un registro con ese nombre." — which is why the
        // guard returns a ServiceResult instead of a bool.
        _ausencias.Setup(h => h.CanAddUpdateAsync(It.IsAny<Ausencia>())).ReturnsAsync(false);

        var result = await Ausencias().AddAsync(
            new Ausencia { EmployeeId = Guid.NewGuid(), Days = 1m, Date = new DateTime(2026, 7, 8) });

        result.Success.Should().BeFalse();
        result.Error.Should().Be("Ya existe una ausencia registrada para ese empleado en esa fecha.");
        _ausencias.Verify(h => h.AddAsync(It.IsAny<Ausencia>()), Times.Never);
    }

    // ─── Empleados: cédula and login, not name ─────────────────────────────────
    //
    // Two employees genuinely can be called "José Rodríguez", so the name is not the identity here.

    // EmpleadosService is not a BaseService — its writes carry an account and a password — so it calls
    // the handler guard directly rather than overriding CanAddUpdateAsync. The digits-only comparison
    // ("1-0479-0037" must clash with "104790037") moved into EmployeesHandler.SqlCanAddUpdate, so it is
    // no longer reachable from here; qa/specs/validation-guards.spec.mjs is what proves the two formats
    // collide. These prove the service asks, and maps the answer to the right message.

    [Fact]
    public async Task Empleado_AddAsync_CedulaAlreadyRegistered_Refused()
    {
        _employees.Setup(h => h.CanAddUpdateAsync(It.IsAny<Employee>())).ReturnsAsync(false);

        var result = await Empleados().AddAsync(
            new Employee { FirstName = "Ana", LastName = "Ruiz", Cedula = "104790037" }, null, null);

        result.Success.Should().BeFalse();
        result.Error.Should().Be("Ya existe un empleado con esa cédula.");
        _employees.Verify(h => h.AddAsync(It.IsAny<Employee>()), Times.Never);
        // Asked the handler instead of loading every employee.
        _employees.Verify(h => h.GetListAsync(), Times.Never);
    }

    [Fact]
    public async Task Empleado_AddAsync_NoCedula_NeverAsksTheGuard()
    {
        // A blank cédula is the form's rule. The predicate would otherwise match every other employee
        // who also has none and report a clash for a field simply left empty.
        var result = await Empleados().AddAsync(
            new Employee { FirstName = "Ana", LastName = "Ruiz", Cedula = null }, null, null);

        result.Success.Should().BeTrue();
        _employees.Verify(h => h.CanAddUpdateAsync(It.IsAny<Employee>()), Times.Never);
    }

    [Fact]
    public async Task Empleado_UpdateAsync_KeepsItsOwnCedula_Succeeds()
    {
        // The handler's `Id <> @Id` is what excludes the row being edited; the constructor's stub
        // permits, standing in for that.
        var result = await Empleados().UpdateAsync(
            new Employee { Id = ExistingId, FirstName = "Ana", LastName = "Ruiz", Cedula = "1-0479-0037" },
            null, null);

        result.Success.Should().BeTrue();
    }

    [Fact]
    public async Task Empleado_TwoPeopleSameName_Allowed()
    {
        // The name is not the identity here, so a duplicate name never reaches a uniqueness rule at all.
        var result = await Empleados().AddAsync(
            new Employee { FirstName = "José", LastName = "Rodríguez", Cedula = "2-0123-0456" }, null, null);

        result.Success.Should().BeTrue();
    }

    [Theory]
    [InlineData("aruiz")]
    [InlineData("ARuiz")]
    public async Task Empleado_AddAsync_UserNameTaken_Refused(string userName)
    {
        // UserAccounts.UserName has no UNIQUE constraint, so a shared login makes sign-in ambiguous
        // rather than merely untidy. Looked up by name now instead of scanning every account — the mock
        // stands in for the handler's UPPER(UserName) = UPPER(@UserName).
        _accounts.Setup(h => h.GetByUserNameAsync(It.IsAny<string>()))
                 .ReturnsAsync((string name) => string.Equals(name, "aruiz", StringComparison.OrdinalIgnoreCase)
                     ? new UserAccount { EmployeeId = ExistingId, UserName = "aruiz" }
                     : null);

        var result = await Empleados().AddAsync(
            new Employee { FirstName = "Ana", LastName = "Solís" },
            new UserAccount { UserName = userName, Access = AccessLevel.Viewer },
            "secret");

        result.Success.Should().BeFalse();
        result.Error.Should().Be("Ese nombre de usuario ya está en uso.");
        _employees.Verify(h => h.AddAsync(It.IsAny<Employee>()), Times.Never);
        _accounts.Verify(h => h.AddAsync(It.IsAny<UserAccount>()), Times.Never);
        _accounts.Verify(h => h.GetListAsync(), Times.Never);
    }

    [Fact]
    public async Task Empleado_UpdateAsync_KeepsItsOwnUserName_Succeeds()
    {
        // Its own account is not a clash, or an employee could never be saved twice.
        _accounts.Setup(h => h.GetByUserNameAsync(It.IsAny<string>()))
                 .ReturnsAsync(new UserAccount { EmployeeId = ExistingId, UserName = "aruiz" });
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
