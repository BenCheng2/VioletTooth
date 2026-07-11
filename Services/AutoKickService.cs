using VioletTooth.Bluetooth;
using VioletTooth.Localization;

namespace VioletTooth.Services;

public sealed class AutoKickService : IDisposable
{
    private readonly BluetoothService _bluetooth = new();
    private readonly ConnectionHistoryStore _history;
    private readonly ConnectionMonitor _monitor;
    private readonly KickSettingsStore _settings;
    private readonly PeriodicTimer _timer;
    private readonly CancellationTokenSource _cts = new();
    private bool _disposed;
    private bool _bootPassDone;

    public event Action<string>? StatusChanged;
    public event Action? DevicesChanged;

    public AutoKickService(
        ConnectionHistoryStore history,
        ConnectionMonitor monitor,
        KickSettingsStore settings)
    {
        _history = history;
        _monitor = monitor;
        _settings = settings;
        _timer = new PeriodicTimer(TimeSpan.FromMinutes(5));
    }

    public void Start()
    {
        _ = Task.Run(RunAsync);
    }

    public async Task EvaluateNowAsync(bool includeBootRules)
    {
        try
        {
            var settings = _settings.GetSnapshot();
            var devices = await _bluetooth.GetPairedDevicesAsync();
            var kicked = new List<string>();

            foreach (var device in devices)
            {
                _monitor.ApplyHistory(device);
                var rule = ResolveRule(settings, device.Name);
                if (rule is null || !rule.Enabled)
                {
                    continue;
                }

                if (device.IsConnected)
                {
                    continue;
                }

                var shouldKick = false;
                var reason = "";

                if (includeBootRules && rule.KickOnNextBoot)
                {
                    shouldKick = true;
                    reason = Loc.T("KickOnStartupReason");
                }
                else if (rule.IdleMinutes is int idleMinutes && idleMinutes > 0)
                {
                    var last = device.LastConnectedAt
                        ?? _history.GetLastConnected(device.Address)
                        ?? _history.GetLastConnected(device.Id);

                    if (last is not null)
                    {
                        var age = DateTimeOffset.Now - last.Value;
                        if (age >= TimeSpan.FromMinutes(idleMinutes))
                        {
                            shouldKick = true;
                            reason = Loc.T("KickIdleReason", idleMinutes);
                        }
                    }
                }

                if (!shouldKick)
                {
                    continue;
                }

                var (ok, _) = await _bluetooth.UnpairAsync(device.Id);
                if (ok)
                {
                    kicked.Add($"{device.Name} ({reason})");
                }
            }

            if (kicked.Count > 0)
            {
                var sep = Loc.IsChinese ? "；" : "; ";
                StatusChanged?.Invoke(Loc.T("AutoKicked", string.Join(sep, kicked)));
                DevicesChanged?.Invoke();
            }
        }
        catch (Exception ex)
        {
            StatusChanged?.Invoke(Loc.T("AutoKickFailed", ex.Message));
        }
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        _cts.Cancel();
        _timer.Dispose();
        _cts.Dispose();
    }

    private async Task RunAsync()
    {
        try
        {
            await Task.Delay(TimeSpan.FromSeconds(8), _cts.Token);
        }
        catch (OperationCanceledException)
        {
            return;
        }

        if (!_bootPassDone)
        {
            _bootPassDone = true;
            await EvaluateNowAsync(includeBootRules: true);
        }

        while (!_cts.IsCancellationRequested)
        {
            try
            {
                if (!await _timer.WaitForNextTickAsync(_cts.Token))
                {
                    break;
                }

                await EvaluateNowAsync(includeBootRules: false);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }

    private static KickRule? ResolveRule(KickSettings settings, string deviceName)
    {
        var nameRule = settings.NameRules
            .Where(r => r.Enabled && !string.IsNullOrWhiteSpace(r.NameContains))
            .FirstOrDefault(r => deviceName.Contains(r.NameContains!, StringComparison.OrdinalIgnoreCase));

        if (nameRule is not null)
        {
            return nameRule;
        }

        return settings.Global.Enabled ? settings.Global : null;
    }
}
