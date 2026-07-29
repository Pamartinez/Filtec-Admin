using Filtec.Models;

namespace Filtec.Admin.Tests;

public class AccessPolicyTests
{
    [Theory]
    // Admin sees everything
    [InlineData(AccessLevel.Admin, "catalogo", true)]
    [InlineData(AccessLevel.Admin, "materiales", true)]
    [InlineData(AccessLevel.Admin, "empleados", true)]
    [InlineData(AccessLevel.Admin, "ausencias", true)]
    // Editor: everything except Administración (empleados + ausencias)
    [InlineData(AccessLevel.Editor, "catalogo", true)]
    [InlineData(AccessLevel.Editor, "materiales", true)]
    [InlineData(AccessLevel.Editor, "empleados", false)]
    [InlineData(AccessLevel.Editor, "ausencias", false)]
    // Viewer: same module visibility as Editor
    [InlineData(AccessLevel.Viewer, "productos", true)]
    [InlineData(AccessLevel.Viewer, "empleados", false)]
    [InlineData(AccessLevel.Viewer, "ausencias", false)]
    // Catálogo: only the Catálogo module
    [InlineData(AccessLevel.Catalogo, "catalogo", true)]
    [InlineData(AccessLevel.Catalogo, "materiales", false)]
    [InlineData(AccessLevel.Catalogo, "empleados", false)]
    [InlineData(AccessLevel.Catalogo, "ausencias", false)]
    public void CanAccessModule_MatchesMatrix(AccessLevel level, string moduleKey, bool expected)
    {
        AccessPolicy.CanAccessModule(level, moduleKey).Should().Be(expected);
    }

    [Theory]
    [InlineData(AccessLevel.Admin, true)]
    [InlineData(AccessLevel.Editor, true)]
    [InlineData(AccessLevel.Viewer, false)]
    [InlineData(AccessLevel.Catalogo, false)]
    public void CanCreateEditDelete_OnlyAdminAndEditor(AccessLevel level, bool expected)
    {
        AccessPolicy.CanCreate(level).Should().Be(expected);
        AccessPolicy.CanEdit(level).Should().Be(expected);
        AccessPolicy.CanDelete(level).Should().Be(expected);
    }

    [Theory]
    [InlineData(AccessLevel.Admin, true)]
    [InlineData(AccessLevel.Editor, true)]
    [InlineData(AccessLevel.Viewer, true)]
    [InlineData(AccessLevel.Catalogo, false)]
    public void CanExport_AllExceptCatalogo(AccessLevel level, bool expected)
    {
        AccessPolicy.CanExport(level).Should().Be(expected);
    }
}
