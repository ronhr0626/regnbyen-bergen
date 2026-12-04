using System.Collections.Generic;
using System.Threading.Tasks;
using RegnbyenBergen.Models;

namespace RegnbyenBergen.Services;

// Something that can fetch weather. Real: OpenMeteoClient. Tests: FakeWeatherClient.
public interface IWeatherClient
{
    // Current weather for many places (the overview).
    Task<List<LocationWeather>> FetchAsync(IReadOnlyList<Location> locations);

    // 24 hours + 7 days for one place (the detail page). One request.
    Task<Forecast> FetchForecastAsync(Location location);
}
