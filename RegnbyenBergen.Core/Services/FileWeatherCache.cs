using System;
using System.IO;
using System.Text.Json;
using RegnbyenBergen.Models;

namespace RegnbyenBergen.Services;

// Saves the last weather result as JSON in a file, so the app has data without network.
public class FileWeatherCache : IWeatherCache
{
    // Windows: C:\Users\<you>\AppData\Local\RegnbyenBergen\weather.json
    // Android: the app's own private folder.
    public static string DefaultPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "RegnbyenBergen", "weather.json");

    private readonly string _path;

    public FileWeatherCache(string path)
    {
        _path = path;
    }

    public void Save(WeatherResult result)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
            File.WriteAllText(_path, JsonSerializer.Serialize(result));
        }
        catch (Exception)
        {
            // Saving is a bonus. If it fails (disk full etc.), the app still works.
        }
    }

    public WeatherResult? Load()
    {
        try
        {
            if (!File.Exists(_path))
                return null;

            return JsonSerializer.Deserialize<WeatherResult>(File.ReadAllText(_path));
        }
        catch (Exception)
        {
            // Broken or old file format: act as if nothing was saved.
            return null;
        }
    }
}
