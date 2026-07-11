using System.IO;
using System.Text.Json;

namespace VioletTooth.Services;

public sealed class ConnectionHistoryStore
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };
    private readonly string _filePath;
    private readonly object _gate = new();
    private Dictionary<string, DateTimeOffset> _lastConnected = new(StringComparer.OrdinalIgnoreCase);

    public ConnectionHistoryStore()
    {
        _filePath = Path.Combine(AppPaths.DataDirectory, "connection-history.json");
        Load();
    }

    public DateTimeOffset? GetLastConnected(string key)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            return null;
        }

        lock (_gate)
        {
            return _lastConnected.TryGetValue(Normalize(key), out var value) ? value : null;
        }
    }

    public void RecordConnected(string key, DateTimeOffset? when = null)
    {
        if (string.IsNullOrWhiteSpace(key))
        {
            return;
        }

        var stamp = when ?? DateTimeOffset.Now;
        lock (_gate)
        {
            _lastConnected[Normalize(key)] = stamp;
            Save();
        }
    }

    private void Load()
    {
        try
        {
            if (!File.Exists(_filePath))
            {
                return;
            }

            var json = File.ReadAllText(_filePath);
            var data = JsonSerializer.Deserialize<Dictionary<string, DateTimeOffset>>(json);
            if (data is not null)
            {
                _lastConnected = new Dictionary<string, DateTimeOffset>(data, StringComparer.OrdinalIgnoreCase);
            }
        }
        catch
        {
            _lastConnected = new Dictionary<string, DateTimeOffset>(StringComparer.OrdinalIgnoreCase);
        }
    }

    private void Save()
    {
        try
        {
            var json = JsonSerializer.Serialize(_lastConnected, JsonOptions);
            File.WriteAllText(_filePath, json);
        }
        catch
        {
            // Ignore disk errors; history is best-effort.
        }
    }

    private static string Normalize(string key) => key.Trim().ToUpperInvariant();
}
