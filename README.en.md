# VioletTooth

[中文](README.md)

A minimal Windows Bluetooth utility: manage pairings, scan devices, and auto-disconnect idle connections by rule.

Built for devices where Windows auto-connect falls short—like DualSense controllers or off-brand headphones that linger in the system after power-off or disconnect, won't clear, and won't reconnect.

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
