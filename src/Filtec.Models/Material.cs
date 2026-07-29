using System.Text.Json.Serialization;
using Filtec.Models.BaseItems;

namespace Filtec.Models;

public class Material : BaseItemWithTags
{
    public string UnitSymbol { get; set; }
    public string UnitOf { get; set; }
    public double Amount { get; set; }
    public double Price { get; set; }
    /// <summary>
    /// Price of one <see cref="UnitSymbol"/>. Guarded because <c>Amount = 0</c> yields Infinity, which
    /// propagates into every fórmula cost and every sale price and then throws
    /// <see cref="OverflowException"/> on the decimal cast inside <c>ToRoundUp</c>. The modal's
    /// <c>[Range]</c> is not a guarantee — rows written directly to the JSON file or the database
    /// arrive here too. Zero shows up as an obviously wrong ₡0 instead of tearing down the circuit.
    /// </summary>
    public double PriceByUnit => Amount == 0 ? 0 : Price / Amount;
    [JsonIgnore] public int SupplierCount => Suppliers.Count;
    [JsonIgnore] public int LogicalIdNumber { get; set; }
    public List<Guid> Suppliers { get; set; } = [];
}
