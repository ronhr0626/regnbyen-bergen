using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using RegnbyenBergen.Models;

namespace RegnbyenBergen.Services;

// Real weather from Open-Meteo (free, no API key).
public class OpenMeteoClient : IWeatherClient
{
    private static readonly HttpClient Http = new();
    private const string BaseUrl = "https://api.open-meteo.com/v1/forecast";

    // Gets current weather for many places in ONE request.
    // Note: Open-Meteo returns a JSON array when given 2+ places (we always send all places).
    public async Task<List<LocationWeather>> FetchAsync(IReadOnlyList<Location> locations)
    {
        var lats = string.Join(",", locations.Select(l => Format(l.Latitude)));
        var lons = string.Join(",", locations.Select(l => Format(l.Longitude)));

        var url = BaseUrl
                + $"?latitude={lats}&longitude={lons}"
                + "&current=temperature_2m,wind_speed_10m,precipitation,weather_code,is_day"
                + "&wind_speed_unit=ms"; // m/s instead of km/h

        var responses = await Http.GetFromJsonAsync<List<ForecastResponse>>(url);

        // Answers come back in the same order as we asked, so we pair them by index.
        return locations
            .Select((location, i) =>
            {
                var c = responses![i].Current;
                return new LocationWeather(
                    location, c.Temperature, c.WindSpeed, c.Precipitation,
                    c.WeatherCode, IsDay: c.IsDay == 1);
            })
            .ToList();
    }

    // Gets the next 24 hours AND the next 7 days for ONE place, in one request.
    public async Task<Forecast> FetchForecastAsync(Location location)
    {
        var url = BaseUrl
                + $"?latitude={Format(location.Latitude)}&longitude={Format(location.Longitude)}"
                + "&hourly=temperature_2m,precipitation,wind_speed_10m,weather_code,is_day"
                + "&daily=weather_code,temperature_2m_max,temperature_2m_min,precipitation_sum,wind_speed_10m_max"
                + "&wind_speed_unit=ms"
                + "&timezone=Europe%2FOslo"   // times in Norwegian time, not UTC
                + "&forecast_hours=24"        // hourly: from the current hour and 24 hours ahead
                + "&forecast_days=7";         // daily: today + 6 days

        var response = await Http.GetFromJsonAsync<DetailResponse>(url);
        return new Forecast(ParseHourly(response!.Hourly), ParseDaily(response.Daily));
    }

    // Open-Meteo sends one list per value: time[0], temperature_2m[0] ... belong together.
    // We turn that into one HourlyForecast per hour. Public so tests can check it.
    public static List<HourlyForecast> ParseHourly(HourlyData h) =>
        h.Time
            .Select((time, i) => new HourlyForecast(
                DateTime.Parse(time, CultureInfo.InvariantCulture),
                h.Temperature[i],
                h.Precipitation[i],
                h.WindSpeed[i],
                h.WeatherCode[i],
                IsDay: h.IsDay[i] == 1))
            .ToList();

    // Same idea for days: time[0], temperature_2m_max[0] ... belong together.
    public static List<DailyForecast> ParseDaily(DailyData d) =>
        d.Time
            .Select((date, i) => new DailyForecast(
                DateTime.Parse(date, CultureInfo.InvariantCulture),
                d.TemperatureMax[i],
                d.TemperatureMin[i],
                d.PrecipitationSum[i],
                d.WindSpeedMax[i],
                d.WeatherCode[i]))
            .ToList();

    // "60.3638", never "60,3638" (Norwegian comma breaks the URL).
    private static string Format(double value) => value.ToString(CultureInfo.InvariantCulture);
}

// JSON for current weather, one place.
public record ForecastResponse(
    [property: JsonPropertyName("current")] CurrentWeather Current);

public record CurrentWeather(
    [property: JsonPropertyName("temperature_2m")] double Temperature,
    [property: JsonPropertyName("wind_speed_10m")] double WindSpeed,
    [property: JsonPropertyName("precipitation")] double Precipitation,
    [property: JsonPropertyName("weather_code")] int WeatherCode,
    [property: JsonPropertyName("is_day")] int IsDay); // 1 = day, 0 = night

// JSON for the detail page: { "hourly": {...}, "daily": {...} }
public record DetailResponse(
    [property: JsonPropertyName("hourly")] HourlyData Hourly,
    [property: JsonPropertyName("daily")] DailyData Daily);

public record HourlyData(
    [property: JsonPropertyName("time")] List<string> Time,
    [property: JsonPropertyName("temperature_2m")] List<double> Temperature,
    [property: JsonPropertyName("precipitation")] List<double> Precipitation,
    [property: JsonPropertyName("wind_speed_10m")] List<double> WindSpeed,
    [property: JsonPropertyName("weather_code")] List<int> WeatherCode,
    [property: JsonPropertyName("is_day")] List<int> IsDay);

public record DailyData(
    [property: JsonPropertyName("time")] List<string> Time,
    [property: JsonPropertyName("temperature_2m_max")] List<double> TemperatureMax,
    [property: JsonPropertyName("temperature_2m_min")] List<double> TemperatureMin,
    [property: JsonPropertyName("precipitation_sum")] List<double> PrecipitationSum,
    [property: JsonPropertyName("wind_speed_10m_max")] List<double> WindSpeedMax,
    [property: JsonPropertyName("weather_code")] List<int> WeatherCode);
