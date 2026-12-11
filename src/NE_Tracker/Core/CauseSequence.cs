using System;
using System.Text;

namespace NeTracker;

public static class CauseSequence
{
    public const int MaxLength = 3;

    public static string Normalize(string value)
    {
        var builder = new StringBuilder();
        foreach (var character in value)
        {
            if (!char.IsWhiteSpace(character))
                builder.Append(CauseInfo.FromKey(character));
        }

        var result = builder.ToString();
        if (result.Length > MaxLength)
            throw new ArgumentException($"Цепочка причин не может быть длиннее {MaxLength} символов");
        return result;
    }

    public static string ToDisplay(string value)
    {
        var builder = new StringBuilder();
        foreach (var character in value)
            builder.Append(CauseInfo.FromKey(character).Label());
        return builder.ToString();
    }
}
