using System.IO;
using System.Text.Json;

namespace VioletTooth.Services;

public sealed class KickSettingsStore
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly string _filePath;
    private readonly object _gate = new();
    private KickSettings _settings = new();

    public event Action? Changed;

    public KickSettingsStore()
    {
        _filePath = Path.Combine(AppPaths.DataDirectory, "kick-settings.json");
        Load();
    }

    public KickSettings GetSnapshot()
    {
        lock (_gate)
        {
            return Clone(_settings);
        }
    }

    public void Save(KickSettings settings)
    {
        lock (_gate)
        {
            _settings = Clone(settings);
            Persist();
        }

        Changed?.Invoke();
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
            var data = JsonSerializer.Deserialize<KickSettings>(json, JsonOptions);
            if (data is not null)
            {
                _settings = data;
                _settings.Global.Id = "global";
                _settings.Global.NameContains = null;
                _settings.NameRules ??= [];
            }
        }
        catch
        {
            _settings = new KickSettings();
        }
    }

    private void Persist()
    {
        try
        {
            var json = JsonSerializer.Serialize(_settings, JsonOptions);
            File.WriteAllText(_filePath, json);
        }
        catch
        {
            // Best-effort persistence.
        }
    }

    private static KickSettings Clone(KickSettings source) => new()
    {
        Global = CloneRule(source.Global),
        NameRules = source.NameRules.Select(CloneRule).ToList()
    };

    private static KickRule CloneRule(KickRule rule) => new()
    {
        Id = rule.Id,
        Enabled = rule.Enabled,
        NameContains = rule.NameContains,
        IdleMinutes = rule.IdleMinutes,
        KickOnNextBoot = rule.KickOnNextBoot
    };
}
