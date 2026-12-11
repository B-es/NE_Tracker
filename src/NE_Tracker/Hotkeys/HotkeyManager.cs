using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace NeTracker.Hotkeys;

public sealed partial class HotkeyManager : IDisposable
{
    private const int WmHotkey = 0x0312;
    private const uint ModNoRepeat = 0x4000;
    private HwndSource? _source;
    private IntPtr _handle;
    private int _nextId = 0xB000;
    private readonly Dictionary<int, HotkeyAction> _registered = new();
    private Dictionary<int, HotkeyAction> _mapping = new();
    private bool _enabled;

    public event Action<HotkeyAction>? Triggered;
    public event Action<string>? Error;

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint modifiers, uint vk);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

    public void Attach(Window window)
    {
        _handle = new WindowInteropHelper(window).Handle;
        _source = HwndSource.FromHwnd(_handle);
        _source?.AddHook(WndProc);
    }

    public bool SetEnabled(bool enabled)
    {
        if (enabled == _enabled) return true;
        if (!enabled)
        {
            UnregisterAll();
            _enabled = false;
            return true;
        }
        _enabled = true;
        if (Apply()) return true;
        _enabled = false;
        return false;
    }

    public bool SetBindings(Dictionary<int, HotkeyAction> mapping)
    {
        _mapping = new Dictionary<int, HotkeyAction>(mapping);
        return !_enabled || Apply();
    }
}
