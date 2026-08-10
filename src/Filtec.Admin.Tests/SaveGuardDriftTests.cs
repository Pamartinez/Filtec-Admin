using System.Reflection;
using Filtec.Data.Interface.Handlers;
using Filtec.Services;
using Filtec.Services.BaseServices;

namespace Filtec.Admin.Tests;

/// <summary>
/// Closes the one gap the type system leaves in the save-guard design.
/// <para>
/// Two halves have to agree: the handler interface declares <c>ISaveGuardHandler&lt;T&gt;</c> and supplies
/// the queries, and the service derives <see cref="SaveGuardService{T,H}"/> so something calls them. The
/// constraint catches one direction — you cannot derive <c>SaveGuardService</c> for a handler that offers
/// no guards. The other direction is silent: a handler can offer guards while its service sits on plain
/// <c>BaseService</c>, and every save then passes the base's permissive default. No compiler error, no
/// failing module test unless someone remembers to write one.
/// </para>
/// <para>
/// This walks the real assembly instead of a hand-kept list, so a module added later is covered the day it
/// appears.
/// </para>
/// </summary>
public class SaveGuardDriftTests
{
    [Fact]
    public void EveryServiceWhoseHandlerOffersGuards_DerivesSaveGuardService()
    {
        // Arrange
        var services = typeof(MaterialesService).Assembly
            .GetTypes()
            // Skip the base classes themselves: SaveGuardService<T,H> derives BaseService<T,H> with H
            // still an open type parameter, so it would report as a service whose handler offers nothing.
            .Where(type => !type.IsGenericTypeDefinition)
            .Select(type => (type, closedBase: ClosedBaseService(type)))
            .Where(pair => pair.closedBase is not null)
            .ToList();

        services.Should().NotBeEmpty("the reflection must actually find the services, or this test passes vacuously");

        // Act
        var drifted = services
            .Where(pair =>
            {
                var (entity, handler) = (pair.closedBase!.GetGenericArguments()[0],
                                         pair.closedBase!.GetGenericArguments()[1]);
                var offersGuards = handler.GetInterfaces()
                    .Append(handler)
                    .Any(i => i.IsGenericType
                           && i.GetGenericTypeDefinition() == typeof(ISaveGuardHandler<>)
                           && i.GetGenericArguments()[0] == entity);

                return offersGuards != IsGuardedService(pair.type);
            })
            .Select(pair => $"{pair.type.Name} (handler {pair.closedBase!.GetGenericArguments()[1].Name})")
            .ToList();

        // Assert
        drifted.Should().BeEmpty(
            "a service must derive SaveGuardService exactly when its handler declares ISaveGuardHandler — "
            + "otherwise the guards are either unreachable or claimed and never run");
    }

    /// <summary>Walks up to the closed <c>BaseService&lt;T,H&gt;</c>, whatever sits in between.</summary>
    private static Type? ClosedBaseService(Type type)
    {
        for (var current = type.BaseType; current is not null; current = current.BaseType)
        {
            if (current.IsGenericType && current.GetGenericTypeDefinition() == typeof(BaseService<,>))
                return current;
        }
        return null;
    }

    private static bool IsGuardedService(Type type)
    {
        for (var current = type.BaseType; current is not null; current = current.BaseType)
        {
            if (!current.IsGenericType) continue;
            var definition = current.GetGenericTypeDefinition();
            if (definition == typeof(SaveGuardService<,>) || definition == typeof(SaveGuardServiceWithTags<,>))
                return true;
        }
        return false;
    }
}
