using System;
using System.Collections.Generic;

namespace RegnbyenBergen.Models;

// Result of a weather request.
// FromCache = true: we did NOT call the internet (too soon, or no network).
// Offline   = true: we tried, but there was no network, so this is old saved data.
public record WeatherResult(
    IReadOnlyList<LocationWeather> Places,
    DateTimeOffset FetchedAt,
    bool FromCache,
    bool Offline = false)
{
    // Earliest time a new fetch is allowed.
    public DateTimeOffset NextAllowed => FetchedAt + Services.WeatherService.MinInterval;
}
