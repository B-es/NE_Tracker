using System;
using System.Runtime.InteropServices;

namespace NeTracker.Hotkeys;

public sealed partial class HotkeyManager
{
    private bool Apply()
    {
        UnregisterAll();
        foreach (var pair in _mapping)
        {
            var id = _nextId++;
            if (!RegisterHotKey(_handle, id, ModNoRepeat, (uint)pair.Key))
            {
                var code = Marshal.GetLastWin32Error();
                UnregisterAll();
                Error?.Invoke($"Не удалось зарегистрировать клавишу (VK {pair.Key}, код {code})");
                return false;
            }
            _registered[id] = pair.Value;
        }
        return true;
    }

    private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == WmHotkey && _registered.TryGetValue(wParam.ToInt32(), out var action))
        {
            handled = true;
            Triggered?.Invoke(action);
        }
        return IntPtr.Zero;
    }

    private void UnregisterAll()
    {
        foreach (var id in _registered.Keys)
            UnregisterHotKey(_handle, id);
        _registered.Clear();
    }

    public void Shutdown()
    {
        SetEnabled(false);
        _source?.RemoveHook(WndProc);
        _source = null;
    }

    public void Dispose() => Shutdown();
}
