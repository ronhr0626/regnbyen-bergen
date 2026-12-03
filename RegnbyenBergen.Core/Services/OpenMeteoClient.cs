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

    // Gets current weather for many places in ONE request.
    // Note: Open-Meteo returns a JSON array when given 2+ places (we always send 23).
    public async Task<List<LocationWeather>> FetchAsync(IReadOnlyList<Location> locations)
    {
        var lats = string.Join(",", locations.Select(l => l.Latitude.ToString(CultureInfo.InvariantCulture)));
        var lons = string.Join(",", locations.Select(l => l.Longitude.ToString(CultureInfo.InvariantCulture)));

        var url = "https://api.open-meteo.com/v1/forecast"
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
}

// Shape of the JSON for one place.
public record ForecastResponse(
    [property: JsonPropertyName("current")] CurrentWeather Current);

public record CurrentWeather(
    [property: JsonPropertyName("temperature_2m")] double Temperature,
    [property: JsonPropertyName("wind_speed_10m")] double WindSpeed,
    [property: JsonPropertyName("precipitation")] double Precipitation,
    [property: JsonPropertyName("weather_code")] int WeatherCode,
    [property: JsonPropertyName("is_day")] int IsDay); // 1 = day, 0 = night
