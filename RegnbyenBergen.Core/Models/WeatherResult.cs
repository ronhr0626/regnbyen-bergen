using System;
using System.Collections.Generic;

namespace RegnbyenBergen.Models;

// Result of a weather request. FromCache = true means we did NOT call the internet.
public record WeatherResult(
    IReadOnlyList<LocationWeather> Places,
    DateTimeOffset FetchedAt,
    bool FromCache)
{
    // Earliest time a new fetch is allowed.
    public DateTimeOffset NextAllowed => FetchedAt + Services.WeatherService.MinInterval;
}