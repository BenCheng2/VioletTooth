# VioletTooth

[English](README.en.md)

极简 Windows 蓝牙小工具：管理配对、扫描设备，并按规则自动踢出闲置连接。

适合处理 Windows 自动连接体验较差的设备——例如 DualSense 手柄、部分杂牌耳机：关机或断连后仍残留在系统里，既清不掉，也没法重新连接。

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
