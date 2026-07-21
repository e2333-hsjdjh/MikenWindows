using System.Drawing;
using System.Text.Json;

namespace MikanWindows;

internal sealed class PetSettings
{
    public int? WindowX { get; set; }
    public int? WindowY { get; set; }
    public bool AutoActions { get; set; }

    private static string SettingsPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "Mikan",
        "settings.json");

    public static PetSettings Load()
    {
        try
        {
            return JsonSerializer.Deserialize<PetSettings>(File.ReadAllText(SettingsPath)) ?? new PetSettings();
        }
        catch
        {
            return new PetSettings();
        }
    }

    public void Save(Point location)
    {
        WindowX = location.X;
        WindowY = location.Y;
        var directory = Path.GetDirectoryName(SettingsPath)!;
        Directory.CreateDirectory(directory);
        File.WriteAllText(SettingsPath, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
    }
}
