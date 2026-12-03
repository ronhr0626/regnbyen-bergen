using System.Globalization;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using RegnbyenBergen.Models;

namespace RegnbyenBergen.Services;

// Fetches weather from Open-Meteo (free, no API key).
public class WeatherService
{
    // One shared HttpClient for the whole app (creating many is wasteful).
    private static readonly HttpClient Http = new();

    public async Task<double> GetTemperatureAsync(Location location)
    {
        // InvariantCulture gives "60.3638", not "60,3638" (Norwegian comma breaks the URL).
        var lat = location.Latitude.ToString(CultureInfo.InvariantCulture);
        var lon = location.Longitude.ToString(CultureInfo.InvariantCulture);

        var url = $"https://api.open-meteo.com/v1/forecast?latitude={lat}&longitude={lon}&current=temperature_2m";

        // Download the JSON and convert it to C# objects in one step.
        var response = await Http.GetFromJsonAsync<ForecastResponse>(url);
        return response!.Current.Temperature;
    }
}

// Shape of the JSON we get back, e.g. { "current": { "temperature_2m": 5.3 } }
public record ForecastResponse(
    [property: JsonPropertyName("current")] CurrentWeather Current);

public record CurrentWeather(
    [property: JsonPropertyName("temperature_2m")] double Temperature);