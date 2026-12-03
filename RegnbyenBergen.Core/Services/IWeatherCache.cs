using RegnbyenBergen.Models;

namespace RegnbyenBergen.Services;

// Somewhere to keep the last result between app starts. Real: FileWeatherCache.
public interface IWeatherCache
{
    void Save(WeatherResult result);
    WeatherResult? Load(); // null if nothing saved yet (or the file is broken)
}
