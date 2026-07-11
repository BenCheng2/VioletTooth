# VioletTooth

[English](README.en.md)

非常非常非常简单的蓝牙小工具，用于缓解Windows烂到透底的蓝牙适配设计。

支持管理配对，并按规则自动踢出闲置连接。适合自动连接体验较差的设备——例如 PS5 DualSense 手柄、部分杂牌耳机：关机或断连后仍残留在系统里，既清不掉，也没法重新连接。

使用 .NET 开发，内存占用约 52MB；在 5700X3D 上空闲时 CPU 占用约 0%。

## 截图

**主界面** — 查看已配对设备、扫描附近设备并管理连接

![主界面](docs/main-window.png)

**自动踢出设置** — 按全局或设备名称配置闲置 / 启动时踢出规则

![自动踢出设置](docs/auto-kick-settings.png)

## 功能

- 查看 / 添加 / 移除蓝牙配对
- 闲置超时或启动时自动踢出（可按设备名配置）
- 托盘驻留、开机自启
- 中 / 英界面

## 使用

1. 安装 [.NET 10 Desktop Runtime](https://dotnet.microsoft.com/download)
2. 下载 Release 中的压缩包，解压后运行 `VioletTooth.exe`

## 构建

```powershell
dotnet build
.\publish.ps1
```

输出在 `publish/` 目录。

## 要求

- Windows 10+
- .NET 10 Desktop Runtime
