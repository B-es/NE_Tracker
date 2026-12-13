using System;
using System.Windows;
using NeTracker.Hotkeys;

namespace NeTracker;

public partial class MainWindow
{
    private HotkeySettings LoadHotkeySettings()
    {
        try
        {
            return HotkeySettings.Load(_paths.HotkeysPath);
        }
        catch (Exception)
        {
            return HotkeySettings.Defaults();
        }
    }

    private void ConfigureHotkeys()
    {
        if (_controller is null || _session is null || !_listenerEnabled)
        {
            _hotkeys.SetBindings(new());
            _hotkeys.SetEnabled(false);
            return;
        }
        if (!_hotkeys.SetEnabled(true))
        {
            _listenerEnabled = false;
            SetListenerButton();
            return;
        }
        if (!_hotkeys.SetBindings(
                HotkeyMap.BindingsFor(_controller.Phase, _controller.Step, true, _hotkeySettings)))
            _listenerEnabled = false;
        SetListenerButton();
    }

    private void UpdateHotkeyHints()
    {
        var settings = _hotkeySettings;

        HintText.Text =
            $"{HotkeySettings.KeyName(settings[HotkeyAction.Timer])} — {Loc.Tr("старт / стоп")} · " +
            $"{HotkeySettings.KeyName(settings[HotkeyAction.TimerStart])} — {Loc.Tr("старт")} · " +
            $"{HotkeySettings.KeyName(settings[HotkeyAction.DisableListener])} — {Loc.Tr("выключить клавиши")}";

        CauseHintText.Text =
            $"{HotkeySettings.KeyName(settings[HotkeyAction.CauseM])} / " +
            $"{HotkeySettings.KeyName(settings[HotkeyAction.CauseO])} / " +
            $"{HotkeySettings.KeyName(settings[HotkeyAction.CauseN])} — {Loc.Tr("причины")} · " +
            $"{HotkeySettings.KeyName(settings[HotkeyAction.Confirm])} — {Loc.Tr("подтвердить")} · " +
            $"{HotkeySettings.KeyName(settings[HotkeyAction.Backspace])} — {Loc.Tr("удалить")}";
    }

    private void UpdateLanguageButtons()
    {
        var accent = (Style)FindResource("AccentButton");

        LanguageRuButton.Style = Loc.Current == UiLanguage.Ru ? accent : null;
        LanguageEnButton.Style = Loc.Current == UiLanguage.En ? accent : null;
    }

    private void LanguageRu_Click(object sender, RoutedEventArgs e) =>
        ApplyLanguage(UiLanguage.Ru);

    private void LanguageEn_Click(object sender, RoutedEventArgs e) =>
        ApplyLanguage(UiLanguage.En);

    private void ApplyLanguage(UiLanguage language)
    {
        if (Loc.Current != language)
            Loc.SetLanguage(language);

        UpdateLanguageButtons();
    }

    private void OnLanguageChanged()
    {
        UpdateLanguageButtons();
        UpdateHotkeyHints();
        UpdateSessionText();

        if (_controller?.Phase == AttemptPhase.Registering)
            ShowRegistration();
        else
            Loc.Apply(this);
    }

    private void HotkeySettings_Click(object sender, RoutedEventArgs e)
    {
        var wasEnabled = _listenerEnabled;

        if (wasEnabled)
        {
            _listenerEnabled = false;
            ConfigureHotkeys();
        }

        var dialog = new HotkeySettingsWindow(_hotkeySettings) { Owner = this };

        try
        {
            if (dialog.ShowDialog() == true)
            {
                _hotkeySettings = dialog.Result;

                try
                {
                    _hotkeySettings.Save(_paths.HotkeysPath);
                }
                catch (Exception ex)
                {
                    ShowMessage($"Не удалось сохранить клавиши: {ex.Message}");
                }

                UpdateHotkeyHints();
            }
        }
        finally
        {
            _listenerEnabled = wasEnabled;
            ConfigureHotkeys();
        }
    }
}
