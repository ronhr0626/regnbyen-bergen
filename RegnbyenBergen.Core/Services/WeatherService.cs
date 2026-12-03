using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RegnbyenBergen.Models;

namespace RegnbyenBergen.Services;

// Adds a 15-minute limit on top of the weather client.
// Within 15 minutes we return the last result instead of calling the internet again.
public class WeatherService
{
    public static readonly TimeSpan MinInterval = TimeSpan.FromMinutes(15);

    private readonly IWeatherClient _client;
    private readonly TimeProvider _time;
    private WeatherResult? _last;

    public WeatherService(IWeatherClient client, TimeProvider time)
    {
        _client = client;
        _time = time;
    }

    public async Task<WeatherResult> GetAsync(IReadOnlyList<Location> locations)
    {
        var now = _time.GetUtcNow();

        // Too soon: give back the cached result.
        if (_last is not null && now - _last.FetchedAt < MinInterval)
            return _last with { FromCache = true };

        // OK to fetch.
        var places = await _client.FetchAsync(locations);
        _last = new WeatherResult(places, now, FromCache: false);
        return _last;
    }
}