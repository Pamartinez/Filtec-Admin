using Filtec.Models;

namespace Filtec.Admin.Tests;

public class PlanillaCalculatorTests
{
    private static Employee Emp(Guid id, string first, string last, decimal salary,
                                bool active = true, bool reduced = false,
                                string? cedula = null, string? celular = null,
                                DateTime? hireDate = null, DateTime? exitDate = null) =>
        new()
        {
            Id = id, FirstName = first, LastName = last, SecondLastName = "",
            Salary = salary, IsActive = active, ReducedCcss = reduced,
            Cedula = cedula, Celular = celular, HireDate = hireDate, ExitDate = exitDate
        };

    [Fact]
    public void CountDays_CountsEveryCalendarDayInclusive()
    {
        // 1–15 June 2026 inclusive = 15 days (weekends included).
        PlanillaCalculator.CountDays(new DateTime(2026, 6, 1), new DateTime(2026, 6, 15))
            .Should().Be(15);
    }

    [Fact]
    public void CountDays_SingleDay_IsOne()
    {
        PlanillaCalculator.CountDays(new DateTime(2026, 6, 6), new DateTime(2026, 6, 6))
            .Should().Be(1);
    }

    [Fact]
    public void CountDays_InvertedRange_IsZero()
    {
        PlanillaCalculator.CountDays(new DateTime(2026, 6, 15), new DateTime(2026, 6, 1))
            .Should().Be(0);
    }

    [Fact]
    public void BuildRows_ExcludesInactiveEmployees()
    {
        var employees = new[]
        {
            Emp(Guid.NewGuid(), "Ana",  "Zuniga", 500000, active: true),
            Emp(Guid.NewGuid(), "Beto", "Mora",   400000, active: false),
        };

        var rows = PlanillaCalculator.BuildRows(employees, [], new DateTime(2026, 6, 1), new DateTime(2026, 6, 15));

        rows.Should().ContainSingle();
        rows[0].Name.Should().Be("Ana Zuniga");
    }

    [Fact]
    public void BuildRows_OrdersByFirstThenLastName()
    {
        var employees = new[]
        {
            Emp(Guid.NewGuid(), "Beto", "Mora",   400000),
            Emp(Guid.NewGuid(), "Ana",  "Zuniga", 500000),
            Emp(Guid.NewGuid(), "Ana",  "Mora",   300000),
        };

        var rows = PlanillaCalculator.BuildRows(employees, [], new DateTime(2026, 6, 1), new DateTime(2026, 6, 15));

        rows.Select(r => r.Name).Should().ContainInOrder("Ana Mora", "Ana Zuniga", "Beto Mora");
    }

    [Fact]
    public void BuildRows_SumsOnlyAbsenceDaysInsideRange()
    {
        var id = Guid.NewGuid();
        var employees = new[] { Emp(id, "Ana", "Mora", 500000) };
        var ausencias = new[]
        {
            new Ausencia { Id = Guid.NewGuid(), EmployeeId = id, Days = 1,    Date = new DateTime(2026, 6, 3)  }, // in
            new Ausencia { Id = Guid.NewGuid(), EmployeeId = id, Days = 0.5m, Date = new DateTime(2026, 6, 10) }, // in
            new Ausencia { Id = Guid.NewGuid(), EmployeeId = id, Days = 1,    Date = new DateTime(2026, 6, 20) }, // out
        };

        var rows = PlanillaCalculator.BuildRows(employees, ausencias,
            new DateTime(2026, 6, 1), new DateTime(2026, 6, 15));

        rows[0].AbsenceDays.Should().Be(1.5m);
    }

    [Fact]
    public void BuildRows_EmployeeWithNoAbsences_IsZero()
    {
        var employees = new[] { Emp(Guid.NewGuid(), "Ana", "Mora", 500000) };

        var rows = PlanillaCalculator.BuildRows(employees, [], new DateTime(2026, 6, 1), new DateTime(2026, 6, 15));

        rows[0].AbsenceDays.Should().Be(0m);
    }

    [Fact]
    public void BuildRows_ActiveEmployee_WorkedDaysIsFullPeriodMinusAbsences()
    {
        var id = Guid.NewGuid();
        var employees = new[] { Emp(id, "Ana", "Mora", 500000, hireDate: new DateTime(2020, 1, 1)) };
        var ausencias = new[]
        {
            new Ausencia { Id = Guid.NewGuid(), EmployeeId = id, Days = 1, Date = new DateTime(2026, 6, 5) },
        };

        var rows = PlanillaCalculator.BuildRows(employees, ausencias, new DateTime(2026, 6, 1), new DateTime(2026, 6, 15));

        rows[0].WorkedDays.Should().Be(14m); // 15 period days − 1 absence
    }

    [Fact]
    public void BuildRows_IncludesInactiveEmployeeWhoLeftMidPeriod_AndProratesWorkedDays()
    {
        // Left on 2 July → worked 1 and 2 July of the 1–15 July fortnight = 2 days.
        var employees = new[]
        {
            Emp(Guid.NewGuid(), "Richard", "Salazar", 450000,
                active: false, hireDate: new DateTime(2025, 10, 3), exitDate: new DateTime(2026, 7, 2))
        };

        var rows = PlanillaCalculator.BuildRows(employees, [], new DateTime(2026, 7, 1), new DateTime(2026, 7, 15));

        rows.Should().ContainSingle();
        rows[0].Name.Should().Be("Richard Salazar");
        rows[0].WorkedDays.Should().Be(2m);
    }

    [Fact]
    public void BuildRows_ExcludesEmployeeWhoLeftBeforePeriod()
    {
        var employees = new[]
        {
            Emp(Guid.NewGuid(), "Luis", "Vargas", 620000,
                active: false, hireDate: new DateTime(2020, 6, 15), exitDate: new DateTime(2026, 6, 30))
        };

        var rows = PlanillaCalculator.BuildRows(employees, [], new DateTime(2026, 7, 1), new DateTime(2026, 7, 15));

        rows.Should().BeEmpty();
    }

    [Fact]
    public void BuildRows_ProratesWorkedDaysForMidPeriodHire()
    {
        // Hired 10 July → works 10–15 July = 6 days of the fortnight.
        var employees = new[]
        {
            Emp(Guid.NewGuid(), "Nuevo", "Empleado", 400000, hireDate: new DateTime(2026, 7, 10))
        };

        var rows = PlanillaCalculator.BuildRows(employees, [], new DateTime(2026, 7, 1), new DateTime(2026, 7, 15));

        rows[0].WorkedDays.Should().Be(6m);
    }

    [Fact]
    public void BuildRows_ExcludesInactiveEmployeeWithNoExitDate()
    {
        var employees = new[] { Emp(Guid.NewGuid(), "Beto", "Mora", 400000, active: false) };

        var rows = PlanillaCalculator.BuildRows(employees, [], new DateTime(2026, 7, 1), new DateTime(2026, 7, 15));

        rows.Should().BeEmpty();
    }

    [Fact]
    public void BuildRows_MapsEmployeeIdentityFields()
    {
        var hire = new DateTime(2020, 5, 1);
        var employees = new[]
        {
            Emp(Guid.NewGuid(), "Ana", "Mora", 500000,
                cedula: "1-0479-0037", celular: "8998-5382", hireDate: hire)
        };

        var rows = PlanillaCalculator.BuildRows(employees, [], new DateTime(2026, 6, 1), new DateTime(2026, 6, 15));

        rows[0].Cedula.Should().Be("1-0479-0037");
        rows[0].Celular.Should().Be("8998-5382");
        rows[0].HireDate.Should().Be(hire);
    }

    [Fact]
    public void PlanillaRow_CcssRate_ReflectsReducedFlag()
    {
        var reduced  = new PlanillaCalculator.PlanillaRow("Lilliam", "1-0479-0037", "8998-5382", null,
            700000, AbsenceDays: 0, WorkedDays: 15, ReducedCcss: true);
        var standard = new PlanillaCalculator.PlanillaRow("Pablo", "1-1166-0384", "6141-6929", null,
            450000, AbsenceDays: 0, WorkedDays: 15, ReducedCcss: false);

        reduced.CcssRate.Should().Be(0.065m);
        standard.CcssRate.Should().Be(0.1083m);
    }
}
