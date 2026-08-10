using Filtec.Data.Interface;
using Filtec.Models;
using Filtec.Services;
using Moq;

namespace Filtec.Admin.Tests;

public class EmpleadosServiceTests
{
    private readonly Mock<IEmployeesHandler> _employees = new();
    private readonly Mock<IUserAccountsHandler> _accounts = new();
    private readonly EmpleadosService _service;

    public EmpleadosServiceTests()
    {
        _service = new EmpleadosService(_employees.Object, _accounts.Object, TestAccess.Admin);
        // IAusenciasHandler is gone: "does this employee have absences?" is EmployeesHandler's own
        // SqlCanBeDeleted now, reading Ausencias directly.
        _employees.Setup(h => h.CanBeDeletedAsync(It.IsAny<Guid>())).ReturnsAsync(true);
        // The cédula uniqueness rule is EmployeesHandler.SqlCanAddUpdate now, so a save asks it. Stated
        // rather than left to Moq's default, which is false and would refuse every save in this file.
        _employees.Setup(h => h.CanAddUpdateAsync(It.IsAny<Employee>())).ReturnsAsync(true);
        _employees.Setup(h => h.AddAsync(It.IsAny<Employee>())).ReturnsAsync(true);
        _employees.Setup(h => h.UpdateAsync(It.IsAny<Employee>())).ReturnsAsync(true);
        _employees.Setup(h => h.RemoveAsync(It.IsAny<Guid>())).ReturnsAsync(true);
        _accounts.Setup(h => h.AddAsync(It.IsAny<UserAccount>())).ReturnsAsync(true);
        _accounts.Setup(h => h.UpdateAsync(It.IsAny<UserAccount>())).ReturnsAsync(true);
        _accounts.Setup(h => h.RemoveByEmployeeAsync(It.IsAny<Guid>())).ReturnsAsync(true);
    }

    private static Employee Emp(Guid id = default) =>
        new() { Id = id, Name = "Ana Ruiz", FirstName = "Ana", LastName = "Ruiz" };

    [Fact]
    public async Task AddAsync_WithAccount_StoresPasswordAndSavesAccount()
    {
        UserAccount? saved = null;
        _accounts.Setup(h => h.AddAsync(It.IsAny<UserAccount>()))
                 .Callback<UserAccount>(a => saved = a)
                 .ReturnsAsync(true);

        var account = new UserAccount { UserName = "aruiz", Access = AccessLevel.Admin };
        var result = await _service.AddAsync(Emp(), account, "secret");

        result.Success.Should().BeTrue();
        saved.Should().NotBeNull();
        saved!.Password.Should().Be("secret");
    }

    [Fact]
    public async Task AddAsync_PersistsNewEmployeeFields()
    {
        Employee? saved = null;
        _employees.Setup(h => h.AddAsync(It.IsAny<Employee>()))
                  .Callback<Employee>(e => saved = e)
                  .ReturnsAsync(true);

        var hire = new DateTime(2020, 5, 1);
        var employee = new Employee
        {
            FirstName = "Ana", LastName = "Ruiz",
            Cedula = "1-0479-0037", Celular = "8998-5382", HireDate = hire
        };

        var result = await _service.AddAsync(employee, account: null, plainPassword: null);

        result.Success.Should().BeTrue();
        saved!.Cedula.Should().Be("1-0479-0037");
        saved.Celular.Should().Be("8998-5382");
        saved.HireDate.Should().Be(hire);
        saved.ExitDate.Should().BeNull();
    }

    [Fact]
    public async Task UpdateAsync_PersistsExitDateForInactiveEmployee()
    {
        Employee? saved = null;
        _employees.Setup(h => h.UpdateAsync(It.IsAny<Employee>()))
                  .Callback<Employee>(e => saved = e)
                  .ReturnsAsync(true);

        var exit = new DateTime(2026, 5, 30);
        var employee = new Employee
        {
            Id = Guid.NewGuid(), FirstName = "Ana", LastName = "Ruiz",
            IsActive = false, Cedula = "1-0479-0037", Celular = "8998-5382", ExitDate = exit
        };

        var result = await _service.UpdateAsync(employee, account: null, plainPassword: null);

        result.Success.Should().BeTrue();
        saved!.ExitDate.Should().Be(exit);
    }

    [Fact]
    public async Task AddAsync_WithoutAccount_NeverTouchesAccounts()
    {
        var result = await _service.AddAsync(Emp(), account: null, plainPassword: null);

        result.Success.Should().BeTrue();
        _accounts.Verify(h => h.AddAsync(It.IsAny<UserAccount>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_BlankPassword_KeepsExistingPassword()
    {
        var employeeId = Guid.NewGuid();
        var existing = new UserAccount { Id = Guid.NewGuid(), EmployeeId = employeeId, UserName = "aruiz", Password = "OldPass", Access = AccessLevel.Editor };
        _accounts.Setup(h => h.GetByEmployeeAsync(employeeId)).ReturnsAsync(existing);

        UserAccount? updated = null;
        _accounts.Setup(h => h.UpdateAsync(It.IsAny<UserAccount>()))
                 .Callback<UserAccount>(a => updated = a)
                 .ReturnsAsync(true);

        var account = new UserAccount { UserName = "aruiz", Access = AccessLevel.Viewer };
        var result = await _service.UpdateAsync(Emp(employeeId), account, plainPassword: null);

        result.Success.Should().BeTrue();
        updated!.Password.Should().Be("OldPass");
        updated.Access.Should().Be(AccessLevel.Viewer);
    }

    [Fact]
    public async Task UpdateAsync_NewPassword_ReplacesExisting()
    {
        var employeeId = Guid.NewGuid();
        var existing = new UserAccount { Id = Guid.NewGuid(), EmployeeId = employeeId, UserName = "aruiz", Password = "OldPass", Access = AccessLevel.Editor };
        _accounts.Setup(h => h.GetByEmployeeAsync(employeeId)).ReturnsAsync(existing);

        UserAccount? updated = null;
        _accounts.Setup(h => h.UpdateAsync(It.IsAny<UserAccount>()))
                 .Callback<UserAccount>(a => updated = a)
                 .ReturnsAsync(true);

        var account = new UserAccount { UserName = "aruiz", Access = AccessLevel.Editor };
        var result = await _service.UpdateAsync(Emp(employeeId), account, plainPassword: "NewPass");

        result.Success.Should().BeTrue();
        updated!.Password.Should().Be("NewPass");
    }

    [Fact]
    public async Task UpdateAsync_AccessTurnedOff_RemovesLinkedAccount()
    {
        var employeeId = Guid.NewGuid();
        _accounts.Setup(h => h.GetByEmployeeAsync(employeeId))
                 .ReturnsAsync(new UserAccount { EmployeeId = employeeId, UserName = "aruiz" });

        var result = await _service.UpdateAsync(Emp(employeeId), account: null, plainPassword: null);

        result.Success.Should().BeTrue();
        _accounts.Verify(h => h.RemoveByEmployeeAsync(employeeId), Times.Once);
        _accounts.Verify(h => h.UpdateAsync(It.IsAny<UserAccount>()), Times.Never);
    }

    [Fact]
    public async Task RemoveAsync_NoAusencias_DeletesEmployee()
    {
        var id = Guid.NewGuid();

        var result = await _service.RemoveAsync(id);

        result.Success.Should().BeTrue();
        _employees.Verify(h => h.RemoveAsync(id), Times.Once);
        // The linked account is cascaded by the handler, not by the service.
        _accounts.Verify(h => h.RemoveByEmployeeAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task RemoveAsync_EmployeeWithAusencias_ReturnsFailAndKeepsAccount()
    {
        var id = Guid.NewGuid();
        _employees.Setup(h => h.CanBeDeletedAsync(id)).ReturnsAsync(false);

        var result = await _service.RemoveAsync(id);

        result.Success.Should().BeFalse();
        result.Error.Should().Contain("ausencias");
        _employees.Verify(h => h.RemoveAsync(It.IsAny<Guid>()), Times.Never);
        _accounts.Verify(h => h.RemoveByEmployeeAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task GetListAsync_MergesAccountsByEmployeeId()
    {
        var withAccess = Emp(Guid.NewGuid());
        var withoutAccess = Emp(Guid.NewGuid());
        _employees.Setup(h => h.GetListAsync()).ReturnsAsync([withAccess, withoutAccess]);
        _accounts.Setup(h => h.GetListAsync())
                 .ReturnsAsync([new UserAccount { EmployeeId = withAccess.Id, UserName = "aruiz", Access = AccessLevel.Admin }]);

        var list = await _service.GetListAsync();

        list.Single(e => e.Id == withAccess.Id).Account.Should().NotBeNull();
        list.Single(e => e.Id == withoutAccess.Id).Account.Should().BeNull();
    }
}
