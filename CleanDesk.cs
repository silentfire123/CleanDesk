using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly: AssemblyTitle("CleanDesk")]
[assembly: AssemblyDescription("Lightweight Windows utility to auto-hide desktop icons and hide the taskbar only on a pure desktop (Wallpaper Engine friendly).")]
[assembly: AssemblyProduct("CleanDesk")]
[assembly: AssemblyCopyright("Copyright (c) 2026 silentfire123")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]

namespace CleanDesk
{
    internal static class NativeMethods
    {
        public const int SW_HIDE = 0;
        public const int SW_SHOWNA = 8;
        public const int SW_SHOW = 5;

        public const int GWL_STYLE = -16;
        public const int GWL_EXSTYLE = -20;

        public const int WS_EX_TOOLWINDOW = 0x00000080;
        public const int WS_EX_APPWINDOW = 0x00040000;
        public const int WS_EX_NOACTIVATE = 0x08000000;

        public const uint GW_OWNER = 4;
        public const uint GA_ROOT = 2;

        public const int DWMWA_CLOAKED = 14;

        public const int WH_MOUSE_LL = 14;
        public const int WH_KEYBOARD_LL = 13;

        public const int WM_LBUTTONDOWN = 0x0201;
        public const int WM_LBUTTONUP = 0x0202;
        public const int WM_RBUTTONDOWN = 0x0204;
        public const int WM_MBUTTONDOWN = 0x0207;
        public const int WM_MOUSEMOVE = 0x0200;
        public const int WM_KEYDOWN = 0x0100;
        public const int WM_SYSKEYDOWN = 0x0104;
        public const int WM_HOTKEY = 0x0312;

        public const int VK_LWIN = 0x5B;
        public const int VK_RWIN = 0x5C;
        public const int VK_LBUTTON = 0x01;
        public const int VK_SHIFT = 0x10;
        public const int VK_CONTROL = 0x11;
        public const int VK_MENU = 0x12;

        public const uint MOD_ALT = 0x0001;
        public const uint MOD_CONTROL = 0x0002;
        public const uint MOD_NOREPEAT = 0x4000;

        public const uint EVENT_SYSTEM_FOREGROUND = 0x0003;
        public const uint EVENT_SYSTEM_MINIMIZESTART = 0x0016;
        public const uint EVENT_SYSTEM_MINIMIZEEND = 0x0017;
        public const uint WINEVENT_OUTOFCONTEXT = 0x0000;
        public const uint WINEVENT_SKIPOWNPROCESS = 0x0002;

        public const uint LVM_GETSELECTEDCOUNT = 0x1032;

        public static readonly IntPtr DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2 = new IntPtr(-4);

        [StructLayout(LayoutKind.Sequential)]
        public struct POINT
        {
            public int X;
            public int Y;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;

            public int Width { get { return Right - Left; } }
            public int Height { get { return Bottom - Top; } }

            public bool Contains(int x, int y, int pad = 0)
            {
                return x >= Left - pad && x <= Right + pad && y >= Top - pad && y <= Bottom + pad;
            }
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct MSLLHOOKSTRUCT
        {
            public POINT pt;
            public uint mouseData;
            public uint flags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct KBDLLHOOKSTRUCT
        {
            public uint vkCode;
            public uint scanCode;
            public uint flags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct MONITORINFO
        {
            public int cbSize;
            public RECT rcMonitor;
            public RECT rcWork;
            public uint dwFlags;
        }

        public delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);
        public delegate bool MonitorEnumProc(IntPtr hMonitor, IntPtr hdcMonitor, ref RECT lprcMonitor, IntPtr dwData);
        public delegate IntPtr LowLevelProc(int nCode, IntPtr wParam, IntPtr lParam);
        public delegate void WinEventDelegate(IntPtr hWinEventHook, uint eventType, IntPtr hwnd, int idObject, int idChild, uint dwEventThread, uint dwmsEventTime);

        public const uint MONITOR_DEFAULTTONEAREST = 2;

        [DllImport("user32.dll")]
        public static extern IntPtr MonitorFromPoint(POINT pt, uint dwFlags);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern bool GetMonitorInfo(IntPtr hMonitor, ref MONITORINFO lpmi);

        [DllImport("user32.dll")]
        public static extern bool EnumDisplayMonitors(IntPtr hdc, IntPtr lprcClip, MonitorEnumProc lpfnEnum, IntPtr dwData);

        [DllImport("user32.dll")]
        public static extern bool SetProcessDPIAware();

        [DllImport("user32.dll")]
        public static extern bool SetProcessDpiAwarenessContext(IntPtr dpiContext);

        [DllImport("user32.dll")]
        public static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

        [DllImport("user32.dll")]
        public static extern bool EnumChildWindows(IntPtr hWndParent, EnumWindowsProc lpEnumFunc, IntPtr lParam);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern IntPtr FindWindowEx(IntPtr hwndParent, IntPtr hwndChildAfter, string lpszClass, string lpszWindow);

        [DllImport("user32.dll")]
        public static extern bool IsWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool IsIconic(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        [DllImport("user32.dll")]
        public static extern bool InvalidateRect(IntPtr hWnd, IntPtr lpRect, bool bErase);

        [DllImport("user32.dll")]
        public static extern bool UpdateWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        public static extern IntPtr WindowFromPoint(POINT point);

        [DllImport("user32.dll")]
        public static extern IntPtr GetAncestor(IntPtr hWnd, uint gaFlags);

        [DllImport("user32.dll")]
        public static extern IntPtr GetWindow(IntPtr hWnd, uint uCmd);

        [DllImport("user32.dll")]
        public static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll")]
        public static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

        [DllImport("user32.dll")]
        public static extern bool GetCursorPos(out POINT lpPoint);

        [DllImport("user32.dll")]
        public static extern short GetAsyncKeyState(int vKey);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

        [DllImport("user32.dll")]
        public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        [DllImport("user32.dll")]
        public static extern IntPtr SendMessage(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        public static extern uint GetDoubleClickTime();

        [DllImport("user32.dll")]
        public static extern int GetSystemMetrics(int nIndex);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern uint RegisterWindowMessage(string lpString);

        [DllImport("user32.dll")]
        public static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll")]
        public static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern IntPtr SetWindowsHookEx(int idHook, LowLevelProc lpfn, IntPtr hMod, uint dwThreadId);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool UnhookWindowsHookEx(IntPtr hhk);

        [DllImport("user32.dll")]
        public static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        public static extern IntPtr SetWinEventHook(uint eventMin, uint eventMax, IntPtr hmodWinEventProc, WinEventDelegate lpfnWinEventProc, uint idProcess, uint idThread, uint dwFlags);

        [DllImport("user32.dll")]
        public static extern bool UnhookWinEvent(IntPtr hWinEventHook);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        public static extern IntPtr GetModuleHandle(string lpModuleName);

        [DllImport("dwmapi.dll")]
        public static extern int DwmGetWindowAttribute(IntPtr hwnd, int dwAttribute, out int pvAttribute, int cbAttribute);

        [DllImport("oleacc.dll")]
        public static extern int AccessibleObjectFromPoint(POINT pt, [MarshalAs(UnmanagedType.Interface)] out object ppacc, out object pvarChild);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool DestroyIcon(IntPtr hIcon);

        public static string GetWindowClass(IntPtr hWnd)
        {
            if (hWnd == IntPtr.Zero) return string.Empty;
            var sb = new StringBuilder(256);
            int len = GetClassName(hWnd, sb, sb.Capacity);
            return len > 0 ? sb.ToString() : string.Empty;
        }

        public static bool IsKeyDown(int vk)
        {
            return (GetAsyncKeyState(vk) & 0x8000) != 0;
        }
    }

    internal sealed class AppSettings
    {
        public bool EnableIconAutoHide = true;
        public bool EnableDesktopTaskbarAutoHide = true;
        public bool EnableDoubleClickToggle = true;
        public bool EnableSingleClickReveal = true;
        public bool EnableMiddleClickToggle = false;
        public int AutoHideDelaySeconds = 5;

        private static string ConfigPath
        {
            get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "CleanDesk.ini"); }
        }

        public static AppSettings Load()
        {
            var s = new AppSettings();
            try
            {
                if (!File.Exists(ConfigPath)) return s;
                foreach (var raw in File.ReadAllLines(ConfigPath, Encoding.UTF8))
                {
                    var line = raw.Trim();
                    if (line.Length == 0 || line.StartsWith("#") || line.StartsWith(";")) continue;
                    int eq = line.IndexOf('=');
                    if (eq <= 0) continue;
                    string key = line.Substring(0, eq).Trim();
                    string val = line.Substring(eq + 1).Trim();
                    bool b;
                    int n;
                    switch (key)
                    {
                        case "EnableIconAutoHide": if (bool.TryParse(val, out b)) s.EnableIconAutoHide = b; break;
                        case "EnableDesktopTaskbarAutoHide": if (bool.TryParse(val, out b)) s.EnableDesktopTaskbarAutoHide = b; break;
                        case "EnableDoubleClickToggle": if (bool.TryParse(val, out b)) s.EnableDoubleClickToggle = b; break;
                        case "EnableSingleClickReveal": if (bool.TryParse(val, out b)) s.EnableSingleClickReveal = b; break;
                        case "EnableMiddleClickToggle": if (bool.TryParse(val, out b)) s.EnableMiddleClickToggle = b; break;
                        case "AutoHideDelaySeconds": if (int.TryParse(val, out n) && n >= 0 && n <= 300) s.AutoHideDelaySeconds = n; break;
                    }
                }
            }
            catch { }
            return s;
        }

        public void Save()
        {
            try
            {
                var lines = new[]
                {
                    "# CleanDesk configuration",
                    "EnableIconAutoHide=" + EnableIconAutoHide,
                    "EnableDesktopTaskbarAutoHide=" + EnableDesktopTaskbarAutoHide,
                    "EnableDoubleClickToggle=" + EnableDoubleClickToggle,
                    "EnableSingleClickReveal=" + EnableSingleClickReveal,
                    "EnableMiddleClickToggle=" + EnableMiddleClickToggle,
                    "AutoHideDelaySeconds=" + AutoHideDelaySeconds
                };
                File.WriteAllLines(ConfigPath, lines, Encoding.UTF8);
            }
            catch { }
        }
    }

    internal static class StartupManager
    {
        private const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string AppValueName = "CleanDesk";

        public static bool IsEnabled()
        {
            try
            {
                using (var key = Registry.CurrentUser.OpenSubKey(RunKeyPath, false))
                {
                    if (key == null) return false;
                    var val = key.GetValue(AppValueName) as string;
                    return !string.IsNullOrWhiteSpace(val);
                }
            }
            catch
            {
                return false;
            }
        }

        public static void SetEnabled(bool enabled)
        {
            try
            {
                using (var key = Registry.CurrentUser.OpenSubKey(RunKeyPath, true))
                {
                    if (key == null) return;
                    if (enabled)
                    {
                        string exe = Application.ExecutablePath;
                        key.SetValue(AppValueName, "\"" + exe + "\"", RegistryValueKind.String);
                    }
                    else
                    {
                        key.DeleteValue(AppValueName, false);
                    }
                }
            }
            catch { }
        }
    }

    internal sealed class DesktopController
    {
        private static readonly HashSet<string> IgnoredClasses = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Progman",
            "WorkerW",
            "Shell_TrayWnd",
            "Shell_SecondaryTrayWnd",
            "Shell_InputSwitchTopLevelWindow",
            "DummyDWMListenerWindow",
            "EdgeUiInputTopWndClass",
            "NotifyIconOverflowWindow",
            "TaskListThumbnailWnd",
            "TaskListOverlayWnd",
            "MultitaskingViewFrame",
            "ForegroundStaging",
            "Windows.UI.Core.CoreWindow",
            "XamlExplorerHostIslandWindow",
            "TopLevelWindowForOverflowXamlIsland",
            "Shell_LightDismissOverlay",
            "#32768",
            "tooltips_class32"
        };

        private static readonly HashSet<string> TaskbarUiProcesses = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "StartMenuExperienceHost",
            "SearchApp",
            "SearchHost",
            "ShellExperienceHost",
            "LockApp"
        };

        private readonly int _selfPid = Process.GetCurrentProcess().Id;
        private IntPtr _desktopHost = IntPtr.Zero;
        private IntPtr _defView = IntPtr.Zero;
        private IntPtr _sysListView = IntPtr.Zero;
        private IntPtr _primaryTray = IntPtr.Zero;
        private readonly Dictionary<IntPtr, NativeMethods.RECT> _lastKnownTrayRects = new Dictionary<IntPtr, NativeMethods.RECT>();

        public IntPtr DesktopHostHandle { get { EnsureDesktopHandles(); return _desktopHost; } }
        public IntPtr DefViewHandle { get { EnsureDesktopHandles(); return _defView; } }
        public IntPtr SysListViewHandle { get { EnsureDesktopHandles(); return _sysListView; } }

        public void InvalidateHandles()
        {
            _desktopHost = IntPtr.Zero;
            _defView = IntPtr.Zero;
            _sysListView = IntPtr.Zero;
            _primaryTray = IntPtr.Zero;
        }

        public void EnsureDesktopHandles()
        {
            if (_sysListView != IntPtr.Zero && NativeMethods.IsWindow(_sysListView) &&
                _defView != IntPtr.Zero && NativeMethods.IsWindow(_defView) &&
                _desktopHost != IntPtr.Zero && NativeMethods.IsWindow(_desktopHost))
            {
                return;
            }

            _desktopHost = IntPtr.Zero;
            _defView = IntPtr.Zero;
            _sysListView = IntPtr.Zero;

            // 1. Standard desktop without Wallpaper Engine WorkerW reparenting
            IntPtr progman = NativeMethods.FindWindow("Progman", null);
            if (progman != IntPtr.Zero)
            {
                IntPtr def = NativeMethods.FindWindowEx(progman, IntPtr.Zero, "SHELLDLL_DefView", null);
                if (def != IntPtr.Zero)
                {
                    _desktopHost = progman;
                    _defView = def;
                    _sysListView = NativeMethods.FindWindowEx(def, IntPtr.Zero, "SysListView32", null);
                }
            }

            // 2. Wallpaper Engine / slideshow reparents SHELLDLL_DefView under a WorkerW
            if (_sysListView == IntPtr.Zero)
            {
                NativeMethods.EnumWindows((hWnd, lParam) =>
                {
                    IntPtr def = NativeMethods.FindWindowEx(hWnd, IntPtr.Zero, "SHELLDLL_DefView", null);
                    if (def != IntPtr.Zero)
                    {
                        IntPtr lv = NativeMethods.FindWindowEx(def, IntPtr.Zero, "SysListView32", null);
                        if (lv != IntPtr.Zero)
                        {
                            _desktopHost = hWnd;
                            _defView = def;
                            _sysListView = lv;
                            return false;
                        }
                    }
                    return true;
                }, IntPtr.Zero);
            }
        }

        public List<IntPtr> GetAllTaskbars()
        {
            var list = new List<IntPtr>();
            if (_primaryTray == IntPtr.Zero || !NativeMethods.IsWindow(_primaryTray))
            {
                _primaryTray = NativeMethods.FindWindow("Shell_TrayWnd", null);
            }
            if (_primaryTray != IntPtr.Zero)
            {
                list.Add(_primaryTray);
            }

            IntPtr sec = IntPtr.Zero;
            while ((sec = NativeMethods.FindWindowEx(IntPtr.Zero, sec, "Shell_SecondaryTrayWnd", null)) != IntPtr.Zero)
            {
                list.Add(sec);
            }

            foreach (var h in list)
            {
                NativeMethods.RECT r;
                if (NativeMethods.GetWindowRect(h, out r) && r.Width > 0 && r.Height > 0)
                {
                    _lastKnownTrayRects[h] = r;
                }
            }
            return list;
        }

        public bool AreIconsVisible()
        {
            EnsureDesktopHandles();
            return _sysListView != IntPtr.Zero && NativeMethods.IsWindowVisible(_sysListView);
        }

        public void SetIconsVisible(bool visible)
        {
            EnsureDesktopHandles();
            if (_sysListView == IntPtr.Zero) return;

            bool current = NativeMethods.IsWindowVisible(_sysListView);
            if (current == visible) return;

            NativeMethods.ShowWindow(_sysListView, visible ? NativeMethods.SW_SHOWNA : NativeMethods.SW_HIDE);
            if (visible)
            {
                NativeMethods.InvalidateRect(_sysListView, IntPtr.Zero, true);
                NativeMethods.UpdateWindow(_sysListView);
            }
        }

        public bool IsTaskbarVisible()
        {
            var trays = GetAllTaskbars();
            foreach (var h in trays)
            {
                if (NativeMethods.IsWindowVisible(h)) return true;
            }
            return false;
        }

        public void SetTaskbarVisible(bool visible)
        {
            var trays = GetAllTaskbars();
            foreach (var h in trays)
            {
                bool current = NativeMethods.IsWindowVisible(h);
                if (current != visible)
                {
                    NativeMethods.ShowWindow(h, visible ? NativeMethods.SW_SHOWNA : NativeMethods.SW_HIDE);
                }
            }
        }

        public bool IsDesktopRenamingActive()
        {
            EnsureDesktopHandles();
            if (_sysListView == IntPtr.Zero) return false;
            IntPtr edit = NativeMethods.FindWindowEx(_sysListView, IntPtr.Zero, "Edit", null);
            return edit != IntPtr.Zero && NativeMethods.IsWindowVisible(edit);
        }

        public bool IsPointOnDesktopSurface(NativeMethods.POINT pt)
        {
            EnsureDesktopHandles();
            IntPtr hit = NativeMethods.WindowFromPoint(pt);
            if (hit == IntPtr.Zero) return false;
            if (hit == _sysListView || hit == _defView) return true;

            string cls = NativeMethods.GetWindowClass(hit);
            if (cls == "Progman" || cls == "WorkerW" || cls == "SHELLDLL_DefView" ||
                cls.StartsWith("WPEDesktop", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            IntPtr root = NativeMethods.GetAncestor(hit, NativeMethods.GA_ROOT);
            if (root != IntPtr.Zero)
            {
                string rootCls = NativeMethods.GetWindowClass(root);
                if (rootCls == "Progman" || rootCls == "WorkerW")
                {
                    return true;
                }
            }
            return false;
        }

        public bool IsPointOnEmptyDesktopSpace(NativeMethods.POINT pt)
        {
            if (!IsPointOnDesktopSurface(pt)) return false;

            // When icons are hidden, there are no icons to hit.
            if (!AreIconsVisible()) return true;

            // Zero-injection hit-test using standard Windows Accessibility (oleacc.dll).
            // On desktop SysListView32: childId == 0 (CHILDID_SELF) means empty background; > 0 means an icon item.
            try
            {
                object accObj;
                object childObj;
                int hr = NativeMethods.AccessibleObjectFromPoint(pt, out accObj, out childObj);
                if (hr == 0 && childObj is int)
                {
                    int childId = (int)childObj;
                    if (childId > 0) return false;
                    if (childId == 0)
                    {
                        // Belt-and-suspenders: if an icon was just selected by click #1, treat cautiously
                        return true;
                    }
                }
            }
            catch { }

            // Fallback: check if any icon is currently selected
            IntPtr selectedCount = NativeMethods.SendMessage(_sysListView, NativeMethods.LVM_GETSELECTEDCOUNT, IntPtr.Zero, IntPtr.Zero);
            return selectedCount == IntPtr.Zero;
        }

        public bool HasAnyIconSelected()
        {
            EnsureDesktopHandles();
            if (_sysListView == IntPtr.Zero || !NativeMethods.IsWindowVisible(_sysListView)) return false;
            return NativeMethods.SendMessage(_sysListView, NativeMethods.LVM_GETSELECTEDCOUNT, IntPtr.Zero, IntPtr.Zero) != IntPtr.Zero;
        }

        public bool IsPopupMenuOpen()
        {
            IntPtr menu = NativeMethods.FindWindow("#32768", null);
            return menu != IntPtr.Zero && NativeMethods.IsWindowVisible(menu);
        }

        public bool IsTaskbarOrStartUiActive()
        {
            IntPtr overflow = NativeMethods.FindWindow("NotifyIconOverflowWindow", null);
            if (overflow != IntPtr.Zero && NativeMethods.IsWindowVisible(overflow)) return true;

            IntPtr fg = NativeMethods.GetForegroundWindow();
            if (fg != IntPtr.Zero)
            {
                string cls = NativeMethods.GetWindowClass(fg);
                if (cls == "Shell_TrayWnd" || cls == "Shell_SecondaryTrayWnd" ||
                    cls == "NotifyIconOverflowWindow" || cls == "MultitaskingViewFrame" ||
                    cls == "XamlExplorerHostIslandWindow" || cls == "TopLevelWindowForOverflowXamlIsland")
                {
                    return true;
                }

                uint pid;
                NativeMethods.GetWindowThreadProcessId(fg, out pid);
                if (pid != 0)
                {
                    string procName = TryGetProcessName((int)pid);
                    if (TaskbarUiProcesses.Contains(procName))
                    {
                        int cloaked = 0;
                        NativeMethods.DwmGetWindowAttribute(fg, NativeMethods.DWMWA_CLOAKED, out cloaked, 4);
                        if (cloaked == 0 && NativeMethods.IsWindowVisible(fg))
                        {
                            return true;
                        }
                    }
                }
            }
            return false;
        }

        public List<Rectangle> GetAllMonitorRects()
        {
            var rects = new List<Rectangle>();
            NativeMethods.EnumDisplayMonitors(IntPtr.Zero, IntPtr.Zero, (IntPtr hMon, IntPtr hdc, ref NativeMethods.RECT r, IntPtr data) =>
            {
                rects.Add(Rectangle.FromLTRB(r.Left, r.Top, r.Right, r.Bottom));
                return true;
            }, IntPtr.Zero);
            return rects;
        }

        public bool IsCursorInTaskbarZone(bool taskbarCurrentlyVisible)
        {
            NativeMethods.POINT pt;
            if (!NativeMethods.GetCursorPos(out pt)) return false;

            var trays = GetAllTaskbars();
            foreach (var h in trays)
            {
                NativeMethods.RECT r;
                if (!_lastKnownTrayRects.TryGetValue(h, out r)) continue;

                if (taskbarCurrentlyVisible)
                {
                    if (r.Contains(pt.X, pt.Y, 6)) return true;
                }
                else
                {
                    // Trigger edge detection adapts to bottom / top / left / right taskbar placement in physical DPI pixels
                    int edgeThickness = 5;
                    var center = new NativeMethods.POINT { X = r.Left + r.Width / 2, Y = r.Top + r.Height / 2 };
                    IntPtr hMon = NativeMethods.MonitorFromPoint(center, NativeMethods.MONITOR_DEFAULTTONEAREST);
                    var mi = new NativeMethods.MONITORINFO { cbSize = Marshal.SizeOf(typeof(NativeMethods.MONITORINFO)) };
                    if (!NativeMethods.GetMonitorInfo(hMon, ref mi)) continue;
                    var sb = mi.rcMonitor;

                    bool horizontal = r.Width >= r.Height;
                    if (horizontal)
                    {
                        if (pt.X < sb.Left || pt.X > sb.Right) continue;
                        bool atBottom = (r.Top + r.Height / 2) > (sb.Top + sb.Height / 2);
                        if (atBottom && pt.Y >= sb.Bottom - edgeThickness) return true;
                        if (!atBottom && pt.Y <= sb.Top + edgeThickness) return true;
                    }
                    else
                    {
                        if (pt.Y < sb.Top || pt.Y > sb.Bottom) continue;
                        bool atRight = (r.Left + r.Width / 2) > (sb.Left + sb.Width / 2);
                        if (atRight && pt.X >= sb.Right - edgeThickness) return true;
                        if (!atRight && pt.X <= sb.Left + edgeThickness) return true;
                    }
                }
            }
            return false;
        }

        public bool HasVisibleAppWindow(out string sampleWindow)
        {
            EnsureDesktopHandles();
            bool found = false;
            string sample = string.Empty;

            var monitorRects = GetAllMonitorRects();
            IntPtr desktopHost = _desktopHost;

            // EnumWindows walks in Z-order from top to bottom.
            // Stopping at desktopHost guarantees Win+D (Show Desktop, which raises the desktop layer above apps) is detected as pure desktop!
            NativeMethods.EnumWindows((hWnd, lParam) =>
            {
                if (desktopHost != IntPtr.Zero && hWnd == desktopHost) return false;
                if (!NativeMethods.IsWindowVisible(hWnd)) return true;
                if (NativeMethods.IsIconic(hWnd)) return true;

                int cloaked = 0;
                NativeMethods.DwmGetWindowAttribute(hWnd, NativeMethods.DWMWA_CLOAKED, out cloaked, 4);
                if (cloaked != 0) return true;

                uint pid;
                NativeMethods.GetWindowThreadProcessId(hWnd, out pid);
                if ((int)pid == _selfPid) return true;

                string cls = NativeMethods.GetWindowClass(hWnd);
                if (IgnoredClasses.Contains(cls)) return true;
                if (cls.StartsWith("WPEDesktop", StringComparison.OrdinalIgnoreCase)) return true;

                int exStyle = NativeMethods.GetWindowLong(hWnd, NativeMethods.GWL_EXSTYLE);
                bool isAppWindow = (exStyle & NativeMethods.WS_EX_APPWINDOW) != 0;
                bool isToolWindow = (exStyle & NativeMethods.WS_EX_TOOLWINDOW) != 0;
                bool isNoActivate = (exStyle & NativeMethods.WS_EX_NOACTIVATE) != 0;

                if (!isAppWindow && (isToolWindow || isNoActivate)) return true;

                IntPtr owner = NativeMethods.GetWindow(hWnd, NativeMethods.GW_OWNER);
                if (!isAppWindow && owner != IntPtr.Zero) return true;

                NativeMethods.RECT r;
                if (!NativeMethods.GetWindowRect(hWnd, out r)) return true;
                if (r.Width < 60 || r.Height < 40) return true;

                // Must actually intersect a visible screen area (ignores off-screen windows)
                var rect = Rectangle.FromLTRB(r.Left, r.Top, r.Right, r.Bottom);
                bool onScreen = false;
                foreach (var sb in monitorRects)
                {
                    var inter = Rectangle.Intersect(rect, sb);
                    if (inter.Width >= 30 && inter.Height >= 30)
                    {
                        onScreen = true;
                        break;
                    }
                }
                if (!onScreen) return true;

                string procName = TryGetProcessName((int)pid);
                if (TaskbarUiProcesses.Contains(procName)) return true;

                found = true;
                sample = procName + " [" + cls + "]";
                return false;
            }, IntPtr.Zero);

            sampleWindow = sample;
            return found;
        }

        private static string TryGetProcessName(int pid)
        {
            try
            {
                using (var p = Process.GetProcessById(pid))
                {
                    return p.ProcessName;
                }
            }
            catch
            {
                return string.Empty;
            }
        }
    }

    internal sealed class MessageOnlyWindow : NativeWindow, IDisposable
    {
        public event Action<int> HotKeyPressed;
        public event Action TaskbarRecreated;

        private readonly uint _taskbarCreatedMsg;

        public MessageOnlyWindow()
        {
            _taskbarCreatedMsg = NativeMethods.RegisterWindowMessage("TaskbarCreated");
            var cp = new CreateParams
            {
                Caption = "CleanDesk_MessageWindow",
                X = 0,
                Y = 0,
                Width = 0,
                Height = 0,
                Style = 0
            };
            CreateHandle(cp);
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == NativeMethods.WM_HOTKEY)
            {
                var handler = HotKeyPressed;
                if (handler != null) handler(m.WParam.ToInt32());
                return;
            }
            if (_taskbarCreatedMsg != 0 && m.Msg == (int)_taskbarCreatedMsg)
            {
                var handler = TaskbarRecreated;
                if (handler != null) handler();
            }
            base.WndProc(ref m);
        }

        public void Dispose()
        {
            if (Handle != IntPtr.Zero)
            {
                DestroyHandle();
            }
        }
    }

    internal sealed class CleanDeskAppContext : ApplicationContext
    {
        private const int HOTKEY_TOGGLE_ICONS = 1;
        private const int HOTKEY_TOGGLE_PURE = 2;

        private readonly AppSettings _settings;
        private readonly DesktopController _desktop = new DesktopController();
        private readonly MessageOnlyWindow _msgWin = new MessageOnlyWindow();
        private readonly NotifyIcon _trayIcon;
        private readonly Icon _appIcon;
        private readonly System.Windows.Forms.Timer _tickTimer;

        private IntPtr _mouseHook = IntPtr.Zero;
        private IntPtr _keyboardHook = IntPtr.Zero;
        private IntPtr _winEventForeground = IntPtr.Zero;
        private IntPtr _winEventMinEnd = IntPtr.Zero;

        private NativeMethods.LowLevelProc _mouseProc;
        private NativeMethods.LowLevelProc _keyboardProc;
        private NativeMethods.WinEventDelegate _winEventProc;

        private DateTime _lastIconActivity = DateTime.UtcNow;
        private DateTime _lastIconsShownAt = DateTime.MinValue;
        private DateTime _pureDesktopSince = DateTime.MinValue;
        private DateTime _lastTaskbarActivity = DateTime.UtcNow;
        private NativeMethods.POINT _lastCursorPos;

        private long _lastEmptyDownTick = 0;
        private NativeMethods.POINT _lastEmptyDownPt;
        private bool _firstClickWasEmpty = false;

        private bool _paused = false;
        private bool _trayMenuOpen = false;
        private bool _manualPureTaskbarHidden = false;
        private bool _taskbarHiddenByUs = false;
        private bool _iconsHiddenByUs = false;
        private bool _lastWasPureDesktop = false;
        private bool _disposed = false;

        private ToolStripMenuItem _statusItem;
        private ToolStripMenuItem _pauseItem;
        private ToolStripMenuItem _iconAutoHideItem;
        private ToolStripMenuItem _taskbarAutoHideItem;
        private ToolStripMenuItem _doubleClickItem;
        private ToolStripMenuItem _singleClickItem;
        private ToolStripMenuItem _middleClickItem;
        private ToolStripMenuItem _startupItem;
        private readonly Dictionary<int, ToolStripMenuItem> _delayItems = new Dictionary<int, ToolStripMenuItem>();

        private readonly SynchronizationContext _uiCtx;

        public CleanDeskAppContext()
        {
            _uiCtx = SynchronizationContext.Current ?? new WindowsFormsSynchronizationContext();
            _settings = AppSettings.Load();
            _appIcon = CreateTrayIcon();

            _trayIcon = new NotifyIcon
            {
                Icon = _appIcon,
                Text = "CleanDesk - 桌面图标 & 纯桌面任务栏智能隐藏",
                Visible = true,
                ContextMenuStrip = BuildContextMenu()
            };
            _trayIcon.MouseClick += OnTrayMouseClick;

            _msgWin.HotKeyPressed += OnHotKeyPressed;
            _msgWin.TaskbarRecreated += OnTaskbarRecreated;
            RegisterHotKeys();

            InstallHooks();

            SystemEvents.SessionEnding += OnSessionEnding;
            Application.ApplicationExit += OnApplicationExit;
            AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;

            NativeMethods.GetCursorPos(out _lastCursorPos);

            _tickTimer = new System.Windows.Forms.Timer { Interval = 120 };
            _tickTimer.Tick += OnTick;
            _tickTimer.Start();

            // Initialize cleanly: ensure taskbar is visible when apps are open
            EvaluateNow();
        }

        private ContextMenuStrip BuildContextMenu()
        {
            var menu = new ContextMenuStrip();

            _statusItem = new ToolStripMenuItem("状态：初始化中...") { Enabled = false };
            menu.Items.Add(_statusItem);
            menu.Items.Add(new ToolStripSeparator());

            var showAllItem = new ToolStripMenuItem("立即显示图标与任务栏", null, (s, e) => ShowEverythingNow());
            var pureModeItem = new ToolStripMenuItem("立即进入纯壁纸模式 (Ctrl+Alt+T)", null, (s, e) => TogglePureWallpaperMode());
            var toggleIconsItem = new ToolStripMenuItem("切换桌面图标显隐 (Ctrl+Alt+D)", null, (s, e) => ToggleIconsManual());
            menu.Items.Add(showAllItem);
            menu.Items.Add(pureModeItem);
            menu.Items.Add(toggleIconsItem);

            menu.Items.Add(new ToolStripSeparator());

            _iconAutoHideItem = new ToolStripMenuItem("桌面图标无操作自动隐藏", null, (s, e) =>
            {
                _settings.EnableIconAutoHide = !_settings.EnableIconAutoHide;
                _settings.Save();
                if (!_settings.EnableIconAutoHide && _iconsHiddenByUs) RestoreIcons();
                SyncMenuChecks();
            });

            _taskbarAutoHideItem = new ToolStripMenuItem("仅纯桌面时自动隐藏任务栏", null, (s, e) =>
            {
                _settings.EnableDesktopTaskbarAutoHide = !_settings.EnableDesktopTaskbarAutoHide;
                _settings.Save();
                if (!_settings.EnableDesktopTaskbarAutoHide && _taskbarHiddenByUs) RestoreTaskbar();
                SyncMenuChecks();
            });

            _doubleClickItem = new ToolStripMenuItem("双击桌面空白处切换图标", null, (s, e) =>
            {
                _settings.EnableDoubleClickToggle = !_settings.EnableDoubleClickToggle;
                _settings.Save();
                SyncMenuChecks();
            });

            _singleClickItem = new ToolStripMenuItem("单击桌面空白处呼出图标", null, (s, e) =>
            {
                _settings.EnableSingleClickReveal = !_settings.EnableSingleClickReveal;
                _settings.Save();
                SyncMenuChecks();
            });

            _middleClickItem = new ToolStripMenuItem("鼠标中键点击桌面切换图标", null, (s, e) =>
            {
                _settings.EnableMiddleClickToggle = !_settings.EnableMiddleClickToggle;
                _settings.Save();
                SyncMenuChecks();
            });

            menu.Items.Add(_iconAutoHideItem);
            menu.Items.Add(_taskbarAutoHideItem);
            menu.Items.Add(_doubleClickItem);
            menu.Items.Add(_singleClickItem);
            menu.Items.Add(_middleClickItem);

            var delayMenu = new ToolStripMenuItem("自动隐藏倒计时");
            int[] presets = { 3, 5, 8, 15, 30, 0 };
            foreach (int sec in presets)
            {
                int captured = sec;
                string label = sec == 0 ? "关闭倒计时（仅手动切换）" : (sec + " 秒" + (sec == 5 ? "（推荐）" : ""));
                var item = new ToolStripMenuItem(label, null, (s, e) =>
                {
                    _settings.AutoHideDelaySeconds = captured;
                    _settings.Save();
                    _lastIconActivity = DateTime.UtcNow;
                    _lastTaskbarActivity = DateTime.UtcNow;
                    SyncMenuChecks();
                });
                _delayItems[sec] = item;
                delayMenu.DropDownItems.Add(item);
            }
            menu.Items.Add(delayMenu);

            menu.Items.Add(new ToolStripSeparator());

            _pauseItem = new ToolStripMenuItem("暂停接管（临时全部恢复显示）", null, (s, e) =>
            {
                _paused = !_paused;
                if (_paused)
                {
                    ShowEverythingNow();
                }
                else
                {
                    _lastIconActivity = DateTime.UtcNow;
                    _lastTaskbarActivity = DateTime.UtcNow;
                    _pureDesktopSince = DateTime.MinValue;
                }
                SyncMenuChecks();
            });
            menu.Items.Add(_pauseItem);

            _startupItem = new ToolStripMenuItem("随 Windows 开机自启", null, (s, e) =>
            {
                StartupManager.SetEnabled(!StartupManager.IsEnabled());
                SyncMenuChecks();
            });
            menu.Items.Add(_startupItem);

            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(new ToolStripMenuItem("退出（自动恢复图标与任务栏）", null, (s, e) => ExitCleanly()));

            menu.Opening += (s, e) =>
            {
                _trayMenuOpen = true;
                SyncMenuChecks();
            };
            menu.Closed += (s, e) =>
            {
                _trayMenuOpen = false;
                _lastTaskbarActivity = DateTime.UtcNow;
                _lastIconActivity = DateTime.UtcNow;
            };
            SyncMenuChecks();
            return menu;
        }

        private void SyncMenuChecks()
        {
            _iconAutoHideItem.Checked = _settings.EnableIconAutoHide;
            _taskbarAutoHideItem.Checked = _settings.EnableDesktopTaskbarAutoHide;
            _doubleClickItem.Checked = _settings.EnableDoubleClickToggle;
            _singleClickItem.Checked = _settings.EnableSingleClickReveal;
            _middleClickItem.Checked = _settings.EnableMiddleClickToggle;
            _pauseItem.Checked = _paused;
            _startupItem.Checked = StartupManager.IsEnabled();

            foreach (var kv in _delayItems)
            {
                kv.Value.Checked = (kv.Key == _settings.AutoHideDelaySeconds);
            }

            string stateText = _paused
                ? "状态：已暂停接管"
                : (_lastWasPureDesktop ? "状态：纯桌面（壁纸欣赏中）" : "状态：软件使用中（任务栏常驻）");
            _statusItem.Text = stateText;
        }

        private void RegisterHotKeys()
        {
            // Ctrl + Alt + D -> Toggle Desktop Icons
            NativeMethods.RegisterHotKey(_msgWin.Handle, HOTKEY_TOGGLE_ICONS,
                NativeMethods.MOD_CONTROL | NativeMethods.MOD_ALT | NativeMethods.MOD_NOREPEAT, (uint)Keys.D);

            // Ctrl + Alt + T -> Toggle Pure Wallpaper Mode (icons + taskbar)
            NativeMethods.RegisterHotKey(_msgWin.Handle, HOTKEY_TOGGLE_PURE,
                NativeMethods.MOD_CONTROL | NativeMethods.MOD_ALT | NativeMethods.MOD_NOREPEAT, (uint)Keys.T);
        }

        private void InstallHooks()
        {
            IntPtr hMod = NativeMethods.GetModuleHandle(null);

            _mouseProc = MouseHookCallback;
            _mouseHook = NativeMethods.SetWindowsHookEx(NativeMethods.WH_MOUSE_LL, _mouseProc, hMod, 0);

            _keyboardProc = KeyboardHookCallback;
            _keyboardHook = NativeMethods.SetWindowsHookEx(NativeMethods.WH_KEYBOARD_LL, _keyboardProc, hMod, 0);

            _winEventProc = WinEventCallback;
            _winEventForeground = NativeMethods.SetWinEventHook(
                NativeMethods.EVENT_SYSTEM_FOREGROUND, NativeMethods.EVENT_SYSTEM_FOREGROUND,
                IntPtr.Zero, _winEventProc, 0, 0,
                NativeMethods.WINEVENT_OUTOFCONTEXT | NativeMethods.WINEVENT_SKIPOWNPROCESS);

            _winEventMinEnd = NativeMethods.SetWinEventHook(
                NativeMethods.EVENT_SYSTEM_MINIMIZESTART, NativeMethods.EVENT_SYSTEM_MINIMIZEEND,
                IntPtr.Zero, _winEventProc, 0, 0,
                NativeMethods.WINEVENT_OUTOFCONTEXT | NativeMethods.WINEVENT_SKIPOWNPROCESS);
        }

        private IntPtr MouseHookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0 && !_paused)
            {
                int msg = wParam.ToInt32();
                if (msg == NativeMethods.WM_LBUTTONDOWN || msg == NativeMethods.WM_MBUTTONDOWN || msg == NativeMethods.WM_RBUTTONDOWN)
                {
                    var data = (NativeMethods.MSLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(NativeMethods.MSLLHOOKSTRUCT));
                    var pt = data.pt;
                    long tick = Environment.TickCount;

                    // Dispatch to UI thread immediately so low-level hook never stalls input
                    _uiCtx.Post(_ => HandleMouseDownOnUiThread(msg, pt, tick), null);
                }
            }
            return NativeMethods.CallNextHookEx(_mouseHook, nCode, wParam, lParam);
        }

        private IntPtr KeyboardHookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0 && !_paused)
            {
                int msg = wParam.ToInt32();
                if (msg == NativeMethods.WM_KEYDOWN || msg == NativeMethods.WM_SYSKEYDOWN)
                {
                    var data = (NativeMethods.KBDLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(NativeMethods.KBDLLHOOKSTRUCT));
                    if (data.vkCode == NativeMethods.VK_LWIN || data.vkCode == NativeMethods.VK_RWIN)
                    {
                        _uiCtx.Post(_ =>
                        {
                            if (_taskbarHiddenByUs || _manualPureTaskbarHidden)
                            {
                                _manualPureTaskbarHidden = false;
                                RestoreTaskbar();
                                _lastTaskbarActivity = DateTime.UtcNow;
                            }
                        }, null);
                    }
                }
            }
            return NativeMethods.CallNextHookEx(_keyboardHook, nCode, wParam, lParam);
        }

        private void WinEventCallback(IntPtr hWinEventHook, uint eventType, IntPtr hwnd, int idObject, int idChild, uint dwEventThread, uint dwmsEventTime)
        {
            if (!_paused)
            {
                _uiCtx.Post(_ => EvaluateNow(), null);
            }
        }

        private void HandleMouseDownOnUiThread(int msg, NativeMethods.POINT pt, long tick)
        {
            if (_disposed || _paused) return;

            bool onDesktop = _desktop.IsPointOnDesktopSurface(pt);
            if (!onDesktop) return;

            // Right-click on desktop keeps icons alive if already visible
            if (msg == NativeMethods.WM_RBUTTONDOWN)
            {
                _lastIconActivity = DateTime.UtcNow;
                return;
            }

            // Middle-click toggle
            if (msg == NativeMethods.WM_MBUTTONDOWN)
            {
                if (_settings.EnableMiddleClickToggle)
                {
                    ToggleIconsManual();
                }
                return;
            }

            // Left-click handling
            if (msg == NativeMethods.WM_LBUTTONDOWN)
            {
                if (NativeMethods.IsKeyDown(NativeMethods.VK_CONTROL) ||
                    NativeMethods.IsKeyDown(NativeMethods.VK_SHIFT) ||
                    NativeMethods.IsKeyDown(NativeMethods.VK_MENU))
                {
                    _lastIconActivity = DateTime.UtcNow;
                    return;
                }

                bool iconsVisible = _desktop.AreIconsVisible();
                bool isEmptySpace = _desktop.IsPointOnEmptyDesktopSpace(pt);

                if (iconsVisible)
                {
                    _lastIconActivity = DateTime.UtcNow;
                }

                // Double-click detection on empty desktop space
                if (_settings.EnableDoubleClickToggle && isEmptySpace)
                {
                    uint dblTime = NativeMethods.GetDoubleClickTime();
                    if (dblTime < 200 || dblTime > 1000) dblTime = 500;
                    int dblW = Math.Max(8, NativeMethods.GetSystemMetrics(36)); // SM_CXDOUBLECLK
                    int dblH = Math.Max(8, NativeMethods.GetSystemMetrics(37)); // SM_CYDOUBLECLK

                    long elapsed = unchecked((uint)(tick - _lastEmptyDownTick));
                    bool inBox = Math.Abs(pt.X - _lastEmptyDownPt.X) <= dblW &&
                                 Math.Abs(pt.Y - _lastEmptyDownPt.Y) <= dblH;

                    if (_firstClickWasEmpty && elapsed > 20 && elapsed <= dblTime && inBox)
                    {
                        _firstClickWasEmpty = false;
                        _lastEmptyDownTick = 0;

                        // If single-click reveal JUST showed the icons < 600ms ago, don't immediately re-hide them
                        bool justRevealed = iconsVisible && (DateTime.UtcNow - _lastIconsShownAt).TotalMilliseconds < 600;
                        if (!justRevealed)
                        {
                            // Delay slightly (35ms) when hiding so Explorer finishes processing empty click and we can confirm no icon got selected
                            if (iconsVisible)
                            {
                                var checkTimer = new System.Windows.Forms.Timer { Interval = 35 };
                                checkTimer.Tick += (s, e) =>
                                {
                                    checkTimer.Stop();
                                    checkTimer.Dispose();
                                    if (!_desktop.HasAnyIconSelected() && !_desktop.IsDesktopRenamingActive())
                                    {
                                        HideIcons();
                                    }
                                };
                                checkTimer.Start();
                            }
                            else
                            {
                                RestoreIcons();
                            }
                        }
                        return;
                    }

                    _firstClickWasEmpty = true;
                    _lastEmptyDownTick = tick;
                    _lastEmptyDownPt = pt;
                }
                else
                {
                    _firstClickWasEmpty = false;
                    _lastEmptyDownTick = 0;
                }

                // Optional single-click reveal when icons are hidden
                if (!iconsVisible && _settings.EnableSingleClickReveal && isEmptySpace)
                {
                    _firstClickWasEmpty = false;
                    _lastEmptyDownTick = 0;
                    RestoreIcons();
                }
            }
        }

        private void OnHotKeyPressed(int id)
        {
            if (_paused)
            {
                _paused = false;
                SyncMenuChecks();
            }

            if (id == HOTKEY_TOGGLE_ICONS)
            {
                ToggleIconsManual();
            }
            else if (id == HOTKEY_TOGGLE_PURE)
            {
                TogglePureWallpaperMode();
            }
        }

        private void OnTaskbarRecreated()
        {
            _desktop.InvalidateHandles();
            _taskbarHiddenByUs = false;
            _iconsHiddenByUs = false;
            _lastIconActivity = DateTime.UtcNow;
            _lastTaskbarActivity = DateTime.UtcNow;
        }

        private void OnTrayMouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                TogglePureWallpaperMode();
            }
        }

        private void ToggleIconsManual()
        {
            if (_desktop.AreIconsVisible())
            {
                HideIcons();
            }
            else
            {
                RestoreIcons();
            }
        }

        private void TogglePureWallpaperMode()
        {
            string dummy;
            bool hasApp = _desktop.HasVisibleAppWindow(out dummy);
            bool anyVisible = _desktop.AreIconsVisible() || (!hasApp && _desktop.IsTaskbarVisible());

            if (anyVisible)
            {
                HideIcons();
                if (!hasApp)
                {
                    _manualPureTaskbarHidden = true;
                    HideTaskbar();
                }
            }
            else
            {
                ShowEverythingNow();
            }
        }

        private void ShowEverythingNow()
        {
            _manualPureTaskbarHidden = false;
            RestoreIcons();
            RestoreTaskbar();
            _lastIconActivity = DateTime.UtcNow;
            _lastTaskbarActivity = DateTime.UtcNow;
            _pureDesktopSince = DateTime.UtcNow;
        }

        private void HideIcons()
        {
            _desktop.SetIconsVisible(false);
            _iconsHiddenByUs = true;
        }

        private void RestoreIcons()
        {
            _desktop.SetIconsVisible(true);
            _iconsHiddenByUs = false;
            _lastIconsShownAt = DateTime.UtcNow;
            _lastIconActivity = DateTime.UtcNow;
        }

        private void HideTaskbar()
        {
            _desktop.SetTaskbarVisible(false);
            _taskbarHiddenByUs = true;
        }

        private void RestoreTaskbar()
        {
            _desktop.SetTaskbarVisible(true);
            _taskbarHiddenByUs = false;
            _lastTaskbarActivity = DateTime.UtcNow;
        }

        private void OnTick(object sender, EventArgs e)
        {
            if (_disposed || _paused) return;
            EvaluateNow();
        }

        private void EvaluateNow()
        {
            if (_disposed || _paused) return;

            DateTime now = DateTime.UtcNow;
            int delaySec = _settings.AutoHideDelaySeconds;

            NativeMethods.POINT curPt;
            bool gotCursor = NativeMethods.GetCursorPos(out curPt);
            bool cursorMoved = gotCursor && (Math.Abs(curPt.X - _lastCursorPos.X) > 2 || Math.Abs(curPt.Y - _lastCursorPos.Y) > 2);
            if (gotCursor) _lastCursorPos = curPt;

            // --- 1. Desktop Icons Auto-Hide ---
            if (_settings.EnableIconAutoHide && delaySec > 0 && _desktop.AreIconsVisible())
            {
                bool busyOnIcons =
                    _trayMenuOpen ||
                    _desktop.IsDesktopRenamingActive() ||
                    _desktop.IsPopupMenuOpen() ||
                    (NativeMethods.IsKeyDown(NativeMethods.VK_LBUTTON) && gotCursor && _desktop.IsPointOnDesktopSurface(curPt));

                if (busyOnIcons || (cursorMoved && gotCursor && _desktop.IsPointOnDesktopSurface(curPt)))
                {
                    _lastIconActivity = now;
                }
                else if ((now - _lastIconActivity).TotalSeconds >= delaySec)
                {
                    HideIcons();
                }
            }

            // --- 2. Desktop-Only Taskbar Auto-Hide ---
            string sampleApp;
            bool hasApp = _desktop.HasVisibleAppWindow(out sampleApp);
            bool pureDesktop = !hasApp;
            _lastWasPureDesktop = pureDesktop;

            if (!_settings.EnableDesktopTaskbarAutoHide && !_manualPureTaskbarHidden)
            {
                if (_taskbarHiddenByUs) RestoreTaskbar();
                return;
            }

            if (hasApp)
            {
                // User is using an app -> taskbar MUST stay visible!
                _pureDesktopSince = DateTime.MinValue;
                _manualPureTaskbarHidden = false;
                if (_taskbarHiddenByUs || !_desktop.IsTaskbarVisible())
                {
                    RestoreTaskbar();
                }
                return;
            }

            // Pure desktop mode (no visible app windows)
            if (_pureDesktopSince == DateTime.MinValue)
            {
                _pureDesktopSince = now;
                _lastTaskbarActivity = now;
            }

            bool taskbarVisible = _desktop.IsTaskbarVisible();
            bool cursorOnTaskbar = _desktop.IsCursorInTaskbarZone(taskbarVisible);
            bool taskbarUiBusy = _trayMenuOpen || _desktop.IsTaskbarOrStartUiActive() || _desktop.IsPopupMenuOpen();

            if (!taskbarVisible)
            {
                // Wake taskbar immediately when cursor touches screen edge or Start/tray UI activates
                if (cursorOnTaskbar || taskbarUiBusy)
                {
                    _manualPureTaskbarHidden = false;
                    RestoreTaskbar();
                }
            }
            else
            {
                if (cursorOnTaskbar || taskbarUiBusy)
                {
                    _lastTaskbarActivity = now;
                }
                else if (_settings.EnableDesktopTaskbarAutoHide && delaySec > 0)
                {
                    DateTime refTime = _lastTaskbarActivity > _pureDesktopSince ? _lastTaskbarActivity : _pureDesktopSince;
                    if ((now - refTime).TotalSeconds >= delaySec)
                    {
                        HideTaskbar();
                    }
                }
            }
        }

        private void OnSessionEnding(object sender, SessionEndingEventArgs e)
        {
            RestoreAllSafety();
        }

        private void OnApplicationExit(object sender, EventArgs e)
        {
            RestoreAllSafety();
        }

        private void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            RestoreAllSafety();
        }

        private void RestoreAllSafety()
        {
            try { _desktop.SetTaskbarVisible(true); } catch { }
            try { _desktop.SetIconsVisible(true); } catch { }
        }

        private void ExitCleanly()
        {
            DisposeResources();
            Application.Exit();
        }

        private void DisposeResources()
        {
            if (_disposed) return;
            _disposed = true;

            try { _tickTimer.Stop(); _tickTimer.Dispose(); } catch { }
            try { SystemEvents.SessionEnding -= OnSessionEnding; } catch { }
            try { Application.ApplicationExit -= OnApplicationExit; } catch { }

            if (_mouseHook != IntPtr.Zero) { NativeMethods.UnhookWindowsHookEx(_mouseHook); _mouseHook = IntPtr.Zero; }
            if (_keyboardHook != IntPtr.Zero) { NativeMethods.UnhookWindowsHookEx(_keyboardHook); _keyboardHook = IntPtr.Zero; }
            if (_winEventForeground != IntPtr.Zero) { NativeMethods.UnhookWinEvent(_winEventForeground); _winEventForeground = IntPtr.Zero; }
            if (_winEventMinEnd != IntPtr.Zero) { NativeMethods.UnhookWinEvent(_winEventMinEnd); _winEventMinEnd = IntPtr.Zero; }

            try
            {
                NativeMethods.UnregisterHotKey(_msgWin.Handle, HOTKEY_TOGGLE_ICONS);
                NativeMethods.UnregisterHotKey(_msgWin.Handle, HOTKEY_TOGGLE_PURE);
            }
            catch { }

            RestoreAllSafety();

            try { _trayIcon.Visible = false; _trayIcon.Dispose(); } catch { }
            try { _appIcon.Dispose(); } catch { }
            try { _msgWin.Dispose(); } catch { }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) DisposeResources();
            base.Dispose(disposing);
        }

        private static Icon CreateTrayIcon()
        {
            using (var bmp = new Bitmap(32, 32))
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                // Minimalist rounded desktop screen frame with soft sky-indigo wallpaper gradient
                using (var bgBrush = new LinearGradientBrush(new Rectangle(2, 4, 28, 20),
                    Color.FromArgb(255, 86, 171, 255), Color.FromArgb(255, 118, 92, 245), 45f))
                using (var borderPen = new Pen(Color.FromArgb(245, 245, 255), 2.2f))
                {
                    FillRoundedRect(g, bgBrush, new RectangleF(3, 5, 26, 18), 4f);
                    DrawRoundedRect(g, borderPen, new RectangleF(3, 5, 26, 18), 4f);
                }

                // Minimal mountain/sun silhouette inside wallpaper
                using (var sunBrush = new SolidBrush(Color.FromArgb(230, 255, 245, 190)))
                {
                    g.FillEllipse(sunBrush, 20, 8, 5, 5);
                }
                using (var hillBrush = new SolidBrush(Color.FromArgb(190, 35, 30, 80)))
                {
                    g.FillPolygon(hillBrush, new[] { new PointF(4, 22), new PointF(12, 13), new PointF(20, 22) });
                    g.FillPolygon(hillBrush, new[] { new PointF(14, 22), new PointF(21, 15), new PointF(28, 22) });
                }

                // Monitor stand
                using (var standPen = new Pen(Color.FromArgb(245, 245, 255), 2.2f))
                {
                    standPen.StartCap = LineCap.Round;
                    standPen.EndCap = LineCap.Round;
                    g.DrawLine(standPen, 16, 23, 16, 27);
                    g.DrawLine(standPen, 10, 28, 22, 28);
                }

                IntPtr hIcon = bmp.GetHicon();
                try
                {
                    using (var temp = Icon.FromHandle(hIcon))
                    {
                        return (Icon)temp.Clone();
                    }
                }
                finally
                {
                    NativeMethods.DestroyIcon(hIcon);
                }
            }
        }

        private static void FillRoundedRect(Graphics g, Brush brush, RectangleF rect, float radius)
        {
            using (var path = CreateRoundPath(rect, radius)) g.FillPath(brush, path);
        }

        private static void DrawRoundedRect(Graphics g, Pen pen, RectangleF rect, float radius)
        {
            using (var path = CreateRoundPath(rect, radius)) g.DrawPath(pen, path);
        }

        private static GraphicsPath CreateRoundPath(RectangleF r, float radius)
        {
            float d = radius * 2f;
            var path = new GraphicsPath();
            path.AddArc(r.Left, r.Top, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Top, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.Left, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    internal static class Program
    {
        [STAThread]
        private static int Main(string[] args)
        {
            // Enable Per-Monitor V2 DPI awareness before any Win32 coordinate calls
            try
            {
                if (!NativeMethods.SetProcessDpiAwarenessContext(NativeMethods.DPI_AWARENESS_CONTEXT_PER_MONITOR_AWARE_V2))
                {
                    NativeMethods.SetProcessDPIAware();
                }
            }
            catch
            {
                try { NativeMethods.SetProcessDPIAware(); } catch { }
            }

            // Diagnostic mode for automated smoke testing: CleanDesk.exe --probe
            if (args != null && args.Length > 0 && string.Equals(args[0], "--probe", StringComparison.OrdinalIgnoreCase))
            {
                var ctrl = new DesktopController();
                string sample;
                bool hasApp = ctrl.HasVisibleAppWindow(out sample);
                var trays = ctrl.GetAllTaskbars();
                var mons = ctrl.GetAllMonitorRects();
                NativeMethods.POINT pt;
                NativeMethods.GetCursorPos(out pt);
                var lines = new List<string>
                {
                    "DesktopHost=0x" + ctrl.DesktopHostHandle.ToInt64().ToString("X") + " [" + NativeMethods.GetWindowClass(ctrl.DesktopHostHandle) + "]",
                    "DefView=0x" + ctrl.DefViewHandle.ToInt64().ToString("X"),
                    "SysListView=0x" + ctrl.SysListViewHandle.ToInt64().ToString("X"),
                    "IconsVisible=" + ctrl.AreIconsVisible(),
                    "TaskbarCount=" + trays.Count + " TaskbarVisible=" + ctrl.IsTaskbarVisible(),
                    "Monitors=" + string.Join("; ", mons),
                    "HasVisibleApp=" + hasApp + " Sample=" + sample,
                    "Cursor=(" + pt.X + "," + pt.Y + ") OnDesktop=" + ctrl.IsPointOnDesktopSurface(pt) + " OnEmptyDesktop=" + ctrl.IsPointOnEmptyDesktopSpace(pt)
                };
                string output = string.Join(Environment.NewLine, lines);
                Console.WriteLine(output);
                if (args.Length > 1)
                {
                    File.WriteAllText(args[1], output, Encoding.UTF8);
                }
                return 0;
            }

            bool createdNew;
            using (var mutex = new Mutex(true, @"Local\CleanDesk_SingleInstance_Mutex", out createdNew))
            {
                if (!createdNew)
                {
                    return 0;
                }

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                Application.Run(new CleanDeskAppContext());
                return 0;
            }
        }
    }
}
