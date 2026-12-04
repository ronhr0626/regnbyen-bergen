using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using RegnbyenBergen.Models;

namespace RegnbyenBergen.Services;

// Adds a 15-minute limit and an offline fallback on top of the weather client.
// - Within 15 minutes we return the last result instead of calling the internet again.
// - The last result is saved (cache), so it survives restarts and works without network.
public class WeatherService
{
    public static readonly TimeSpan MinInterval = TimeSpan.FromMinutes(15);

    private readonly IWeatherClient _client;
    private readonly TimeProvider _time;
    private readonly IWeatherCache? _cache;

    // Last overview result. Loaded from the cache the first time we need it.
    private WeatherResult? _last;
    private bool _cacheLoaded;

    // Last detail forecast per place (key = place name). Only kept in memory.
    private readonly Dictionary<string, (DateTimeOffset FetchedAt, Forecast Forecast)> _forecasts = new();

    public WeatherService(IWeatherClient client, TimeProvider time, IWeatherCache? cache = null)
    {
        _client = client;
        _time = time;
        _cache = cache;
    }

    // Overview: current weather for all places.
    public async Task<WeatherResult> GetAsync(IReadOnlyList<Location> locations)
    {
        var now = _time.GetUtcNow();

        // First call after app start: pick up what was saved last time.
        if (!_cacheLoaded)
        {
            _cacheLoaded = true;
            var saved = _cache?.Load();
            // Ignore saved data if the list of places has changed since then.
            if (saved is not null && saved.Places.Count == locations.Count)
                _last = saved;
        }

        // Too soon: give back the last result.
        if (_last is not null && now - _last.FetchedAt < MinInterval)
            return _last with { FromCache = true, Offline = false };

        try
        {
            var places = await _client.FetchAsync(locations);
            _last = new WeatherResult(places, now, FromCache: false);
            _cache?.Save(_last);
            return _last;
        }
        catch (Exception) when (_last is not null)
        {
            // No network (or Open-Meteo is down), but we have older data: show that.
            return _last with { FromCache = true, Offline = true };
        }
    }

    // Detail page: 24 hours + 7 days for one place. Same 15-minute rule, per place.
    public async Task<Forecast> GetForecastAsync(Location location)
    {
        var now = _time.GetUtcNow();

        if (_forecasts.TryGetValue(location.Name, out var cached) && now - cached.FetchedAt < MinInterval)
            return cached.Forecast;

        var forecast = await _client.FetchForecastAsync(location);
        _forecasts[location.Name] = (now, forecast);
        return forecast;
    }
}
