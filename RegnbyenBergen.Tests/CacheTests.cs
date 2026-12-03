using System;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using RegnbyenBergen.Models;
using RegnbyenBergen.Services;
using Xunit;

namespace RegnbyenBergen.Tests;

// Tests for saving weather to a file and using it without network.
// Each test gets its own temp file, which is deleted afterwards.
public class CacheTests : IDisposable
{
    private readonly string _path = Path.Combine(Path.GetTempPath(), $"regnbyen-test-{Guid.NewGuid()}.json");
    private readonly FakeWeatherClient _client = new();
    private readonly FixedTimeProvider _time = new();

    public void Dispose()
    {
        if (File.Exists(_path))
            File.Delete(_path);
    }

    [Fact]
    public async Task FileCache_SavesAndLoadsSameData()
    {
        var cache = new FileWeatherCache(_path);
        var service = new WeatherService(_client, _time, cache);
        var original = await service.GetAsync(Locations.All);

        var loaded = cache.Load();

        Assert.NotNull(loaded);
        Assert.Equal(original.Places.Count, loaded!.Places.Count);
        Assert.Equal("Minde", loaded.Places[0].Location.Name);
        Assert.Equal(original.FetchedAt, loaded.FetchedAt);
    }

    [Fact]
    public void FileCache_NoFile_ReturnsNull()
    {
        Assert.Null(new FileWeatherCache(_path).Load());
    }

    [Fact]
    public void FileCache_BrokenFile_ReturnsNull()
    {
        File.WriteAllText(_path, "this is not json");

        Assert.Null(new FileWeatherCache(_path).Load());
    }

    [Fact]
    public async Task NoNetwork_WithSavedData_ShowsOldDataAsOffline()
    {
        // First app start: online, data gets saved.
        await new WeatherService(_client, _time, new FileWeatherCache(_path)).GetAsync(Locations.All);

        // Next app start one hour later, without network.
        _time.Advance(TimeSpan.FromHours(1));
        _client.Offline = true;
        var service = new WeatherService(_client, _time, new FileWeatherCache(_path));

        var result = await service.GetAsync(Locations.All);

        Assert.True(result.Offline);
        Assert.Equal(Locations.All.Count, result.Places.Count);
    }

    [Fact]
    public async Task NoNetwork_NoSavedData_Throws()
    {
        _client.Offline = true;
        var service = new WeatherService(_client, _time, new FileWeatherCache(_path));

        await Assert.ThrowsAsync<HttpRequestException>(() => service.GetAsync(Locations.All));
    }

    [Fact]
    public async Task Restart_Within15Minutes_DoesNotCallInternet()
    {
        await new WeatherService(_client, _time, new FileWeatherCache(_path)).GetAsync(Locations.All);
        Assert.Equal(1, _client.CallCount);

        // App is closed and opened again 5 minutes later.
        _time.Advance(TimeSpan.FromMinutes(5));
        var result = await new WeatherService(_client, _time, new FileWeatherCache(_path)).GetAsync(Locations.All);

        Assert.Equal(1, _client.CallCount); // still only one real fetch
        Assert.True(result.FromCache);
        Assert.False(result.Offline);
    }
}
