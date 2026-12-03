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

    // Gets current temperature for many places in ONE request.
    // Note: Open-Meteo returns a JSON array when given 2+ places (we always send 23).
    public async Task<List<LocationWeather>> FetchAsync(IReadOnlyList<Location> locations)
    {
        var lats = string.Join(",", locations.Select(l => l.Latitude.ToString(CultureInfo.InvariantCulture)));
        var lons = string.Join(",", locations.Select(l => l.Longitude.ToString(CultureInfo.InvariantCulture)));

        var url = $"https://api.open-meteo.com/v1/forecast?latitude={lats}&longitude={lons}&current=temperature_2m";

        var responses = await Http.GetFromJsonAsync<List<ForecastResponse>>(url);

        // Answers come back in the same order as we asked, so we pair them by index.
        return locations
            .Select((location, i) => new LocationWeather(location, responses![i].Current.Temperature))
            .ToList();
    }
}

// Shape of the JSON for one place, e.g. { "current": { "temperature_2m": 5.3 } }
public record ForecastResponse(
    [property: JsonPropertyName("current")] CurrentWeather Current);

public record CurrentWeather(
    [property: JsonPropertyName("temperature_2m")] double Temperature);