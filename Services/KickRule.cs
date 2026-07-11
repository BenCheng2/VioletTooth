using VioletTooth.Localization;

namespace VioletTooth.Services;

public sealed class KickSettings
{
    public KickRule Global { get; set; } = new()
    {
        Id = "global",
        Enabled = false,
        NameContains = null,
        IdleMinutes = null,
        KickOnNextBoot = false
    };

    public List<KickRule> NameRules { get; set; } = [];
}

public sealed class KickRule
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public bool Enabled { get; set; } = true;
    public string? NameContains { get; set; }
    public int? IdleMinutes { get; set; }
    public bool KickOnNextBoot { get; set; }

    public string Summary
    {
        get
        {
            var target = string.IsNullOrWhiteSpace(NameContains)
                ? Loc.T("RuleGlobal")
                : Loc.T("RuleNameContains", NameContains!);
            var parts = new List<string>();
            if (IdleMinutes is int minutes && minutes > 0)
            {
                parts.Add(Loc.T("RuleIdleKick", FormatMinutes(minutes)));
            }

            if (KickOnNextBoot)
            {
                parts.Add(Loc.T("RuleBootKick"));
            }

            if (parts.Count == 0)
            {
                parts.Add(Loc.T("RuleNoAction"));
            }

            var state = Enabled ? Loc.T("RuleEnabled") : Loc.T("RuleDisabled");
            var sep = Loc.IsChinese ? "，" : ", ";
            return $"{state} · {target} · {string.Join(sep, parts)}";
        }
    }

    private static string FormatMinutes(int minutes)
    {
        if (minutes < 60)
        {
            return Loc.T("Minutes", minutes);
        }

        if (minutes % (60 * 24) == 0)
        {
            return Loc.T("Days", minutes / (60 * 24));
        }

        if (minutes % 60 == 0)
        {
            return Loc.T("Hours", minutes / 60);
        }

        return Loc.T("Minutes", minutes);
    }
}
