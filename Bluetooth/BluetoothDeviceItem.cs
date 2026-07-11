using VioletTooth.Localization;

namespace VioletTooth.Bluetooth;

public sealed class BluetoothDeviceItem
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public string Address { get; init; } = "";
    public bool IsPaired { get; init; }
    public bool IsConnected { get; init; }
    public string Kind { get; init; } = "Bluetooth";
    public DateTimeOffset? LastConnectedAt { get; set; }

    public string StatusText =>
        IsConnected ? Loc.T("StatusConnected")
        : IsPaired ? Loc.T("StatusPaired")
        : Loc.T("StatusPairable");

    public string LastConnectedText
    {
        get
        {
            if (IsConnected)
            {
                return Loc.T("CurrentlyConnected");
            }

            if (LastConnectedAt is null)
            {
                return Loc.T("NoConnectionRecord");
            }

            var local = LastConnectedAt.Value.ToLocalTime();
            var age = DateTimeOffset.Now - LastConnectedAt.Value;
            return age.TotalMinutes < 1
                ? Loc.T("LastConnectedJustNow", local)
                : age.TotalHours < 24
                    ? Loc.T("LastConnectedAge", FormatAge(age), local)
                    : Loc.T("LastConnectedDate", local);
        }
    }

    public override string ToString() => $"{Name} ({StatusText})";

    private static string FormatAge(TimeSpan age)
    {
        if (age.TotalHours < 1)
        {
            return Loc.T("Minutes", Math.Max(1, (int)age.TotalMinutes));
        }

        if (age.TotalDays < 1)
        {
            return Loc.T("Hours", (int)age.TotalHours);
        }

        return Loc.T("Days", (int)age.TotalDays);
    }
}
