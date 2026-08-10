using System.Reflection;
using Filtec.Models;

namespace Filtec.Admin.Tests;

/// <summary>
/// Guards the three <c>Clone()</c> methods the modals rely on to avoid aliasing the list behind them.
/// <para>
/// The four call sites (<c>FormulaModal:159</c>, <c>ProveedorModal:136</c>, <c>ProductoModal:198</c>,
/// <c>PresentacionModal:330</c>) copy each child row so that editing one and pressing Cancelar leaves the
/// saved row untouched. A hand-written <c>Clone()</c> silently rots the moment someone adds a property and
/// forgets to assign it there: the clone then shares nothing but still loses that field, and the modal
/// quietly writes a default over real data. Nothing else in the build catches it — the compiler is happy,
/// and an object-initialiser <c>Clone()</c> cannot be made exhaustive by the type system.
/// </para>
/// <para>
/// So this walks the properties reflectively rather than listing them, and fails on a property the clone
/// does not carry over.
/// </para>
/// </summary>
public class CloneCompletenessTests
{
    [Fact]
    public void MaterialItemClone_CarriesEveryProperty()
        => AssertCloneCarriesEveryProperty(new MaterialItem(), original => original.Clone());

    [Fact]
    public void DiscountItemClone_CarriesEveryProperty()
        => AssertCloneCarriesEveryProperty(new DiscountItem(), original => original.Clone());

    [Fact]
    public void SupplierContactClone_CarriesEveryProperty()
        => AssertCloneCarriesEveryProperty(new SupplierContact(), original => original.Clone());

    [Fact]
    public void MaterialItemClone_IsIndependentOfTheOriginal()
    {
        // Arrange
        var original = new MaterialItem { Name = "Alcohol", Amount = 12.5, Round = 2 };

        // Act
        var clone = original.Clone();
        clone.Name   = "Glicerina";
        clone.Amount = 99;

        // Assert — this is the aliasing bug itself: the modal edits the clone, the list keeps the original.
        original.Name.Should().Be("Alcohol");
        original.Amount.Should().Be(12.5);
    }

    [Fact]
    public void DiscountItemClone_IsIndependentOfTheOriginal()
    {
        // Arrange
        var original = new DiscountItem { FromQuantity = 1, ToQuantity = 10, Discount = 5 };

        // Act
        var clone = original.Clone();
        clone.Discount = 50;

        // Assert
        original.Discount.Should().Be(5);
    }

    [Fact]
    public void SupplierContactClone_IsIndependentOfTheOriginal()
    {
        // Arrange
        var original = new SupplierContact { Name = "Ana", Email = "ana@filtec.cr" };

        // Act
        var clone = original.Clone();
        clone.Email = "otro@filtec.cr";

        // Assert
        original.Email.Should().Be("ana@filtec.cr");
    }

    /// <summary>
    /// Fills every writable property with a value distinguishable from its default, clones, and compares
    /// property by property. A property missing from <c>Clone()</c> comes back as its default and fails.
    /// </summary>
    private static void AssertCloneCarriesEveryProperty<T>(T original, Func<T, T> clone) where T : notnull
    {
        // Arrange
        var properties = typeof(T)
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(property => property.CanRead && property.CanWrite)
            .ToList();

        properties.Should().NotBeEmpty($"{typeof(T).Name} must expose writable properties, or this test passes vacuously");

        foreach (var property in properties)
            property.SetValue(original, DistinctValueFor(property));

        // Act
        var copy = clone(original);

        // Assert
        copy.Should().NotBeSameAs(original, "Clone must return a new instance, not the same reference");

        foreach (var property in properties)
            property.GetValue(copy).Should().Be(
                property.GetValue(original),
                $"{typeof(T).Name}.Clone() must assign {property.Name} — a property added later is easy to miss");
    }

    private static object DistinctValueFor(PropertyInfo property)
    {
        // Keyed off the property name so two properties of the same type never collide, which would let a
        // Clone() that assigns the wrong source property still pass.
        var seed = Math.Abs(property.Name.GetHashCode() % 1000) + 1;
        var type = Nullable.GetUnderlyingType(property.PropertyType) ?? property.PropertyType;

        return type switch
        {
            _ when type == typeof(string)   => $"{property.Name}-value",
            _ when type == typeof(int)      => seed,
            _ when type == typeof(double)   => seed + 0.5,
            _ when type == typeof(decimal)  => seed + 0.5m,
            _ when type == typeof(bool)     => true,
            _ when type == typeof(Guid)     => Guid.NewGuid(),
            _ when type == typeof(DateTime) => new DateTime(2026, 1, 1).AddDays(seed),
            _ when type.IsEnum              => Enum.GetValues(type).GetValue(0)!,
            _ => throw new NotSupportedException(
                $"{property.DeclaringType?.Name}.{property.Name} is a {type.Name}, which this test cannot " +
                "fill. Add it to DistinctValueFor so the property is actually covered.")
        };
    }
}
