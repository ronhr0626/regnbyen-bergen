using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using RegnbyenBergen.Models;
using RegnbyenBergen.Services;

namespace RegnbyenBergen.Tests;

// Pretends to be Open-Meteo. No internet, and counts how many times it was called.
public class FakeWeatherClient : IWeatherClient
{
    public int CallCount { get; private set; }

    public Task<List<LocationWeather>> FetchAsync(IReadOnlyList<Location> locations)
    {
        CallCount++;
        var result = locations
            .Select(l => new LocationWeather(l, Temperature: 5.0, WindSpeed: 3.0, Precipitation: 0.0,
                                             WeatherCode: 3, IsDay: true))
            .ToList();
        return Task.FromResult(result);
    }
}
