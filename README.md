<div align="center">

<img src="assets/banner.png" alt="SnapVault Banner" width="100%">

# SnapVault

### Professional Screenshot & Screen Recorder for Windows

[![.NET](https://img.shields.io/badge/.NET_10-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)](https://learn.microsoft.com/dotnet/csharp/)
[![Windows](https://img.shields.io/badge/Windows-0078D6?style=for-the-badge&logo=windows&logoColor=white)](https://www.microsoft.com/windows)
[![FFmpeg](https://img.shields.io/badge/FFmpeg-007808?style=for-the-badge&logo=ffmpeg&logoColor=white)](https://ffmpeg.org/)
[![License](https://img.shields.io/badge/License-MIT-00C8FF?style=for-the-badge)](LICENSE)
[![GitHub](https://img.shields.io/badge/Developer-6x--u-181717?style=for-the-badge&logo=github&logoColor=white)](https://github.com/6x-u)

<br>

> A lightweight, feature-rich screen capture and recording tool that runs silently in the system tray. Built with C# and .NET 10.

<br>

[Download](#installation) · [Features](#features) · [Screenshots](#screenshots) · [Build](#building-from-source)

</div>

---

## Features

<table>
<tr>
<td width="50%">

### Screen Capture
- Full screen, region selection, or active window
- Dimmed overlay with live dimensions during selection
- Glowing corner indicators for selected area
- Instant preview with save / copy / upload options
- Auto-copy to clipboard

</td>
<td width="50%">

### Screen Recording
- High-quality recording powered by FFmpeg
- Hardware acceleration: NVENC, AMD AMF, Intel QSV
- Software codecs: x264, x265, VP9, and more
- Automatic hardware analysis and codec recommendation
- FFmpeg auto-download and PATH registration on first run

</td>
</tr>
<tr>
<td width="50%">

### Built-in Image Editor
- Freehand drawing
- Text annotations
- Crop, rotate, and resize
- Blur tool for sensitive content
- Brightness / contrast adjustments
- Filters: grayscale, sepia, invert, sharpen

</td>
<td width="50%">

### Direct Upload
- Upload to **Catbox.moe** (permanent direct link)
- Fallback to **Litterbox** and **ImgBB**
- Auto-copy link to clipboard
- Supports both images and video
- No account or registration required

</td>
</tr>
</table>

### Additional Features

| Feature | Description |
|---------|-------------|
| Anti-Reverse Engineering | Debugger detection, anti-decompiler, sandbox detection, hook detection |
| Runtime Monitor | Continuous background scan every 3 seconds against RE tools |
| Custom Hotkeys | Click the hotkey field and press your desired key combination |
| Gallery | Browse all screenshots and recordings in one place |
| Dark Theme | Professional dark UI with neon cyan accents |
| Arabic UI | Full RTL Arabic interface |
| System Tray | Runs silently in the background with no main window |

---

## Screenshots

<div align="center">

| System Tray Menu | Settings Panel |
|:---:|:---:|
| <img src="assets/tray_menu.png" width="400"> | <img src="assets/settings.png" width="400"> |

</div>

---

## Default Hotkeys

| Action | Shortcut |
|--------|----------|
| Full Screen Capture | `Ctrl + F2` |
| Region Selection | `Ctrl + F3` |
| Active Window | `Ctrl + F4` |
| Left-click tray icon | Quick full screen capture |

> All hotkeys are fully customizable from the Settings panel.

---

## Installation

### Option 1: Pre-built Release
1. Go to [**Releases**](https://github.com/6x-u/SnapVault/releases)
2. Download the latest `SnapVault.zip`
3. Extract and run `SnapVault.exe`
4. FFmpeg is downloaded automatically on first launch

### Option 2: Build from Source
```bash
git clone https://github.com/6x-u/SnapVault.git
cd SnapVault/SnapVault
dotnet restore
dotnet run -c Release
```

---

## Building from Source

### Requirements
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Windows 10 or later

### Build
```bash
dotnet build -c Release
```

### Publish as Single File
```bash
dotnet publish -c Release -r win-x64 --self-contained -p:PublishSingleFile=true
```

---

## Project Structure

```
SnapVault/
|-- Core/
|   |-- Enums/            Codecs, quality presets, aspect ratios
|   +-- Models/            AppSettings, RecorderProfile, HardwareProfile
|-- Services/
|   |-- ScreenshotService.cs          Screen capture logic
|   |-- ScreenRecorderService.cs      Recording via FFmpeg process
|   |-- FFmpegDownloaderService.cs    Auto-download + PATH registration
|   |-- ImageUploadService.cs         Catbox / Litterbox / ImgBB upload
|   |-- HotkeyService.cs             Global keyboard shortcuts (Win32)
|   |-- HardwareAnalyzerService.cs    CPU / GPU / RAM analysis
|   |-- SettingsService.cs            JSON settings persistence
|   +-- StartupService.cs             Windows startup registration
|-- UI/
|   |-- TrayApplicationContext.cs     System tray icon and menu
|   |-- SnapVaultTheme.cs             Dark color scheme
|   +-- Forms/
|       |-- AreaSelectionOverlayForm.cs
|       |-- CapturePreviewForm.cs
|       |-- RecorderControlForm.cs
|       |-- RecorderPreviewForm.cs
|       |-- ImageEditorForm.cs
|       |-- GalleryForm.cs
|       +-- SettingsForm.cs
|-- Helpers/
|   |-- AntiReverseEngineering.cs     Anti-RE protection system
|   |-- DpiHelper.cs                  High-DPI screen support
|   |-- IconHelper.cs                 Runtime icon generation
|   +-- PathHelper.cs                 Path utilities
+-- Program.cs                        Entry point + FFmpeg installer
```

---

## Dependencies

| Library | Version | Purpose |
|---------|---------|---------|
| [NAudio](https://github.com/naudio/NAudio) | 2.2.1 | Audio capture |
| [Newtonsoft.Json](https://www.newtonsoft.com/json) | 13.0.3 | Settings serialization |
| [System.Management](https://learn.microsoft.com/dotnet/api/system.management) | 9.0.3 | Hardware detection |
| [Xabe.FFmpeg](https://ffmpeg.xabe.net/) | 5.3.0+ | FFmpeg interop |

---

## Protection System

SnapVault includes a multi-layer anti-reverse-engineering system:

```
Anti-Debugger         Native (IsDebuggerPresent) + Managed (Debugger.IsAttached)
Anti-Tools            Detects dnSpy, IDA, x64dbg, Ghidra, CFF Explorer, and 40+ tools
Anti-Sandbox          Detects analysis environments and sandboxed execution
Anti-Hooks            Detects EasyHook, Detours, and other injection libraries
Assembly Validation   Verifies executable integrity at runtime
Runtime Monitor       Background scan every 3 seconds
No Debug Symbols      Debug symbols stripped in Release builds
```

---

## Developer

<div align="center">

| | |
|---|---|
| **Name** | MERO |
| **GitHub** | [@6x-u](https://github.com/6x-u) |
| **Telegram** | [@QP4RM](https://t.me/QP4RM) |
| **Project** | [SnapVault](https://github.com/6x-u/SnapVault) |

<br>

**Copyright (c) 2024-2026 MERO:TG@QP4RM — All Rights Reserved**

</div>

---

<div align="center">

### If you find this project useful, consider giving it a star.

<img src="https://img.shields.io/github/stars/6x-u/SnapVault?style=social" alt="Stars">

</div>
