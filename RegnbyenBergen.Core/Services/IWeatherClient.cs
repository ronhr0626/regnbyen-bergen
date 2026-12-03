using System.Collections.Generic;
using System.Threading.Tasks;
using RegnbyenBergen.Models;

namespace RegnbyenBergen.Services;

// Something that can fetch weather. Real: OpenMeteoClient. Tests: FakeWeatherClient.
public interface IWeatherClient
{
    Task<List<LocationWeather>> FetchAsync(IReadOnlyList<Location> locations);
}