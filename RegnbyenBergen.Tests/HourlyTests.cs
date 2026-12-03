using System;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using RegnbyenBergen.Models;
using RegnbyenBergen.Services;
using Xunit;

namespace RegnbyenBergen.Tests;

public class HourlyTests
{
    private readonly FakeWeatherClient _client = new();
    private readonly FixedTimeProvider _time = new();
    private readonly WeatherService _service;

    private static readonly Location Minde = Locations.All[0];
    private static readonly Location Sentrum = Locations.All[1];

    public HourlyTests()
    {
        _service = new WeatherService(_client, _time);
    }

    [Fact]
    public async Task Hourly_Returns24Hours()
    {
        var hours = await _service.GetHourlyAsync(Minde);

        Assert.Equal(24, hours.Count);
    }

    [Fact]
    public async Task Hourly_SamePlaceWithin15Minutes_UsesCache()
    {
        await _service.GetHourlyAsync(Minde);
        _time.Advance(TimeSpan.FromMinutes(10));
        await _service.GetHourlyAsync(Minde);

        Assert.Equal(1, _client.HourlyCallCount);
    }

    [Fact]
    public async Task Hourly_After15Minutes_FetchesAgain()
    {
        await _service.GetHourlyAsync(Minde);
        _time.Advance(TimeSpan.FromMinutes(15));
        await _service.GetHourlyAsync(Minde);

        Assert.Equal(2, _client.HourlyCallCount);
    }

    [Fact]
    public async Task Hourly_DifferentPlaces_HaveTheirOwnCache()
    {
        await _service.GetHourlyAsync(Minde);
        await _service.GetHourlyAsync(Sentrum);

        Assert.Equal(2, _client.HourlyCallCount);
    }

    // Checks that we read Open-Meteo's JSON correctly, without calling the internet.
    [Fact]
    public void ParseHourly_ReadsOpenMeteoJson()
    {
        const string json = """
        {
          "hourly": {
            "time": ["2026-12-03T14:00", "2026-12-03T15:00"],
            "temperature_2m": [7.8, 7.1],
            "precipitation": [0.0, 1.2],
            "wind_speed_10m": [2.0, 4.5],
            "weather_code": [3, 61],
            "is_day": [1, 0]
          }
        }
        """;

        var response = JsonSerializer.Deserialize<HourlyResponse>(json)!;
        var hours = OpenMeteoClient.ParseHourly(response.Hourly);

        Assert.Equal(2, hours.Count);
        Assert.Equal(new DateTime(2026, 12, 3, 15, 0, 0), hours[1].Time);
        Assert.Equal(7.1, hours[1].Temperature);
        Assert.Equal(1.2, hours[1].Precipitation);
        Assert.Equal("lightrain", hours[1].Icon);
        Assert.False(hours[1].IsDay);
    }
}
