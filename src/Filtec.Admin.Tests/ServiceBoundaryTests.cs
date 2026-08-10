using System.Xml.Linq;

namespace Filtec.Admin.Tests;

/// <summary>
/// Keeps the data layer unreachable from the web project.
/// <para>
/// <c>AccessPolicy</c> is enforced in <c>BaseService.AddAsync/UpdateAsync/RemoveAsync</c>. The handlers
/// below them check nothing and are registered as singletons, so a component that injected
/// <c>IMaterialsHandler</c> directly would write to the database with no permission check at all — no
/// compiler error, no failing test, nothing to notice.
/// </para>
/// <para>
/// Two project-file facts make that impossible rather than merely unusual: <c>Filtec.Admin</c> does not
/// reference the data layer, and <c>Filtec.Services</c> marks its own data references
/// <c>PrivateAssets="all"</c> so they do not flow transitively. Both look like clutter and both are
/// one "tidy-up" away from being removed, which is what this test exists to prevent. The real
/// enforcement is the compile error; this is the explanation that fails loudly.
/// </para>
/// </summary>
public class ServiceBoundaryTests
{
    [Fact]
    public void WebProject_DoesNotReferenceTheDataLayer()
    {
        // Arrange + Act
        var references = ProjectReferencesOf("Filtec.Admin");

        // Assert
        references.Should().NotBeEmpty("the project file must have been found and parsed");
        references.Should().NotContain(r => r.Contains("Filtec.Data"),
            "a component could then inject a handler and bypass every AccessPolicy check. The handlers are " +
            "registered by Filtec.Services.RegistryServices precisely so this project never needs them.");
    }

    [Fact]
    public void ServiceProject_KeepsTheDataLayerPrivate()
    {
        // Arrange
        var project = XDocument.Load(ProjectPath("Filtec.Services"));

        // Act
        var dataReferences = project.Descendants("ProjectReference")
            .Where(e => (e.Attribute("Include")?.Value ?? "").Contains("Filtec.Data"))
            .ToList();

        // Assert
        dataReferences.Should().HaveCount(2, "Filtec.Services references Data.Interface and Data.Sql");

        foreach (var reference in dataReferences)
        {
            var privateAssets = reference.Attribute("PrivateAssets")?.Value
                                ?? reference.Element("PrivateAssets")?.Value;

            // "compile", never "all": "all" also cuts the runtime flow, which drops
            // Microsoft.Data.SqlClient from the web project's output and the app then throws
            // FileNotFoundException on its first query — after starting up and binding its port.
            privateAssets.Should().Be("compile",
                $"{reference.Attribute("Include")?.Value} must not flow as a compile reference — without " +
                "this, Filtec.Admin sees the handler interfaces again and the boundary is back to a " +
                "convention; but it must still flow at run time.");
        }
    }

    private static IReadOnlyList<string> ProjectReferencesOf(string project) =>
        XDocument.Load(ProjectPath(project))
            .Descendants("ProjectReference")
            .Select(e => e.Attribute("Include")?.Value ?? "")
            .ToList();

    /// <summary>
    /// Walks up from the test binaries to the repo root. Every project lives directly under <c>src/</c>,
    /// flat, which is an invariant recorded in <c>.claude/CLAUDE.md</c>.
    /// </summary>
    private static string ProjectPath(string project)
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory is not null && !Directory.Exists(Path.Combine(directory.FullName, "src")))
            directory = directory.Parent;

        directory.Should().NotBeNull("the repo root, identified by its src/ folder, must be above the test binaries");

        var path = Path.Combine(directory!.FullName, "src", project, $"{project}.csproj");
        File.Exists(path).Should().BeTrue($"{path} must exist");

        return path;
    }
}
