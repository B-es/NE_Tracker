using System;
using System.Runtime.InteropServices;

namespace NeTracker.Hotkeys;

public sealed partial class HotkeyManager
{
    private const int WmInput = 0x00FF;
    private const uint RidInput = 0x10000003;
    private const uint RidevRemove = 0x00000001;
    private const uint RidevInputSink = 0x00000100;
    private const ushort HidUsagePageGeneric = 0x01;
    private const ushort HidUsageKeyboard = 0x06;
    private const uint RimTypeKeyboard = 1;
    private const ushort RiKeyBreak = 0x01;

    [StructLayout(LayoutKind.Sequential)]
    private struct RawInputDevice
    {
        public ushort UsagePage;
        public ushort Usage;
        public uint Flags;
        public IntPtr Target;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct RawInputHeader
    {
        public uint Type;
        public uint Size;
        public IntPtr Device;
        public IntPtr WParam;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct RawKeyboard
    {
        public ushort MakeCode;
        public ushort Flags;
        public ushort Reserved;
        public ushort VKey;
        public uint Message;
        public uint ExtraInformation;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct RawInput
    {
        public RawInputHeader Header;
        public RawKeyboard Keyboard;
    }

    private bool RegisterDevices()
    {
        if (_handle == IntPtr.Zero)
            return false;

        // A key can stay "pressed" in our bookkeeping when its release was
        // delivered while the listener was off.
        _pressed.Clear();

        var devices = new[]
        {
            new RawInputDevice
            {
                UsagePage = HidUsagePageGeneric,
                Usage = HidUsageKeyboard,
                Flags = RidevInputSink,
                Target = _handle
            }
        };

        if (RegisterRawInputDevices(
                devices,
                1,
                (uint)Marshal.SizeOf<RawInputDevice>()))
            return true;

        var code = Marshal.GetLastWin32Error();
        Error?.Invoke($"Не удалось включить прослушивание клавиш (код {code})");
        return false;
    }

    private void UnregisterDevices()
    {
        _pressed.Clear();

        if (_handle == IntPtr.Zero)
            return;

        var devices = new[]
        {
            new RawInputDevice
            {
                UsagePage = HidUsagePageGeneric,
                Usage = HidUsageKeyboard,
                Flags = RidevRemove,
                Target = IntPtr.Zero
            }
        };

        RegisterRawInputDevices(
            devices,
            1,
            (uint)Marshal.SizeOf<RawInputDevice>());
    }
}
