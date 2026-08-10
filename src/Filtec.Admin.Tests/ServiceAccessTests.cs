using Filtec.Data.Interface;
using Filtec.Models;

namespace Filtec.Admin.Tests;

/// <summary>
/// AccessPolicy used to be checked in MainLayout and BaseTable only, so anything that reached a
/// service could write regardless of role — and in Blazor Server a client can dispatch an event at a
/// handler that is merely <c>Disabled</c>, because the delegate is still in the render tree. These
/// assert the rule now holds below the UI, and that a refusal never touches the handler.
/// </summary>
public class ServiceAccessTests
{
    private readonly Mock<IMaterialsHandler> _materials = new();
    private readonly Mock<IAusenciasHandler> _ausencias = new();
    private readonly Mock<IEmployeesHandler> _employees = new();
    private readonly Mock<IUserAccountsHandler> _accounts = new();
    private readonly Mock<ISearchTagsHandler> _tags = new();

    public ServiceAccessTests()
    {
        // Every guard permits — this file is about access levels, not the guards. Stated rather than left
        // to Moq's default, which is false and now means "refused".
        _materials.Setup(h => h.CanAddUpdateAsync(It.IsAny<Material>())).ReturnsAsync(true);
        _materials.Setup(h => h.CanBeDeletedAsync(It.IsAny<Guid>())).ReturnsAsync(true);
        _materials.Setup(h => h.AddAsync(It.IsAny<Material>())).ReturnsAsync(true);
        _materials.Setup(h => h.UpdateAsync(It.IsAny<Material>())).ReturnsAsync(true);
        _materials.Setup(h => h.RemoveAsync(It.IsAny<Guid>())).ReturnsAsync(true);

        _ausencias.Setup(h => h.CanAddUpdateAsync(It.IsAny<Ausencia>())).ReturnsAsync(true);
        _ausencias.Setup(h => h.CanBeDeletedAsync(It.IsAny<Guid>())).ReturnsAsync(true);
        _ausencias.Setup(h => h.AddAsync(It.IsAny<Ausencia>())).ReturnsAsync(true);
        _ausencias.Setup(h => h.RemoveAsync(It.IsAny<Guid>())).ReturnsAsync(true);

        _employees.Setup(h => h.CanAddUpdateAsync(It.IsAny<Employee>())).ReturnsAsync(true);
        _employees.Setup(h => h.GetListAsync()).ReturnsAsync([]);
        _employees.Setup(h => h.AddAsync(It.IsAny<Employee>())).ReturnsAsync(true);
        _employees.Setup(h => h.RemoveAsync(It.IsAny<Guid>())).ReturnsAsync(true);
        _employees.Setup(h => h.CanBeDeletedAsync(It.IsAny<Guid>())).ReturnsAsync(true);
        _accounts.Setup(h => h.GetListAsync()).ReturnsAsync([]);

        _tags.Setup(h => h.GetListAsync()).ReturnsAsync([]);
        _tags.Setup(h => h.CanAddUpdateAsync(It.IsAny<SearchTag>())).ReturnsAsync(true);
        _tags.Setup(h => h.AddAsync(It.IsAny<SearchTag>())).ReturnsAsync(true);
    }

    private MaterialesService Materiales(AccessLevel level) => new(_materials.Object, TestAccess.As(level));
    private AusenciasService Ausencias(AccessLevel level) => new(_ausencias.Object, _employees.Object, TestAccess.As(level));
    private EmpleadosService Empleados(AccessLevel level) => new(_employees.Object, _accounts.Object, TestAccess.As(level));

    // ─── The verb checks, on a module every level may open ─────────────────────

    [Theory]
    [InlineData(AccessLevel.Viewer)]
    [InlineData(AccessLevel.Catalogo)]
    public async Task AddAsync_LevelCannotCreate_RefusedWithoutTouchingHandler(AccessLevel level)
    {
        var result = await Materiales(level).AddAsync(new Material { Name = "Cloro" });

        result.Success.Should().BeFalse();
        result.Error.Should().Be(AccessGuard.DeniedMessage);
        _materials.Verify(h => h.AddAsync(It.IsAny<Material>()), Times.Never);
    }

    [Theory]
    [InlineData(AccessLevel.Viewer)]
    [InlineData(AccessLevel.Catalogo)]
    public async Task UpdateAsync_LevelCannotEdit_RefusedWithoutTouchingHandler(AccessLevel level)
    {
        var result = await Materiales(level).UpdateAsync(new Material { Id = Guid.NewGuid(), Name = "Cloro" });

        result.Success.Should().BeFalse();
        _materials.Verify(h => h.UpdateAsync(It.IsAny<Material>()), Times.Never);
    }

    [Theory]
    [InlineData(AccessLevel.Viewer)]
    [InlineData(AccessLevel.Catalogo)]
    public async Task RemoveAsync_LevelCannotDelete_RefusedBeforeTheInUseCheck(AccessLevel level)
    {
        var result = await Materiales(level).RemoveAsync(Guid.NewGuid());

        result.Success.Should().BeFalse();
        result.Error.Should().Be(AccessGuard.DeniedMessage);
        // Order matters: an unauthorised caller must not learn whether the record is referenced.
        _materials.Verify(h => h.CanBeDeletedAsync(It.IsAny<Guid>()), Times.Never);
        _materials.Verify(h => h.RemoveAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Theory]
    [InlineData(AccessLevel.Admin)]
    [InlineData(AccessLevel.Editor)]
    public async Task AddAsync_LevelMayCreate_Succeeds(AccessLevel level)
    {
        var result = await Materiales(level).AddAsync(new Material { Name = "Cloro" });

        result.Success.Should().BeTrue();
        _materials.Verify(h => h.AddAsync(It.IsAny<Material>()), Times.Once);
    }

    // ─── The module check, which the verb check alone does not cover ───────────
    //
    // Editor satisfies CanCreate/CanEdit/CanDelete but CanAccessModule keeps it out of Administración,
    // so Empleados and Ausencias need both halves.

    [Fact]
    public async Task Ausencias_EditorMayCreateElsewhereButNotHere_Refused()
    {
        var result = await Ausencias(AccessLevel.Editor).AddAsync(new Ausencia { Days = 1m });

        result.Success.Should().BeFalse();
        result.Error.Should().Be(AccessGuard.DeniedMessage);
        _ausencias.Verify(h => h.AddAsync(It.IsAny<Ausencia>()), Times.Never);
    }

    [Fact]
    public async Task Ausencias_Admin_Succeeds()
    {
        var result = await Ausencias(AccessLevel.Admin).AddAsync(new Ausencia { Days = 1m });

        result.Success.Should().BeTrue();
        _ausencias.Verify(h => h.AddAsync(It.IsAny<Ausencia>()), Times.Once);
    }

    [Fact]
    public async Task Empleados_EditorAdd_Refused()
    {
        var result = await Empleados(AccessLevel.Editor)
            .AddAsync(new Employee { FirstName = "Ana", LastName = "Ruiz" }, null, null);

        result.Success.Should().BeFalse();
        result.Error.Should().Be(AccessGuard.DeniedMessage);
        _employees.Verify(h => h.AddAsync(It.IsAny<Employee>()), Times.Never);
    }

    [Fact]
    public async Task Empleados_EditorRemove_RefusedBeforeTheAusenciasCheck()
    {
        var result = await Empleados(AccessLevel.Editor).RemoveAsync(Guid.NewGuid());

        result.Success.Should().BeFalse();
        _employees.Verify(h => h.CanBeDeletedAsync(It.IsAny<Guid>()), Times.Never);
        _employees.Verify(h => h.RemoveAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task Empleados_Admin_Succeeds()
    {
        var result = await Empleados(AccessLevel.Admin)
            .AddAsync(new Employee { FirstName = "Ana", LastName = "Ruiz" }, null, null);

        result.Success.Should().BeTrue();
    }

    // ─── The write that bypasses BaseService entirely ──────────────────────────

    [Fact]
    public async Task ResolveTagsAsync_ViewerWithNewNames_CreatesNothingAndKeepsExistingIds()
    {
        // TagSelector calls this from inside every parent modal's save, and it goes straight to the
        // handler — so BaseService.AddAsync's guard never sees it.
        var existing = Guid.NewGuid();
        var service = new SearchTagsServices(_tags.Object, TestAccess.As(AccessLevel.Viewer));

        var result = await service.ResolveTagsAsync([existing], ["Nueva Etiqueta"]);

        result.Should().Equal(existing);
        _tags.Verify(h => h.AddAsync(It.IsAny<SearchTag>()), Times.Never);
    }

    [Fact]
    public async Task ResolveTagsAsync_EditorWithNewNames_CreatesTheTag()
    {
        var service = new SearchTagsServices(_tags.Object, TestAccess.As(AccessLevel.Editor));

        var result = await service.ResolveTagsAsync([], ["Nueva Etiqueta"]);

        result.Should().HaveCount(1);
        _tags.Verify(h => h.AddAsync(It.Is<SearchTag>(t => t.Name == "Nueva Etiqueta")), Times.Once);
    }
}
