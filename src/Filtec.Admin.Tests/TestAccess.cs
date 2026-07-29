using Filtec.Models;
using Filtec.Services.Interface;

namespace Filtec.Admin.Tests;

/// <summary>
/// A fixed <see cref="IAccessContext"/> for service tests. Most tests are about a business rule and
/// take <see cref="Admin"/>; the authorization tests pass the level they mean to exercise.
/// </summary>
internal sealed class TestAccess(AccessLevel level) : IAccessContext
{
    public static IAccessContext Admin { get; } = new TestAccess(AccessLevel.Admin);

    public static IAccessContext As(AccessLevel level) => new TestAccess(level);

    public Task<AccessLevel> GetLevelAsync() => Task.FromResult(level);
}
