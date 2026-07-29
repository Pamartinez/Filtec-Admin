namespace Filtec.Admin.Helpers;

public static class UnitItemExtensions
{
    /// <summary>Converts a unit-type dictionary (Key=symbol, Value=display name) to a UnitItem list.</summary>
    public static List<UnitItem> ToUnitItems(this Dictionary<string, string> dict) =>
        dict.Select(kv => new UnitItem { Key = kv.Key, Value = kv.Value }).ToList();
}
