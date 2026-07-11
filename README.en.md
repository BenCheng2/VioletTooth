# VioletTooth

[中文](README.md)

A ridiculously simple Bluetooth utility for Windows's godawful Bluetooth stack.

Manage pairings and auto-kick idle connections by rule. Built for devices with poor auto-connect behavior—like the PS5 DualSense or off-brand headphones that linger after power-off or disconnect, won't clear, and won't reconnect.

Built with .NET. ~52MB RAM; ~0% CPU idle on a 5700X3D.

## Screenshots

**Main window** — view paired devices, scan nearby devices, and manage connections

![Main window](docs/main-window.png)

**Auto-kick settings** — configure global or per-name idle / startup disconnect rules

![Auto-kick settings](docs/auto-kick-settings.png)

## Features

- View, add, and remove Bluetooth pairings
- Auto-disconnect on idle timeout or app startup (per-device name rules)
- System tray, launch at startup
- Chinese / English UI

## Usage

1. Install [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/download)
2. Download the zip from Releases, extract, and run `VioletTooth.exe`

## Build

```powershell
dotnet build
.\publish.ps1
```

Output goes to `publish/`.

## Requirements

- Windows 10+
- .NET 10 Desktop Runtime
