using System;
using NeTracker.Hotkeys;

namespace NeTracker;

public partial class MainWindow
{
    private void HandleHotkey(HotkeyAction action)
    {
        if (action == HotkeyAction.DisableListener)
        {
            _listenerEnabled = false;
            SetListenerButton();
            ConfigureHotkeys();
            ShowMessage("Глобальные клавиши выключены. Включить можно кнопкой «Клавиши». ");
            return;
        }
        if (_controller is null) return;
        try
        {
            if (action != HotkeyAction.Timer)
            {
                HandleRegistrationHotkey(action);
                return;
            }
            _controller.ToggleTimer();
            if (_controller.Phase == AttemptPhase.Registering) ShowRegistration();
            else { ShowGame(); UpdateTimer(); }
            ConfigureHotkeys();
        }
        catch (Exception ex) { ShowMessage(ex.Message); }
    }
}
