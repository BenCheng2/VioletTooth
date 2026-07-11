using System.IO;

namespace VioletTooth.Services;

public static class AppPaths
{
    public static string DataDirectory
    {
        get
        {
            var dir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "VioletTooth");
            Directory.CreateDirectory(dir);

            // One-time soft migration from the old app name.
            TryMigrate("connection-history.json", dir);
            TryMigrate("kick-settings.json", dir);
            return dir;
        }
    }

    private static void TryMigrate(string fileName, string newDir)
    {
        try
        {
            var dest = Path.Combine(newDir, fileName);
            if (File.Exists(dest))
            {
                return;
            }

            var source = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "BetterBluetooth",
                fileName);
            if (File.Exists(source))
            {
                File.Copy(source, dest);
            }
        }
        catch
        {
            // Best-effort migration.
        }
    }
}
