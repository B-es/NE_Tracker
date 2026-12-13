using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Input;

namespace NeTracker.Hotkeys;

/// <summary>
/// User-rebindable global hotkeys. Keys are stored as Win32 virtual-key codes.
/// </summary>
public sealed class HotkeySettings
{
    public const int VkBack = 0x08;
    public const int VkReturn = 0x0D;
    public const int VkNumpad0 = 0x60;
    public const int VkDecimal = 0x6E;

    private readonly Dictionary<HotkeyAction, int> _bindings;

    private HotkeySettings(Dictionary<HotkeyAction, int> bindings)
    {
        _bindings = bindings;
    }

    public int this[HotkeyAction action] => _bindings[action];

    public IReadOnlyDictionary<HotkeyAction, int> Bindings => _bindings;

    public static HotkeySettings Defaults() => new(new Dictionary<HotkeyAction, int>
    {
        [HotkeyAction.Timer] = VkNumpad0,
        [HotkeyAction.TimerStart] = VkReturn,
        [HotkeyAction.StageP] = 0x61,
        [HotkeyAction.StageT] = 0x62,
        [HotkeyAction.StageS] = 0x63,
        [HotkeyAction.StageSt] = 0x64,
        [HotkeyAction.Lives0] = 0x61,
        [HotkeyAction.Lives1] = 0x62,
        [HotkeyAction.Lives2] = 0x63,
        [HotkeyAction.CauseM] = 0x61,
        [HotkeyAction.CauseO] = 0x62,
        [HotkeyAction.CauseN] = 0x63,
        [HotkeyAction.Confirm] = VkNumpad0,
        [HotkeyAction.Backspace] = VkBack,
        [HotkeyAction.DisableListener] = VkDecimal
    });

    public HotkeySettings Clone() =>
        new(new Dictionary<HotkeyAction, int>(_bindings));

    public void Set(HotkeyAction action, int virtualKey)
    {
        _bindings[action] = virtualKey;
    }

    public static HotkeySettings Load(string path)
    {
        var result = Defaults();

        if (!File.Exists(path))
            return result;

        foreach (var line in File.ReadAllLines(path))
        {
            var trimmed = line.Trim();

            if (trimmed.Length == 0 || trimmed.StartsWith("#", StringComparison.Ordinal))
                continue;

            var parts = trimmed.Split(new[] { '=' }, 2);

            if (parts.Length != 2)
                continue;

            if (!Enum.TryParse<HotkeyAction>(parts[0].Trim(), true, out var action))
                continue;

            if (!int.TryParse(parts[1].Trim(), NumberStyles.Integer,
                    CultureInfo.InvariantCulture, out var virtualKey))
                continue;

            if (IsAllowedKey(virtualKey))
                result.Set(action, virtualKey);
        }

        return result;
    }

    public void Save(string path)
    {
        var directory = Path.GetDirectoryName(path);

        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        var lines = _bindings
            .OrderBy(pair => pair.Key)
            .Select(pair => $"{pair.Key}={pair.Value}");

        File.WriteAllLines(path, lines, new UTF8Encoding(false));
    }

    /// <summary>
    /// Keys may repeat across phases (NumPad 0 is both timer and confirmation),
    /// but must be unique inside each phase.
    /// </summary>
    public string? Validate()
    {
        var groups = new (string Name, HotkeyAction[] Actions)[]
        {
            ("таймера", new[]
            {
                HotkeyAction.Timer, HotkeyAction.TimerStart, HotkeyAction.DisableListener
            }),
            ("этапов", new[]
            {
                HotkeyAction.StageP, HotkeyAction.StageT, HotkeyAction.StageS,
                HotkeyAction.StageSt, HotkeyAction.DisableListener
            }),
            ("жизней", new[]
            {
                HotkeyAction.Lives0, HotkeyAction.Lives1, HotkeyAction.Lives2,
                HotkeyAction.DisableListener
            }),
            ("причин", new[]
            {
                HotkeyAction.CauseM, HotkeyAction.CauseO, HotkeyAction.CauseN,
                HotkeyAction.Confirm, HotkeyAction.Backspace, HotkeyAction.DisableListener
            })
        };

        foreach (var group in groups)
        {
            var used = new Dictionary<int, HotkeyAction>();

            foreach (var action in group.Actions)
            {
                var virtualKey = _bindings[action];

                if (used.TryGetValue(virtualKey, out var other))
                {
                    return $"Клавиша {KeyName(virtualKey)} назначена дважды: " +
                           $"{ActionName(other)} и {ActionName(action)} (в группе {group.Name}).";
                }

                used[virtualKey] = action;
            }
        }

        return null;
    }

    public static bool IsAllowedKey(int virtualKey)
    {
        if (virtualKey <= 0 || virtualKey > 254)
            return false;

        return virtualKey is not (0x10 or 0x11 or 0x12 or 0x14 or 0x5B or 0x5C)
            && virtualKey is not (>= 0xA0 and <= 0xA5);
    }

    public static string KeyName(int virtualKey)
    {
        if (virtualKey is >= 0x60 and <= 0x69)
            return $"NumPad {virtualKey - 0x60}";

        return virtualKey switch
        {
            0x6A => "NumPad *",
            0x6B => "NumPad +",
            0x6C => "NumPad ,",
            0x6D => "NumPad -",
            0x6E => "NumPad .",
            0x6F => "NumPad /",
            VkReturn => "Enter",
            VkBack => "Backspace",
            0x09 => "Tab",
            0x1B => "Esc",
            0x20 => "Пробел",
            0x25 => "Стрелка влево",
            0x26 => "Стрелка вверх",
            0x27 => "Стрелка вправо",
            0x28 => "Стрелка вниз",
            >= 0x41 and <= 0x5A => ((char)virtualKey).ToString(),
            >= 0x30 and <= 0x39 => ((char)virtualKey).ToString(),
            >= 0x70 and <= 0x87 => $"F{virtualKey - 0x6F}",
            _ => KeyInterop.KeyFromVirtualKey(virtualKey).ToString()
        };
    }

    public static string ActionName(HotkeyAction action) => action switch
    {
        HotkeyAction.Timer => "Таймер: старт / стоп",
        HotkeyAction.TimerStart => "Таймер: только старт",
        HotkeyAction.StageP => "Этап Р",
        HotkeyAction.StageT => "Этап T",
        HotkeyAction.StageS => "Этап S",
        HotkeyAction.StageSt => "Этап ST",
        HotkeyAction.Lives0 => "Жизни 0",
        HotkeyAction.Lives1 => "Жизни 1",
        HotkeyAction.Lives2 => "Жизни 2",
        HotkeyAction.CauseM => "Причина М",
        HotkeyAction.CauseO => "Причина О",
        HotkeyAction.CauseN => "Причина Н",
        HotkeyAction.Confirm => "Подтвердить",
        HotkeyAction.Backspace => "Убрать причину",
        HotkeyAction.DisableListener => "Выключить клавиши",
        _ => action.ToString()
    };
}
