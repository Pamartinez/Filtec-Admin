using Filtec.Data.Interface;
using Filtec.Models;
using Filtec.Services.Interface;

namespace Filtec.Services;

internal class LoginService(IUserAccountsHandler accounts) : ILoginService
{
    public async Task<UserAccount?> ValidateCredentialsAsync(string userName, string password)
    {
        if (string.IsNullOrEmpty(userName) || string.IsNullOrEmpty(password))
            return null;

        // Trim once here so neither backend has to: a trailing space typed into the login box should
        // not be the difference between signing in and being rejected.
        var account = await accounts.GetByUserNameAsync(userName.Trim());
        if (account is null || string.IsNullOrEmpty(account.Password))
            return null;

        // TEMPORARY / INSECURE: plaintext comparison by explicit product decision so admins can
        // view passwords. Replace with a salted hash (e.g. ASP.NET Core PasswordHasher) before
        // production — this is the only place the comparison lives.
        return string.Equals(account.Password, password, StringComparison.Ordinal) ? account : null;
    }
}
