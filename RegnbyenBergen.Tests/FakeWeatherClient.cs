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
    public int ForecastCallCount { get; private set; }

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

    // 24 hours and 7 days, all cloudy and 5 degrees.
    public Task<Forecast> FetchForecastAsync(Location location)
    {
        ForecastCallCount++;
        var start = new DateTime(2026, 12, 3, 13, 0, 0);
        var hours = Enumerable.Range(0, 24)
            .Select(i => new HourlyForecast(start.AddHours(i), 5.0, 0.0, 3.0, WeatherCode: 3, IsDay: true))
            .ToList();
        var days = Enumerable.Range(0, 7)
            .Select(i => new DailyForecast(start.Date.AddDays(i), 7.0, 3.0, 2.5, 8.0, WeatherCode: 61))
            .ToList();
        return Task.FromResult(new Forecast(hours, days));
    }
}
