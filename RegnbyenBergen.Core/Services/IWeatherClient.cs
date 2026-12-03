using System.Collections.Generic;
using System.Threading.Tasks;
using RegnbyenBergen.Models;

namespace RegnbyenBergen.Services;

// Something that can fetch weather. Real: OpenMeteoClient. Tests: FakeWeatherClient.
public interface IWeatherClient
{
    // Current weather for many places (the overview).
    Task<List<LocationWeather>> FetchAsync(IReadOnlyList<Location> locations);

    // Hour-by-hour forecast for one place (the detail page).
    Task<List<HourlyForecast>> FetchHourlyAsync(Location location);
}
