using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Windows.Interop;
using PreySense.Helpers;

namespace PreySense.Frontend.Services
{
    /// <summary>
    /// Uses Windows Raw Input (WM_INPUT + RIDEV_INPUTSINK) on a hidden message-only window
    /// to distinguish built-in laptop keyboard (ACPI/PS2) keystrokes from external USB/Bluetooth
    /// keyboards, so lighting wake/idle timers only respond to the built-in keyboard.
    /// </summary>
    [SupportedOSPlatform("windows")]
    internal sealed class BuiltInKeyboardWatcher : IDisposable
    {
        private const int WM_INPUT = 0x00FF;
        private const uint RIM_TYPEKEYBOARD = 1;
        private const uint RID_INPUT = 0x10000003;
        private const uint RIDI_DEVICENAME = 0x20000007;
        private const uint RIDEV_INPUTSINK = 0x00000100;
        private const ushort RI_KEY_BREAK = 0x0001;
        private static readonly IntPtr HWND_MESSAGE = new(-3);

        private readonly Dictionary<IntPtr, bool> _deviceBuiltInCache = new();
        private HwndSource? _hwndSource;
        private bool _disposed;

        [StructLayout(LayoutKind.Sequential)]
        private struct RAWINPUTDEVICE
        {
            public ushort usUsagePage;
            public ushort usUsage;
            public uint dwFlags;
            public IntPtr hwndTarget;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct RAWINPUTHEADER
        {
            public uint dwType;
            public uint dwSize;
            public IntPtr hDevice;
            public IntPtr wParam;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct RAWKEYBOARD
        {
            public ushort MakeCode;
            public ushort Flags;
            public ushort Reserved;
            public ushort VKey;
            public uint Message;
            public uint ExtraInformation;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct RAWINPUT_KEYBOARD
        {
            public RAWINPUTHEADER Header;
            public RAWKEYBOARD Keyboard;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct RAWINPUTDEVICELIST
        {
            public IntPtr hDevice;
            public uint dwType;
        }

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool RegisterRawInputDevices(
            [In] RAWINPUTDEVICE[] pRawInputDevices,
            uint uiNumDevices,
            uint cbSize);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern uint GetRawInputData(
            IntPtr hRawInput,
            uint uiCommand,
            out RAWINPUT_KEYBOARD pData,
            ref uint pcbSize,
            uint cbSizeHeader);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern uint GetRawInputDeviceList(
            [Out] RAWINPUTDEVICELIST[]? pRawInputDeviceList,
            ref uint puiNumDevices,
            uint cbSize);

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern uint GetRawInputDeviceInfo(
            IntPtr hDevice,
            uint uiCommand,
            [Out] char[]? pData,
            ref uint pcbSize);

        public BuiltInKeyboardWatcher()
        {
            var dispatcher = System.Windows.Application.Current?.Dispatcher;
            if (dispatcher is null) return;
            if (dispatcher.CheckAccess())
                InitializeOnUiThread();
            else
                dispatcher.BeginInvoke(InitializeOnUiThread);
        }

        private void InitializeOnUiThread()
        {
            if (_disposed) return;
            try
            {
                if (!HasBuiltInAcpiKeyboard())
                {
                    AppLogger.Log("BuiltInKeyboardWatcher: no ACPI built-in keyboard detected; keeping default global keyboard wake.");
                    return;
                }

                var parameters = new HwndSourceParameters("PreySenseRawInputSink")
                {
                    ParentWindow = HWND_MESSAGE,
                    Width = 0,
                    Height = 0,
                    WindowStyle = 0
                };
                _hwndSource = new HwndSource(parameters);
                _hwndSource.AddHook(WndProc);

                var devices = new[]
                {
                    new RAWINPUTDEVICE
                    {
                        usUsagePage = 0x01, // Generic Desktop Controls
                        usUsage = 0x06,     // Keyboard
                        dwFlags = RIDEV_INPUTSINK,
                        hwndTarget = _hwndSource.Handle
                    }
                };

                if (RegisterRawInputDevices(devices, (uint)devices.Length, (uint)Marshal.SizeOf<RAWINPUTDEVICE>()))
                {
                    KeyboardActivity.SetBuiltInRawInputFilterActive(true);
                    AppLogger.Log("BuiltInKeyboardWatcher: active (external USB/Bluetooth keyboards will not wake built-in lighting).");
                }
                else
                {
                    AppLogger.Log($"BuiltInKeyboardWatcher: RegisterRawInputDevices failed (error {Marshal.GetLastWin32Error()}).");
                    DisposeHwndOnUiThread();
                }
            }
            catch (Exception ex)
            {
                AppLogger.Log($"BuiltInKeyboardWatcher init failed: {ex.Message}");
                DisposeHwndOnUiThread();
            }
        }

        private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == WM_INPUT && !_disposed)
            {
                ProcessRawInput(lParam);
            }
            return IntPtr.Zero;
        }

        private void ProcessRawInput(IntPtr hRawInput)
        {
            uint size = (uint)Marshal.SizeOf<RAWINPUT_KEYBOARD>();
            uint headerSize = (uint)Marshal.SizeOf<RAWINPUTHEADER>();
            uint read = GetRawInputData(hRawInput, RID_INPUT, out RAWINPUT_KEYBOARD raw, ref size, headerSize);
            if (read == uint.MaxValue || read < headerSize) return;
            if (raw.Header.dwType != RIM_TYPEKEYBOARD) return;
            if (raw.Header.hDevice == IntPtr.Zero) return;
            if ((raw.Keyboard.Flags & RI_KEY_BREAK) != 0) return;

            if (IsBuiltInKeyboardDevice(raw.Header.hDevice))
            {
                KeyboardActivity.NoteBuiltInKeyDown();
            }
        }

        private bool IsBuiltInKeyboardDevice(IntPtr hDevice)
        {
            if (_deviceBuiltInCache.TryGetValue(hDevice, out bool cached))
                return cached;

            bool isBuiltIn = IsBuiltInKeyboardPath(GetDeviceName(hDevice));
            if (_deviceBuiltInCache.Count > 64)
                _deviceBuiltInCache.Clear();
            _deviceBuiltInCache[hDevice] = isBuiltIn;
            return isBuiltIn;
        }

        private static bool HasBuiltInAcpiKeyboard()
        {
            uint count = 0;
            uint structSize = (uint)Marshal.SizeOf<RAWINPUTDEVICELIST>();
            if (GetRawInputDeviceList(null, ref count, structSize) != 0 || count == 0)
                return false;

            var list = new RAWINPUTDEVICELIST[count];
            uint filled = GetRawInputDeviceList(list, ref count, structSize);
            if (filled == uint.MaxValue)
                return false;

            for (int i = 0; i < filled; i++)
            {
                if (list[i].dwType != RIM_TYPEKEYBOARD) continue;
                if (IsBuiltInKeyboardPath(GetDeviceName(list[i].hDevice)))
                    return true;
            }
            return false;
        }

        private static string GetDeviceName(IntPtr hDevice)
        {
            uint charCount = 0;
            if (GetRawInputDeviceInfo(hDevice, RIDI_DEVICENAME, null, ref charCount) != 0 || charCount == 0 || charCount > 4096)
                return string.Empty;

            var buffer = new char[charCount];
            uint result = GetRawInputDeviceInfo(hDevice, RIDI_DEVICENAME, buffer, ref charCount);
            if (result == uint.MaxValue || result == 0)
                return string.Empty;

            return new string(buffer, 0, (int)Math.Min(result, buffer.Length)).TrimEnd('\0');
        }

        private static bool IsBuiltInKeyboardPath(string deviceName) =>
            !string.IsNullOrEmpty(deviceName) &&
            deviceName.Contains("ACPI#", StringComparison.OrdinalIgnoreCase);

        private void DisposeHwndOnUiThread()
        {
            if (_hwndSource is null) return;
            try
            {
                _hwndSource.RemoveHook(WndProc);
                _hwndSource.Dispose();
            }
            catch { }
            _hwndSource = null;
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            KeyboardActivity.SetBuiltInRawInputFilterActive(false);

            var dispatcher = System.Windows.Application.Current?.Dispatcher;
            if (dispatcher is not null && !dispatcher.HasShutdownStarted)
            {
                if (dispatcher.CheckAccess())
                    DisposeHwndOnUiThread();
                else
                    dispatcher.BeginInvoke(DisposeHwndOnUiThread);
            }
            else
            {
                DisposeHwndOnUiThread();
            }
        }
    }
}
