using VioletTooth.Bluetooth;
using Windows.Devices.Bluetooth;
using Windows.Devices.Enumeration;

namespace VioletTooth.Services;

public sealed class ConnectionMonitor : IDisposable
{
    private readonly ConnectionHistoryStore _history;
    private readonly Dictionary<string, BluetoothDevice> _watched = new();
    private readonly object _gate = new();
    private DeviceWatcher? _watcher;
    private bool _disposed;

    public event Action? HistoryChanged;

    public ConnectionMonitor(ConnectionHistoryStore history)
    {
        _history = history;
    }

    public void Start()
    {
        if (_watcher is not null)
        {
            return;
        }

        var selector = BluetoothDevice.GetDeviceSelectorFromPairingState(true);
        _watcher = DeviceInformation.CreateWatcher(selector);

        _watcher.Added += async (_, info) => await WatchDeviceAsync(info.Id);
        _watcher.Removed += (_, update) => UnwatchDevice(update.Id);
        _watcher.Start();
    }

    public void ApplyHistory(BluetoothDeviceItem item)
    {
        var key = HistoryKey(item);
        var last = _history.GetLastConnected(key);
        if (last is null && !string.IsNullOrWhiteSpace(item.Id))
        {
            last = _history.GetLastConnected(item.Id);
        }

        item.LastConnectedAt = last;
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;

        try
        {
            if (_watcher is not null
                && _watcher.Status is DeviceWatcherStatus.Started or DeviceWatcherStatus.EnumerationCompleted)
            {
                _watcher.Stop();
            }
        }
        catch
        {
            // Ignore watcher shutdown races.
        }

        _watcher = null;

        lock (_gate)
        {
            foreach (var device in _watched.Values)
            {
                device.ConnectionStatusChanged -= OnConnectionStatusChanged;
                device.Dispose();
            }

            _watched.Clear();
        }
    }

    private async Task WatchDeviceAsync(string deviceId)
    {
        try
        {
            var device = await BluetoothDevice.FromIdAsync(deviceId);
            if (device is null)
            {
                return;
            }

            lock (_gate)
            {
                if (_disposed || _watched.ContainsKey(deviceId))
                {
                    device.Dispose();
                    return;
                }

                device.ConnectionStatusChanged += OnConnectionStatusChanged;
                _watched[deviceId] = device;
            }

            if (device.ConnectionStatus == BluetoothConnectionStatus.Connected)
            {
                Record(device);
            }
        }
        catch
        {
            // Device may disappear while opening.
        }
    }

    private void UnwatchDevice(string deviceId)
    {
        lock (_gate)
        {
            if (!_watched.Remove(deviceId, out var device))
            {
                return;
            }

            device.ConnectionStatusChanged -= OnConnectionStatusChanged;
            device.Dispose();
        }
    }

    private void OnConnectionStatusChanged(BluetoothDevice sender, object args)
    {
        if (sender.ConnectionStatus == BluetoothConnectionStatus.Connected)
        {
            Record(sender);
        }
    }

    private void Record(BluetoothDevice device)
    {
        var address = FormatAddress(device.BluetoothAddress);
        if (!string.IsNullOrWhiteSpace(address))
        {
            _history.RecordConnected(address);
        }

        _history.RecordConnected(device.DeviceId);
        HistoryChanged?.Invoke();
    }

    private static string HistoryKey(BluetoothDeviceItem item)
        => string.IsNullOrWhiteSpace(item.Address) ? item.Id : item.Address;

    private static string FormatAddress(ulong address)
    {
        var bytes = BitConverter.GetBytes(address);
        if (BitConverter.IsLittleEndian)
        {
            Array.Reverse(bytes);
        }

        return string.Join(":", bytes.Skip(2).Select(b => b.ToString("X2")));
    }
}
