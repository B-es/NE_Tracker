using System.ComponentModel;

namespace NeTracker;

/// <summary>
/// The single language toggle in the title bar. The button binds to this
/// object, so its caption always follows the active language no matter which
/// code path changes it.
/// </summary>
public sealed class LanguageToggle : INotifyPropertyChanged
{
    public static LanguageToggle Instance { get; } = new();

    public string Label => Loc.Current == UiLanguage.En ? "EN" : "RU";

    public string Tooltip => Loc.Tr(
        Loc.Current == UiLanguage.En ? "Переключить на русский" : "Переключить на английский");

    public event PropertyChangedEventHandler? PropertyChanged;

    public void Refresh()
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Label)));
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Tooltip)));
    }
}
