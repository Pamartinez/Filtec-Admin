namespace Library;

public static  class TimeSpanHelper
{
    public static string FormatTimeSpan(this TimeSpan ts)
    {
        var hours = ts.Hours;
        var period = hours >= 12 ? "PM" : "AM";
        hours = (hours % 12 == 0) ? 12 : hours % 12; // Convert 0 or 12 to 12-hour format
        return $"{hours:0}:{ts.Minutes:00} {period}";
    }
}