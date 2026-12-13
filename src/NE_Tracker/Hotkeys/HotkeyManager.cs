using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace NeTracker.Hotkeys;

/// <summary>
/// Global key listener built on Raw Input. Unlike RegisterHotKey it keeps
/// receiving keys while a fullscreen game owns the keyboard and it does not
/// depend on which window has focus.
/// </summary>
public sealed partial class HotkeyManager : IDisposable
{
    private HwndSource? _source;
    private IntPtr _handle;
    private Dictionary<int, HotkeyAction> _mapping = new();
    private readonly HashSet<int> _pressed = new();
    private bool _enabled;

    public event Action<HotkeyAction>? Triggered;
    public event Action<string>? Error;

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool RegisterRawInputDevices(
        RawInputDevice[] devices,
        uint count,
        uint size);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern uint GetRawInputData(
        IntPtr rawInput,
        uint command,
        IntPtr data,
        ref uint size,
        uint headerSize);

    public void Attach(Window window)
    {
        _handle = new WindowInteropHelper(window).Handle;
        _source = HwndSource.FromHwnd(_handle);
        _source?.AddHook(WndProc);
    }

    public bool SetEnabled(bool enabled)
    {
        if (enabled == _enabled)
            return true;

        if (!enabled)
        {
            UnregisterDevices();
            _enabled = false;
            return true;
        }

        if (!RegisterDevices())
            return false;

        _enabled = true;
        return true;
    }

    public bool SetBindings(Dictionary<int, HotkeyAction> mapping)
    {
        // Raw Input delivers every key, so a new mapping only changes which
        // keys are interesting; no re-registration is needed.
        _mapping = new Dictionary<int, HotkeyAction>(mapping);
        return true;
    }

    private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == WmInput)
        {
            HandleInput(lParam);
            handled = true;
        }

        return IntPtr.Zero;
    }

    private void HandleInput(IntPtr rawInput)
    {
        uint size = 0;
        var headerSize = (uint)Marshal.SizeOf<RawInputHeader>();

        GetRawInputData(rawInput, RidInput, IntPtr.Zero, ref size, headerSize);

        if (size == 0)
            return;

        var buffer = Marshal.AllocHGlobal((int)size);

        try
        {
            if (GetRawInputData(rawInput, RidInput, buffer, ref size, headerSize) != size)
                return;

            var data = Marshal.PtrToStructure<RawInput>(buffer);

            if (data.Header.Type != RimTypeKeyboard)
                return;

            var key = data.Keyboard.VKey;

            // 0xFF marks a fake key, 0 shows up for break codes we cannot map.
            if (key == 0 || key == 0xFF)
                return;

            if ((data.Keyboard.Flags & RiKeyBreak) != 0)
            {
                _pressed.Remove(key);
                return;
            }

            // Windows repeats key-down events while a key is held; report the
            // press once, like RegisterHotKey's MOD_NOREPEAT used to.
            if (!_pressed.Add(key))
                return;

            if (_mapping.TryGetValue(key, out var action))
                Triggered?.Invoke(action);
        }
        finally
        {
            Marshal.FreeHGlobal(buffer);
        }
    }

    public void Shutdown()
    {
        SetEnabled(false);
        _source?.RemoveHook(WndProc);
        _source = null;
    }

    public void Dispose() => Shutdown();
}
