using System;

namespace NeTracker;

public static class CauseInfo
{
    public static string Label(this Cause cause) => cause switch
    {
        Cause.M => Loc.Current == UiLanguage.En ? "M" : "М",
        Cause.O => Loc.Current == UiLanguage.En ? "O" : "О",
        Cause.N => Loc.Current == UiLanguage.En ? "N" : "Н",
        _ => cause.ToString(),
    };

    public static Cause FromKey(char value) => char.ToUpperInvariant(value) switch
    {
        'M' or 'М' => Cause.M,
        'O' or 'О' => Cause.O,
        'N' or 'Н' => Cause.N,
        _ => throw new ArgumentException($"Неизвестный код причины: {value}"),
    };
}
