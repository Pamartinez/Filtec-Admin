using Filtec.Data.Interface;
using Filtec.Models;
using Filtec.Services;
using Moq;

namespace Filtec.Admin.Tests;

public class AusenciasServiceTests
{
    private readonly Mock<IAusenciasHandler> _ausencias = new();
    private readonly Mock<IEmployeesHandler> _employees = new();
    private readonly AusenciasService _service;

    public AusenciasServiceTests()
    {
        _service = new AusenciasService(_ausencias.Object, _employees.Object, TestAccess.Admin);
        _ausencias.Setup(h => h.AddAsync(It.IsAny<Ausencia>())).ReturnsAsync(true);
        _ausencias.Setup(h => h.UpdateAsync(It.IsAny<Ausencia>())).ReturnsAsync(true);
        _ausencias.Setup(h => h.RemoveAsync(It.IsAny<Guid>())).ReturnsAsync(true);

        // AusenciasService is on SaveGuardService now, so every save asks this. Moq's default for an
        // unstubbed Task<bool> is FALSE, which reads as "not permitted" and would refuse every save in
        // this file — so the permissive default has to be explicit.
        _ausencias.Setup(h => h.CanAddUpdateAsync(It.IsAny<Ausencia>())).ReturnsAsync(true);
        _ausencias.Setup(h => h.CanBeDeletedAsync(It.IsAny<Guid>())).ReturnsAsync(true);
    }

    private static Employee Emp(Guid id) =>
        new() { Id = id, Name = "Ana Ruiz", FirstName = "Ana", LastName = "Ruiz" };

    [Fact]
    public async Task AddAsync_PopulatesEmployeeNameForDisplay()
    {
        var employeeId = Guid.NewGuid();
        _employees.Setup(h => h.GetAsync(employeeId)).ReturnsAsync(Emp(employeeId));

        Ausencia? saved = null;
        _ausencias.Setup(h => h.AddAsync(It.IsAny<Ausencia>()))
                  .Callback<Ausencia>(a => saved = a)
                  .ReturnsAsync(true);

        var result = await _service.AddAsync(new Ausencia { EmployeeId = employeeId, Days = 1, Date = new DateTime(2026, 7, 8) });

        result.Success.Should().BeTrue();
        saved!.EmployeeName.Should().Be("Ana Ruiz");
    }

    [Fact]
    public async Task AddAsync_HandlerFails_ReturnsFail()
    {
        var employeeId = Guid.NewGuid();
        _employees.Setup(h => h.GetAsync(employeeId)).ReturnsAsync(Emp(employeeId));
        _ausencias.Setup(h => h.AddAsync(It.IsAny<Ausencia>())).ReturnsAsync(false);

        var result = await _service.AddAsync(new Ausencia { EmployeeId = employeeId, Days = 1, Date = DateTime.UtcNow });

        result.Success.Should().BeFalse();
        result.Error.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task UpdateAsync_PopulatesEmployeeNameForDisplay()
    {
        var employeeId = Guid.NewGuid();
        _employees.Setup(h => h.GetAsync(employeeId)).ReturnsAsync(Emp(employeeId));

        Ausencia? saved = null;
        _ausencias.Setup(h => h.UpdateAsync(It.IsAny<Ausencia>()))
                  .Callback<Ausencia>(a => saved = a)
                  .ReturnsAsync(true);

        var result = await _service.UpdateAsync(new Ausencia { Id = Guid.NewGuid(), EmployeeId = employeeId, Days = 1, Date = DateTime.UtcNow });

        result.Success.Should().BeTrue();
        saved!.EmployeeName.Should().Be("Ana Ruiz");
    }

    [Fact]
    public async Task GetListAsync_JoinsEmployeeNameAndOrdersByDateDescending()
    {
        var employeeId = Guid.NewGuid();
        var orphanId = Guid.NewGuid();
        var older  = new Ausencia { Id = Guid.NewGuid(), EmployeeId = employeeId, Days = 1,   Date = new DateTime(2026, 5, 1) };
        var newer  = new Ausencia { Id = Guid.NewGuid(), EmployeeId = orphanId,   Days = 0.5m, Date = new DateTime(2026, 7, 1) };
        _ausencias.Setup(h => h.GetListAsync()).ReturnsAsync([older, newer]);
        _employees.Setup(h => h.GetListAsync()).ReturnsAsync([Emp(employeeId)]);

        var list = await _service.GetListAsync();

        // Newest first.
        list.First().Id.Should().Be(newer.Id);
        list.Single(a => a.EmployeeId == employeeId).EmployeeName.Should().Be("Ana Ruiz");
        list.Single(a => a.EmployeeId == orphanId).EmployeeName.Should().BeNull();
    }

    // ── One absence per employee per day ────────────────────────────────────────────────────────
    //
    // (EmployeeId, Date) is the identity of an absence — there is no Name, so this is the only
    // uniqueness rule Ausencias has. Entering one date twice makes the Planilla export count it twice,
    // and the list shows nothing that would tell the two rows apart.
    //
    // The COMPARISON is AusenciasHandler.SqlCanAddUpdate, including the CAST(@Date AS DATE) that stops a
    // time component from the picker slipping past a day that already has a row, and the `Id <> @Id` that
    // lets an unchanged absence be re-saved. None of that is reachable from a unit test — only
    // qa/specs/validation-guards.spec.mjs runs real SQL. These prove the wiring and the message.

    [Fact]
    public async Task AddAsync_DateTaken_RefusedWithoutWriting()
    {
        var employeeId = Guid.NewGuid();
        _employees.Setup(h => h.GetAsync(employeeId)).ReturnsAsync(Emp(employeeId));
        _ausencias.Setup(h => h.CanAddUpdateAsync(It.IsAny<Ausencia>())).ReturnsAsync(false);

        var result = await _service.AddAsync(
            new Ausencia { EmployeeId = employeeId, Days = 0.5m, Date = new DateTime(2026, 7, 8) });

        result.Success.Should().BeFalse();
        result.Error.Should().Contain("Ya existe una ausencia");
        _ausencias.Verify(h => h.AddAsync(It.IsAny<Ausencia>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_DateTaken_RefusedWithoutWriting()
    {
        var employeeId = Guid.NewGuid();
        _employees.Setup(h => h.GetAsync(employeeId)).ReturnsAsync(Emp(employeeId));
        _ausencias.Setup(h => h.CanAddUpdateAsync(It.IsAny<Ausencia>())).ReturnsAsync(false);

        var result = await _service.UpdateAsync(
            new Ausencia { Id = Guid.NewGuid(), EmployeeId = employeeId, Days = 1, Date = new DateTime(2026, 7, 8) });

        result.Success.Should().BeFalse();
        _ausencias.Verify(h => h.UpdateAsync(It.IsAny<Ausencia>()), Times.Never);
    }

    [Fact]
    public async Task AddAsync_AsksTheHandlerAndNeverLoadsTheWholeList()
    {
        // This guard used to filter Handler.GetListAsync() in memory. If GetListAsync is ever called on a
        // save again, that cost is back.
        var employeeId = Guid.NewGuid();
        _employees.Setup(h => h.GetAsync(employeeId)).ReturnsAsync(Emp(employeeId));

        var result = await _service.AddAsync(
            new Ausencia { EmployeeId = employeeId, Days = 1, Date = new DateTime(2026, 7, 8) });

        result.Success.Should().BeTrue();
        _ausencias.Verify(h => h.CanAddUpdateAsync(It.IsAny<Ausencia>()), Times.Once);
        _ausencias.Verify(h => h.GetListAsync(), Times.Never);
    }

    // A future date is deliberately NOT a rule — an approved upcoming absence (vacaciones, permiso) has
    // to be recordable. Asserted so nobody "fixes" it into a rejection.
    [Fact]
    public async Task AddAsync_FutureDate_IsAllowed()
    {
        var employeeId = Guid.NewGuid();
        _employees.Setup(h => h.GetAsync(employeeId)).ReturnsAsync(Emp(employeeId));

        var result = await _service.AddAsync(
            new Ausencia { EmployeeId = employeeId, Days = 1, Date = DateTime.UtcNow.Date.AddMonths(2) });

        result.Success.Should().BeTrue();
    }

    [Fact]
    public async Task RemoveAsync_DelegatesToHandler()
    {
        var id = Guid.NewGuid();

        var result = await _service.RemoveAsync(id);

        result.Success.Should().BeTrue();
        _ausencias.Verify(h => h.RemoveAsync(id), Times.Once);
    }
}
