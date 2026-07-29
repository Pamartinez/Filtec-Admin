namespace Filtec.Library;

public static class DateHelper
{
    public static string FormatTimeSpan(this TimeSpan ts)
    {
        var hours = ts.Hours;
        hours = (hours % 12 == 0) ? 12 : hours % 12;
        return $"{hours:00}:{ts.Minutes:00} {Period(ts.Hours)}";
    }

    public static string FormatDate(this object value)
    {
        if (value is DateTime dt)        return dt.ToString("dd/MM/yyyy");
        if (value is DateTimeOffset dto) return dto.ToString("dd/MM/yyyy");
        return DateTime.TryParse(value.ToString(), out var parsed)
            ? parsed.ToString("dd/MM/yyyy") : "—";
    }

    public static string FormatDateTime(this object value)
    {
        if (value is DateTime dt)        return $"{dt:dd/MM/yyyy} {TimeString(dt.Hour, dt.Minute)}";
        if (value is DateTimeOffset dto) return $"{dto:dd/MM/yyyy} {TimeString(dto.Hour, dto.Minute)}";
        return DateTime.TryParse(value.ToString(), out var parsed)
            ? $"{parsed:dd/MM/yyyy} {TimeString(parsed.Hour, parsed.Minute)}" : "—";
    }

    private static string TimeString(int hour, int minute)
    {
        var h = (hour % 12 == 0) ? 12 : hour % 12;
        return $"{h:00}:{minute:00} {Period(hour)}";
    }

    private static string Period(int hour) => hour >= 12 ? "p. m." : "a. m.";
}
