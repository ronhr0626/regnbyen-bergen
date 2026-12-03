using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using RegnbyenBergen.Models;
using RegnbyenBergen.Services;

namespace RegnbyenBergen.Tests;

// Pretends to be Open-Meteo. No internet, and counts how many times it was called.
public class FakeWeatherClient : IWeatherClient
{
    public int CallCount { get; private set; }
    public int HourlyCallCount { get; private set; }

    // Set to true to pretend there is no network.
    public bool Offline { get; set; }

    public Task<List<LocationWeather>> FetchAsync(IReadOnlyList<Location> locations)
    {
        CallCount++;
        if (Offline)
            throw new HttpRequestException("No network (fake)");

        var result = locations
            .Select(l => new LocationWeather(l, Temperature: 5.0, WindSpeed: 3.0, Precipitation: 0.0,
                                             WeatherCode: 3, IsDay: true))
            .ToList();
        return Task.FromResult(result);
    }

    // 24 hours, all cloudy and 5 degrees.
    public Task<List<HourlyForecast>> FetchHourlyAsync(Location location)
    {
        HourlyCallCount++;
        var start = new DateTime(2026, 12, 3, 13, 0, 0);
        var result = Enumerable.Range(0, 24)
            .Select(i => new HourlyForecast(start.AddHours(i), 5.0, 0.0, 3.0, WeatherCode: 3, IsDay: true))
            .ToList();
        return Task.FromResult(result);
    }
}
