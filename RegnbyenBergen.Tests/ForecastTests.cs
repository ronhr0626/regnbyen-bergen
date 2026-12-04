using System;
using System.Text.Json;
using System.Threading.Tasks;
using RegnbyenBergen.Models;
using RegnbyenBergen.Services;
using Xunit;

namespace RegnbyenBergen.Tests;

// Tests for the detail page: 24 hours + 7 days.
public class ForecastTests
{
    private readonly FakeWeatherClient _client = new();
    private readonly FixedTimeProvider _time = new();
    private readonly WeatherService _service;

    private static readonly Location Minde = Locations.All[0];
    private static readonly Location Sentrum = Locations.All[1];

    public ForecastTests()
    {
        _service = new WeatherService(_client, _time);
    }

    [Fact]
    public async Task Forecast_Has24HoursAnd7Days()
    {
        var forecast = await _service.GetForecastAsync(Minde);

        Assert.Equal(24, forecast.Hours.Count);
        Assert.Equal(7, forecast.Days.Count);
    }

    [Fact]
    public async Task Forecast_SamePlaceWithin15Minutes_UsesCache()
    {
        await _service.GetForecastAsync(Minde);
        _time.Advance(TimeSpan.FromMinutes(10));
        await _service.GetForecastAsync(Minde);

        Assert.Equal(1, _client.ForecastCallCount);
    }

    [Fact]
    public async Task Forecast_After15Minutes_FetchesAgain()
    {
        await _service.GetForecastAsync(Minde);
        _time.Advance(TimeSpan.FromMinutes(15));
        await _service.GetForecastAsync(Minde);

        Assert.Equal(2, _client.ForecastCallCount);
    }

    [Fact]
    public async Task Forecast_DifferentPlaces_HaveTheirOwnCache()
    {
        await _service.GetForecastAsync(Minde);
        await _service.GetForecastAsync(Sentrum);

        Assert.Equal(2, _client.ForecastCallCount);
    }

    // Checks that we read Open-Meteo's JSON correctly, without calling the internet.
    [Fact]
    public void Parse_ReadsOpenMeteoJson()
    {
        const string json = """
        {
          "hourly": {
            "time": ["2026-12-04T09:00", "2026-12-04T10:00"],
            "temperature_2m": [7.8, 7.1],
            "precipitation": [0.0, 1.2],
            "wind_speed_10m": [2.0, 4.5],
            "weather_code": [3, 61],
            "is_day": [1, 0]
          },
          "daily": {
            "time": ["2026-12-04", "2026-12-05"],
            "weather_code": [63, 2],
            "temperature_2m_max": [8.4, 6.9],
            "temperature_2m_min": [4.9, 2.1],
            "precipitation_sum": [12.6, 0.3],
            "wind_speed_10m_max": [9.2, 5.0]
          }
        }
        """;

        var response = JsonSerializer.Deserialize<DetailResponse>(json)!;
        var hours = OpenMeteoClient.ParseHourly(response.Hourly);
        var days = OpenMeteoClient.ParseDaily(response.Daily);

        // Hours
        Assert.Equal(2, hours.Count);
        Assert.Equal(new DateTime(2026, 12, 4, 10, 0, 0), hours[1].Time);
        Assert.Equal("lightrain", hours[1].Icon);
        Assert.False(hours[1].IsDay);

        // Days
        Assert.Equal(2, days.Count);
        Assert.Equal(new DateTime(2026, 12, 4), days[0].Date);
        Assert.Equal(8.4, days[0].TemperatureMax);
        Assert.Equal(4.9, days[0].TemperatureMin);
        Assert.Equal(12.6, days[0].PrecipitationSum);
        Assert.Equal("rain", days[0].Icon);
        Assert.Equal("partlycloudy_day", days[1].Icon); // days always use the day icon
    }

    [Theory]
    [InlineData(2026, 12, 4, "fre 4.")]
    [InlineData(2026, 12, 5, "lør 5.")]
    [InlineData(2026, 12, 6, "søn 6.")]
    [InlineData(2026, 12, 7, "man 7.")]
    public void DayLabel_IsNorwegian(int year, int month, int day, string expected)
    {
        var d = new DailyForecast(new DateTime(year, month, day), 0, 0, 0, 0, 0);

        Assert.Equal(expected, d.DayLabel);
    }
}
