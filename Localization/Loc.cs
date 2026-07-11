using System.Globalization;
using System.IO;
using System.Text.Json;

namespace VioletTooth.Localization;

public static class Loc
{
    public const string Zh = "zh";
    public const string En = "en";

    private static readonly object Gate = new();
    private static readonly string SettingsPath =
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "VioletTooth",
            "language.json");

    private static string _language = DetectDefault();

    public static event Action? LanguageChanged;

    public static string Language
    {
        get { lock (Gate) return _language; }
    }

    public static bool IsChinese => Language == Zh;

    public static void Initialize()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath)!);
        try
        {
            if (File.Exists(SettingsPath))
            {
                var json = File.ReadAllText(SettingsPath);
                var data = JsonSerializer.Deserialize<LanguageFile>(json);
                if (data?.Language is Zh or En)
                {
                    _language = data.Language;
                }
            }
        }
        catch
        {
            // Keep default.
        }
    }

    public static void SetLanguage(string language)
    {
        language = language == En ? En : Zh;
        lock (Gate)
        {
            if (_language == language)
            {
                return;
            }

            _language = language;
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath)!);
                File.WriteAllText(
                    SettingsPath,
                    JsonSerializer.Serialize(new LanguageFile { Language = _language }, new JsonSerializerOptions { WriteIndented = true }));
            }
            catch
            {
                // Ignore persistence errors.
            }
        }

        LanguageChanged?.Invoke();
    }

    public static string T(string key)
    {
        var table = IsChinese ? ZhTable : EnTable;
        if (table.TryGetValue(key, out var value))
        {
            return value;
        }

        if (ZhTable.TryGetValue(key, out var fallback))
        {
            return fallback;
        }

        return key;
    }

    public static string T(string key, params object[] args)
        => string.Format(CultureInfo.CurrentCulture, T(key), args);

    private static string DetectDefault()
    {
        var name = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
        return name.Equals("zh", StringComparison.OrdinalIgnoreCase) ? Zh : En;
    }

    private sealed class LanguageFile
    {
        public string Language { get; set; } = Zh;
    }

    private static readonly Dictionary<string, string> ZhTable = new()
    {
        ["AppName"] = "VioletTooth",
        ["AlreadyRunning"] = "VioletTooth 已在运行（请查看托盘图标）。",
        ["TrayStillRunning"] = "程序仍在托盘运行，可继续记录连接时间。",
        ["TrayOpen"] = "打开 VioletTooth",
        ["TrayExit"] = "退出",
        ["MainSubtitle"] = "可配置闲置超时或启动时自动踢出；关闭窗口会缩小到托盘",
        ["KickSettings"] = "自动踢出设置",
        ["RefreshPaired"] = "刷新已配对",
        ["ScanDevices"] = "扫描新设备",
        ["StopScan"] = "停止扫描",
        ["PairedDevices"] = "已配对设备",
        ["RemovePairing"] = "移除配对",
        ["NearbyDevices"] = "附近可配对设备",
        ["AddPairing"] = "添加配对",
        ["StartupCheckbox"] = "开机自动启动（启动后缩小到托盘）",
        ["Language"] = "语言",
        ["Ready"] = "就绪",
        ["ScanStopped"] = "扫描已停止",
        ["SelectNearbyFirst"] = "请先在右侧选择要配对的设备",
        ["PairingProgress"] = "正在配对 {0}…",
        ["SelectPairedFirst"] = "请先在左侧选择要移除的设备",
        ["ConfirmUnpairTitle"] = "确认移除",
        ["ConfirmUnpair"] = "确定移除「{0}」的蓝牙配对吗？",
        ["RemovingProgress"] = "正在移除 {0}…",
        ["SelectedDevice"] = "已选择：{0}（{1}）",
        ["StartupEnabled"] = "已开启开机自启动",
        ["StartupDisabled"] = "已关闭开机自启动",
        ["StartupFailed"] = "设置自启动失败：{0}",
        ["ReadingPaired"] = "正在读取已配对设备…",
        ["LoadedPaired"] = "已加载 {0} 个已配对设备",
        ["ReadFailed"] = "读取失败：{0}",
        ["KickRulesSaved"] = "自动踢出规则已保存，正在立即检查…",
        ["StatusConnected"] = "已连接",
        ["StatusPaired"] = "已配对",
        ["StatusPairable"] = "可配对",
        ["CurrentlyConnected"] = "当前已连接",
        ["NoConnectionRecord"] = "尚无连接记录",
        ["LastConnectedJustNow"] = "上次连接：刚刚（{0:HH:mm}）",
        ["LastConnectedAge"] = "上次连接：{0}前（{1:HH:mm}）",
        ["LastConnectedDate"] = "上次连接：{0:yyyy-MM-dd HH:mm}",
        ["Minutes"] = "{0} 分钟",
        ["Hours"] = "{0} 小时",
        ["Days"] = "{0} 天",
        ["UnitMinute"] = "分钟",
        ["UnitHour"] = "小时",
        ["UnitDay"] = "天",
        ["UnknownDevice"] = "(未知设备)",
        ["ClassicBluetooth"] = "经典蓝牙",
        ["CannotPair"] = "该设备当前无法配对",
        ["PairSuccess"] = "配对成功",
        ["AlreadyPaired"] = "设备已经配对",
        ["PairFailed"] = "配对失败：{0}",
        ["NotPaired"] = "设备未配对",
        ["UnpairSuccess"] = "已移除配对",
        ["AlreadyUnpaired"] = "设备已不在配对列表中",
        ["UnpairFailed"] = "移除失败：{0}",
        ["Scanning"] = "正在扫描附近蓝牙设备…",
        ["ScanCompleted"] = "扫描完成，仍可继续发现新设备",
        ["ScanStoppedStatus"] = "扫描已停止",
        ["KickOnStartupReason"] = "启动时自动踢出",
        ["KickIdleReason"] = "闲置超过 {0} 分钟",
        ["AutoKicked"] = "自动踢出：{0}",
        ["AutoKickFailed"] = "自动踢出检查失败：{0}",
        ["KickWindowTitle"] = "自动踢出设置",
        ["KickRulesTitle"] = "自动踢出规则",
        ["KickRulesHint"] = "名称规则优先于全局规则。当前已连接的设备不会被踢出。",
        ["GlobalRule"] = "全局规则",
        ["EnableGlobalKick"] = "启用全局自动踢出",
        ["IdleOver"] = "闲置超过",
        ["ThenKickHint"] = "后踢出（留空表示不按闲置踢出）",
        ["KickOnStartup"] = "程序启动时自动踢出（适合开机后清理）",
        ["NameRules"] = "名称匹配规则",
        ["AddNameRule"] = "添加名称规则",
        ["DeleteSelected"] = "删除选中",
        ["EnableRule"] = "启用这条规则",
        ["NameContains"] = "设备名称包含",
        ["IdleTimeout"] = "闲置超时",
        ["KickOnStartupShort"] = "程序启动时自动踢出",
        ["ApplySelectedRule"] = "应用到选中规则",
        ["NameMatchHint"] = "提示：名称匹配不区分大小写，例如填写 AirPods 可匹配所有名称含 AirPods 的设备。",
        ["Cancel"] = "取消",
        ["Save"] = "保存",
        ["NameRequired"] = "名称匹配不能为空。",
        ["DefaultNameKeyword"] = "设备名关键字",
        ["RuleEnabled"] = "启用",
        ["RuleDisabled"] = "停用",
        ["RuleGlobal"] = "全局",
        ["RuleNameContains"] = "名称含「{0}」",
        ["RuleIdleKick"] = "闲置超过 {0} 踢出",
        ["RuleBootKick"] = "下次启动踢出",
        ["RuleNoAction"] = "未设置动作",
    };

    private static readonly Dictionary<string, string> EnTable = new()
    {
        ["AppName"] = "VioletTooth",
        ["AlreadyRunning"] = "VioletTooth is already running (check the tray icon).",
        ["TrayStillRunning"] = "Still running in the tray and tracking connection times.",
        ["TrayOpen"] = "Open VioletTooth",
        ["TrayExit"] = "Exit",
        ["MainSubtitle"] = "Configure idle or startup auto-kick; closing minimizes to tray",
        ["KickSettings"] = "Auto-kick settings",
        ["RefreshPaired"] = "Refresh paired",
        ["ScanDevices"] = "Scan devices",
        ["StopScan"] = "Stop scan",
        ["PairedDevices"] = "Paired devices",
        ["RemovePairing"] = "Remove pairing",
        ["NearbyDevices"] = "Nearby devices",
        ["AddPairing"] = "Pair selected",
        ["StartupCheckbox"] = "Start with Windows (launch minimized to tray)",
        ["Language"] = "Language",
        ["Ready"] = "Ready",
        ["ScanStopped"] = "Scan stopped",
        ["SelectNearbyFirst"] = "Select a nearby device on the right first",
        ["PairingProgress"] = "Pairing {0}…",
        ["SelectPairedFirst"] = "Select a paired device on the left first",
        ["ConfirmUnpairTitle"] = "Confirm removal",
        ["ConfirmUnpair"] = "Remove Bluetooth pairing for \"{0}\"?",
        ["RemovingProgress"] = "Removing {0}…",
        ["SelectedDevice"] = "Selected: {0} ({1})",
        ["StartupEnabled"] = "Startup launch enabled",
        ["StartupDisabled"] = "Startup launch disabled",
        ["StartupFailed"] = "Failed to set startup: {0}",
        ["ReadingPaired"] = "Reading paired devices…",
        ["LoadedPaired"] = "Loaded {0} paired device(s)",
        ["ReadFailed"] = "Failed to read devices: {0}",
        ["KickRulesSaved"] = "Auto-kick rules saved. Checking now…",
        ["StatusConnected"] = "Connected",
        ["StatusPaired"] = "Paired",
        ["StatusPairable"] = "Available",
        ["CurrentlyConnected"] = "Currently connected",
        ["NoConnectionRecord"] = "No connection record yet",
        ["LastConnectedJustNow"] = "Last connected: just now ({0:HH:mm})",
        ["LastConnectedAge"] = "Last connected: {0} ago ({1:HH:mm})",
        ["LastConnectedDate"] = "Last connected: {0:yyyy-MM-dd HH:mm}",
        ["Minutes"] = "{0} min",
        ["Hours"] = "{0} hr",
        ["Days"] = "{0} day(s)",
        ["UnitMinute"] = "Minutes",
        ["UnitHour"] = "Hours",
        ["UnitDay"] = "Days",
        ["UnknownDevice"] = "(Unknown device)",
        ["ClassicBluetooth"] = "Classic Bluetooth",
        ["CannotPair"] = "This device cannot be paired right now",
        ["PairSuccess"] = "Paired successfully",
        ["AlreadyPaired"] = "Device is already paired",
        ["PairFailed"] = "Pairing failed: {0}",
        ["NotPaired"] = "Device is not paired",
        ["UnpairSuccess"] = "Pairing removed",
        ["AlreadyUnpaired"] = "Device is already unpaired",
        ["UnpairFailed"] = "Failed to remove pairing: {0}",
        ["Scanning"] = "Scanning for nearby Bluetooth devices…",
        ["ScanCompleted"] = "Scan finished; new devices may still appear",
        ["ScanStoppedStatus"] = "Scan stopped",
        ["KickOnStartupReason"] = "auto-kick on startup",
        ["KickIdleReason"] = "idle longer than {0} minutes",
        ["AutoKicked"] = "Auto-kicked: {0}",
        ["AutoKickFailed"] = "Auto-kick check failed: {0}",
        ["KickWindowTitle"] = "Auto-kick settings",
        ["KickRulesTitle"] = "Auto-kick rules",
        ["KickRulesHint"] = "Name rules override the global rule. Currently connected devices are never kicked.",
        ["GlobalRule"] = "Global rule",
        ["EnableGlobalKick"] = "Enable global auto-kick",
        ["IdleOver"] = "Idle longer than",
        ["ThenKickHint"] = "then kick (leave empty to disable idle kick)",
        ["KickOnStartup"] = "Kick on app startup (useful after boot)",
        ["NameRules"] = "Name match rules",
        ["AddNameRule"] = "Add name rule",
        ["DeleteSelected"] = "Delete selected",
        ["EnableRule"] = "Enable this rule",
        ["NameContains"] = "Device name contains",
        ["IdleTimeout"] = "Idle timeout",
        ["KickOnStartupShort"] = "Kick on app startup",
        ["ApplySelectedRule"] = "Apply to selected rule",
        ["NameMatchHint"] = "Tip: matching is case-insensitive. Example: AirPods matches any name containing AirPods.",
        ["Cancel"] = "Cancel",
        ["Save"] = "Save",
        ["NameRequired"] = "Name match text cannot be empty.",
        ["DefaultNameKeyword"] = "device name keyword",
        ["RuleEnabled"] = "On",
        ["RuleDisabled"] = "Off",
        ["RuleGlobal"] = "Global",
        ["RuleNameContains"] = "name contains \"{0}\"",
        ["RuleIdleKick"] = "kick after idle {0}",
        ["RuleBootKick"] = "kick on next startup",
        ["RuleNoAction"] = "no action set",
    };
}
