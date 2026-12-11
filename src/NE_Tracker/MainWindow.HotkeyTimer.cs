using System;
using NeTracker.Hotkeys;

namespace NeTracker;

public partial class MainWindow
{
    private void HandleHotkey(HotkeyAction action)
    {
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
