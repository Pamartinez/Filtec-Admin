using Filtec.Admin.Components.BaseTable;
using Filtec.Library;

namespace Filtec.Admin.Helpers;

public static class FormatHelper
{
    public static string Format(object? value, ColumnType type)
    {
        if (value is null) return "—";

        return type switch
        {
            ColumnType.Text => value.ToString() ?? "—",
            ColumnType.Number => Convert.ToDecimal(value).ToNumberFormat(),
            ColumnType.Currency => Convert.ToDecimal(value).ToCurrency(),
            ColumnType.Percent => Convert.ToDouble(value).FormatPercent(),
            ColumnType.Date => value.FormatDate(),
            ColumnType.DateTime => value.FormatDateTime(),
            _ => value.ToString() ?? "—"
        };
    }

    // TimeSpan → "7:00 AM" — used by Proveedores De/Hasta columns
    public static string AsTime(this TimeSpan ts)
    {
        if (ts == default) return "—";
        return ts.FormatTimeSpan();
    }

    // DaysOfWeek CSV → "3 dias" — used by Proveedores Dias column
    public static string FormatDays(this string? daysOfWeek)
    {
        if (string.IsNullOrWhiteSpace(daysOfWeek)) return "—";
        var count = daysOfWeek.Split(',', StringSplitOptions.RemoveEmptyEntries).Length;
        return $"{count} dia{(count > 1 ? "s" : "")}";
    }

    public static string AsCRC(this double value) => ((decimal)value).ToCurrency();
    public static string AsPercentage(this double value) => value.FormatPercent();
}
