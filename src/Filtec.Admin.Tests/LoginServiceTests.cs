using Filtec.Data.Interface;
using Filtec.Models;
using Filtec.Services;
using Moq;

namespace Filtec.Admin.Tests;

public class LoginServiceTests
{
    private readonly Mock<IUserAccountsHandler> _accounts = new();
    private readonly LoginService _service;

    public LoginServiceTests()
    {
        _service = new LoginService(_accounts.Object);
    }

    private static UserAccount Account(string userName = "pmartinez", string? password = "pmartinez") =>
        new() { Id = Guid.NewGuid(), UserName = userName, Password = password, Access = AccessLevel.Admin };

    [Theory]
    [InlineData("  pmartinez")]
    [InlineData("pmartinez  ")]
    public async Task UserNameIsTrimmedBeforeLookup(string typed)
    {
        // Trimmed once here so neither backend has to: a stray space pasted into the login box should
        // not be the difference between signing in and being told the credentials are wrong.
        var account = Account();
        _accounts.Setup(h => h.GetByUserNameAsync("pmartinez")).ReturnsAsync(account);

        var result = await _service.ValidateCredentialsAsync(typed, "pmartinez");

        result.Should().BeSameAs(account);
        _accounts.Verify(h => h.GetByUserNameAsync("pmartinez"), Times.Once);
    }

    [Fact]
    public async Task ValidCredentials_ReturnsAccount()
    {
        var account = Account();
        _accounts.Setup(h => h.GetByUserNameAsync("pmartinez")).ReturnsAsync(account);

        var result = await _service.ValidateCredentialsAsync("pmartinez", "pmartinez");

        result.Should().BeSameAs(account);
    }

    [Fact]
    public async Task WrongPassword_ReturnsNull()
    {
        _accounts.Setup(h => h.GetByUserNameAsync("pmartinez")).ReturnsAsync(Account());

        var result = await _service.ValidateCredentialsAsync("pmartinez", "wrong");

        result.Should().BeNull();
    }

    [Fact]
    public async Task UnknownUser_ReturnsNull()
    {
        _accounts.Setup(h => h.GetByUserNameAsync(It.IsAny<string>())).ReturnsAsync((UserAccount?)null);

        var result = await _service.ValidateCredentialsAsync("ghost", "whatever");

        result.Should().BeNull();
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public async Task EmptyOrNullSubmittedPassword_ReturnsNull_WithoutHittingHandler(string? password)
    {
        var result = await _service.ValidateCredentialsAsync("pmartinez", password!);

        result.Should().BeNull();
        _accounts.Verify(h => h.GetByUserNameAsync(It.IsAny<string>()), Times.Never);
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public async Task EmptyOrNullUserName_ReturnsNull_WithoutHittingHandler(string? userName)
    {
        var result = await _service.ValidateCredentialsAsync(userName!, "pmartinez");

        result.Should().BeNull();
        _accounts.Verify(h => h.GetByUserNameAsync(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task StoredNullPassword_ReturnsNull()
    {
        _accounts.Setup(h => h.GetByUserNameAsync("pmartinez")).ReturnsAsync(Account(password: null));

        var result = await _service.ValidateCredentialsAsync("pmartinez", "pmartinez");

        result.Should().BeNull();
    }

    [Fact]
    public async Task PasswordComparison_IsCaseSensitive()
    {
        _accounts.Setup(h => h.GetByUserNameAsync("pmartinez")).ReturnsAsync(Account(password: "Secret"));

        var result = await _service.ValidateCredentialsAsync("pmartinez", "secret");

        result.Should().BeNull();
    }
}
