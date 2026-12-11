using System;
using System.Globalization;

namespace NeTracker;

public static class TimeUtil
{
    public static DateTimeOffset NowLocal() => DateTimeOffset.Now;

    public static string ToIso(DateTimeOffset value) =>
        value.ToLocalTime().ToString("yyyy-MM-dd'T'HH:mm:sszzz", CultureInfo.InvariantCulture);

    public static DateTimeOffset FromIso(string value) =>
        DateTimeOffset.Parse(value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);

    public static string FormatDuration(int totalSeconds)
    {
        var seconds = Math.Max(0, totalSeconds);
        return $"{seconds / 3600:00}:{seconds % 3600 / 60:00}:{seconds % 60:00}";
    }

    public static string FormatDateTime(DateTimeOffset value) =>
        value.ToLocalTime().ToString("dd.MM.yyyy HH:mm:ss", CultureInfo.InvariantCulture);
}
