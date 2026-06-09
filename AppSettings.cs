using System.IO;
using System.Text.Json;

namespace DashboardFlowWin;

/// <summary>Kleine JSON-Persistenz in %LOCALAPPDATA%\DashboardFlow\settings.json.</summary>
public sealed class AppSettings
{
    public string BaseUrl { get; set; } = AppConfig.ProductionBaseUrl;

    private static string Dir =>
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "DashboardFlow");

    private static string FilePath => Path.Combine(Dir, "settings.json");

    public static AppSettings Load()
    {
        try
        {
            if (File.Exists(FilePath))
            {
                var json = File.ReadAllText(FilePath);
                var loaded = JsonSerializer.Deserialize<AppSettings>(json);
                if (loaded is not null && !string.IsNullOrWhiteSpace(loaded.BaseUrl))
                    return loaded;
            }
        }
        catch
        {
            // Defekte Datei ignorieren und mit Defaults starten.
        }
        return new AppSettings();
    }

    public void Save()
    {
        try
        {
            Directory.CreateDirectory(Dir);
            var json = JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(FilePath, json);
        }
        catch
        {
            // Schreibfehler still ignorieren (z. B. fehlende Rechte).
        }
    }
}
