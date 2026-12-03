using System;
using System.Threading.Tasks;
using RegnbyenBergen.Models;
using RegnbyenBergen.Services;
using Xunit;

namespace RegnbyenBergen.Tests;

public class WeatherServiceTests
{
    private readonly FakeWeatherClient _client = new();
    private readonly FixedTimeProvider _time = new();
    private readonly WeatherService _service;

    public WeatherServiceTests()
    {
        _service = new WeatherService(_client, _time);
    }

    [Fact]
    public async Task FirstCall_FetchesFromClient()
    {
        var result = await _service.GetAsync(Locations.All);

        Assert.Equal(1, _client.CallCount);
        Assert.False(result.FromCache);
    }

    [Fact]
    public async Task SecondCall_After14Minutes_UsesCache()
    {
        await _service.GetAsync(Locations.All);
        _time.Advance(TimeSpan.FromMinutes(14));

        var result = await _service.GetAsync(Locations.All);

        Assert.Equal(1, _client.CallCount); // no new fetch
        Assert.True(result.FromCache);
    }

    [Fact]
    public async Task SecondCall_After15Minutes_FetchesAgain()
    {
        await _service.GetAsync(Locations.All);
        _time.Advance(TimeSpan.FromMinutes(15));

        var result = await _service.GetAsync(Locations.All);

        Assert.Equal(2, _client.CallCount);
        Assert.False(result.FromCache);
    }

    [Fact]
    public async Task NextAllowed_Is15MinutesAfterFetch()
    {
        var result = await _service.GetAsync(Locations.All);

        Assert.Equal(_time.Now.AddMinutes(15), result.NextAllowed);
    }

    [Fact]
    public async Task Result_HasOneRowPerLocation()
    {
        var result = await _service.GetAsync(Locations.All);

        Assert.Equal(Locations.All.Count, result.Places.Count);
    }
}
