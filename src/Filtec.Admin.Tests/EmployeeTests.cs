using Filtec.Models;

namespace Filtec.Admin.Tests;

public class EmployeeTests
{
    [Fact]
    public void ComposeName_JoinsAllThreeParts()
    {
        var e = new Employee { FirstName = "Ana", LastName = "Rodríguez", SecondLastName = "Soto" };

        e.ComposeName().Should().Be("Ana Rodríguez Soto");
        e.Name.Should().Be("Ana Rodríguez Soto");
    }

    [Fact]
    public void ComposeName_OmitsMissingSecondLastName()
    {
        var e = new Employee { FirstName = "Luis", LastName = "Vargas", SecondLastName = null };

        e.ComposeName().Should().Be("Luis Vargas");
    }
}
