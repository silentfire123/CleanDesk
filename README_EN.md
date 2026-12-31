# CleanDesk

[English](README_EN.md) | [简体中文](README.md)

A tiny (~37 KB), zero-dependency Windows system tray utility designed for users who want an **unobstructed view of their desktop wallpaper or Wallpaper Engine live wallpapers**.

It solves two long-standing annoyances in one lightweight tool:
1. **Desktop icons cluttering your wallpaper**: Auto-hide desktop icons after inactivity, toggle instantly via empty-desktop clicks or global hotkeys, and never interfere with double-clicking shortcuts to launch apps.
2. **Awkward taskbar hiding while using apps**: Unlike tools that blindly hide the taskbar while maximized apps are open (leaving a weird wallpaper gap along the bottom edge), CleanDesk **keeps your taskbar visible whenever you are using apps** and **only auto-hides the taskbar when you return to a pure desktop**.

---

## Features

- **Desktop-Only Taskbar Auto-Hide (Zero Bottom Gap)**
  - Uses Win32 Z-order inspection (works seamlessly with **`Win + D`** Show Desktop as well as minimizing windows) plus DWM cloaked-window filtering to accurately distinguish a pure desktop from active application windows.
  - Hides the taskbar cleanly after inactivity on a pure desktop (without Windows' leftover 1–2px auto-hide line). Move your cursor to the screen edge, press the `Win` key, or switch back to any app window to restore it immediately with zero window reflow or flicker.
- **Wallpaper Engine Friendly**
  - Targets only `SysListView32` inside `SHELLDLL_DefView` and never touches `WorkerW`, `Progman`, or Wallpaper Engine's `WPEDesktopDX11Window` layer.
  - Using interactive live wallpapers? Uncheck single-click reveal in the tray menu and use double-click, middle-click, or hotkeys instead.
- **Smart Desktop Icon Control**
  - **Inactivity auto-hide**: Default 5 seconds (configurable: 3 / 5 / 8 / 15 / 30s or manual-only). Automatically stays visible while dragging, renaming an icon, or browsing a context menu.
  - **Double-click empty desktop to toggle**: Uses standard Windows Accessibility (`oleacc.dll`) zero-injection hit-testing plus selection checks so double-clicking an app shortcut never triggers a false hide.
- **Single-File, Native & Safe**
  - Built directly with Windows' built-in .NET Framework 4.x C# compiler (`csc.exe`) — no third-party runtimes required.
  - Per-Monitor V2 DPI aware and multi-monitor taskbar aware (`Shell_TrayWnd` + `Shell_SecondaryTrayWnd`).
  - Automatically restores both desktop icons and the taskbar on exit, sign-out, or shutdown.

---

## Getting Started

### Option 1: Download Prebuilt Binary (Recommended)

1. Download `CleanDesk.exe` from the latest [Releases](https://github.com/silentfire123/CleanDesk/releases).
2. Place it in a permanent folder (e.g. `D:\Tools\CleanDesk\`) and run it.
3. Right-click the tray icon to configure delay timers, mouse triggers, and "Start with Windows" (settings are saved to `CleanDesk.ini` alongside the executable).

> Note: If you previously hid icons manually via Windows' desktop context menu (*View → Show desktop icons*), re-enable it once so CleanDesk can control visibility.

### Option 2: Build Locally from Source

No Visual Studio or .NET SDK installation is needed — Windows 10/11 includes the required compiler out of the box:

```powershell
git clone https://github.com/silentfire123/CleanDesk.git
cd CleanDesk
.\build.ps1
```

---

## Shortcuts & Mouse Actions

| Action | Behavior |
| --- | --- |
| `Ctrl + Alt + D` | Toggle desktop icons |
| `Ctrl + Alt + T` | Toggle pure wallpaper mode (icons + taskbar on pure desktop) |
| **Single-click** empty desktop | Reveal hidden desktop icons (optional in tray menu) |
| **Double-click** empty desktop | Toggle desktop icons immediately (safe around shortcuts) |
| **Middle-click** desktop | Optional desktop icon toggle (great for interactive wallpapers) |
| Cursor to screen edge / `Win` key | Instantly reveal the taskbar while on a pure desktop |
| **Left-click** tray icon | Toggle pure wallpaper mode |
| **Right-click** tray icon | Open settings & live desktop/app detection status |

---

## Requirements & Diagnostics

- **OS**: Windows 10 / Windows 11 (64-bit, built-in .NET Framework 4.x)
- **Live Wallpapers**: Compatible with Wallpaper Engine (`WorkerW` layers) and native Windows wallpapers
- **Diagnostic Probe**: Run `CleanDesk.exe --probe` to inspect detected desktop handles, DPI-aware monitor bounds, and active window detection.

---

## License

Released under the [MIT License](LICENSE).
