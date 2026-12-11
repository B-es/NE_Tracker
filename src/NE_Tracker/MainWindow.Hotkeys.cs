using System;
using System.Windows;
using System.Windows.Controls;
using NeTracker.Hotkeys;

namespace NeTracker;

public partial class MainWindow
{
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
        if (!_hotkeys.SetBindings(HotkeyMap.BindingsFor(_controller.Phase, _controller.Step, true)))
            _listenerEnabled = false;
        SetListenerButton();
    }
}
