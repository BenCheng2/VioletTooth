using VioletTooth.Localization;
using Windows.Devices.Bluetooth;
using Windows.Devices.Enumeration;

namespace VioletTooth.Bluetooth;

public sealed class BluetoothService
{
    private DeviceWatcher? _watcher;
    private readonly Dictionary<string, DeviceInformation> _discovered = new();

    public event Action<BluetoothDeviceItem>? DeviceDiscovered;
    public event Action<string>? DeviceRemoved;
    public event Action<string>? StatusChanged;

    public async Task<IReadOnlyList<BluetoothDeviceItem>> GetPairedDevicesAsync()
    {
        var selector = BluetoothDevice.GetDeviceSelectorFromPairingState(true);
        var devices = await DeviceInformation.FindAllAsync(selector);
        var items = new List<BluetoothDeviceItem>();

        foreach (var info in devices)
        {
            items.Add(await ToItemAsync(info));
        }

        return items
            .OrderByDescending(d => d.IsConnected)
            .ThenBy(d => d.Name, StringComparer.CurrentCultureIgnoreCase)
            .ToList();
    }

    public void StartDiscovery()
    {
        StopDiscovery();
        _discovered.Clear();

        var selector = BluetoothDevice.GetDeviceSelectorFromPairingState(false);
        _watcher = DeviceInformation.CreateWatcher(selector, null, DeviceInformationKind.AssociationEndpoint);

        _watcher.Added += async (_, info) =>
        {
            _discovered[info.Id] = info;
            var item = await ToItemAsync(info);
            DeviceDiscovered?.Invoke(item);
        };

        _watcher.Updated += async (_, update) =>
        {
            if (!_discovered.TryGetValue(update.Id, out var existing))
            {
                return;
            }

            existing.Update(update);
            var item = await ToItemAsync(existing);
            DeviceDiscovered?.Invoke(item);
        };

        _watcher.Removed += (_, update) =>
        {
            _discovered.Remove(update.Id);
            DeviceRemoved?.Invoke(update.Id);
        };

        _watcher.EnumerationCompleted += (_, _) =>
            StatusChanged?.Invoke(Loc.T("ScanCompleted"));

        _watcher.Stopped += (_, _) =>
            StatusChanged?.Invoke(Loc.T("ScanStoppedStatus"));

        StatusChanged?.Invoke(Loc.T("Scanning"));
        _watcher.Start();
    }

    public void StopDiscovery()
    {
        if (_watcher is null)
        {
            return;
        }

        try
        {
            if (_watcher.Status is DeviceWatcherStatus.Started
                or DeviceWatcherStatus.EnumerationCompleted)
            {
                _watcher.Stop();
            }
        }
        catch
        {
            // Watcher may already be stopping.
        }

        _watcher = null;
    }

    public async Task<(bool Ok, string Message)> PairAsync(string deviceId)
    {
        var info = await DeviceInformation.CreateFromIdAsync(deviceId);
        if (!info.Pairing.CanPair)
        {
            return (false, Loc.T("CannotPair"));
        }

        var result = await info.Pairing.PairAsync();
        return result.Status switch
        {
            DevicePairingResultStatus.Paired => (true, Loc.T("PairSuccess")),
            DevicePairingResultStatus.AlreadyPaired => (true, Loc.T("AlreadyPaired")),
            _ => (false, Loc.T("PairFailed", result.Status))
        };
    }

    public async Task<(bool Ok, string Message)> UnpairAsync(string deviceId)
    {
        var info = await DeviceInformation.CreateFromIdAsync(deviceId);
        if (!info.Pairing.IsPaired)
        {
            return (false, Loc.T("NotPaired"));
        }

        var result = await info.Pairing.UnpairAsync();
        return result.Status switch
        {
            DeviceUnpairingResultStatus.Unpaired => (true, Loc.T("UnpairSuccess")),
            DeviceUnpairingResultStatus.AlreadyUnpaired => (true, Loc.T("AlreadyUnpaired")),
            _ => (false, Loc.T("UnpairFailed", result.Status))
        };
    }

    private static async Task<BluetoothDeviceItem> ToItemAsync(DeviceInformation info)
    {
        var name = string.IsNullOrWhiteSpace(info.Name) ? Loc.T("UnknownDevice") : info.Name;
        var address = "";
        var connected = false;
        var kind = "Bluetooth";

        try
        {
            var device = await BluetoothDevice.FromIdAsync(info.Id);
            if (device is not null)
            {
                address = FormatAddress(device.BluetoothAddress);
                connected = device.ConnectionStatus == BluetoothConnectionStatus.Connected;
                kind = Loc.T("ClassicBluetooth");
                device.Dispose();
            }
        }
        catch
        {
            // Some AssociationEndpoint devices are not openable as BluetoothDevice yet.
        }

        if (string.IsNullOrEmpty(address)
            && info.Properties.TryGetValue("System.Devices.Aep.DeviceAddress", out var raw)
            && raw is string s)
        {
            address = s;
        }

        return new BluetoothDeviceItem
        {
            Id = info.Id,
            Name = name,
            Address = address,
            IsPaired = info.Pairing.IsPaired,
            IsConnected = connected,
            Kind = kind
        };
    }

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
