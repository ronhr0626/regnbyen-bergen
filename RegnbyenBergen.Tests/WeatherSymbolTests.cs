using RegnbyenBergen.Models;
using Xunit;

namespace RegnbyenBergen.Tests;

public class WeatherSymbolTests
{
    [Fact]
    public void Clear_Day_IsSun()
    {
        var (icon, text) = WeatherSymbol.From(0, isDay: true);
        Assert.Equal("clearsky_day", icon);
        Assert.Equal("Klart", text);
    }

    [Fact]
    public void Clear_Night_IsMoon()
    {
        var (icon, _) = WeatherSymbol.From(0, isDay: false);
        Assert.Equal("clearsky_night", icon);
    }

    [Theory]
    [InlineData(3, "cloudy", "Skyet")]
    [InlineData(61, "lightrain", "Lett regn")]
    [InlineData(63, "rain", "Regn")]
    [InlineData(65, "heavyrain", "Kraftig regn")]
    [InlineData(67, "sleet", "Sludd")]
    [InlineData(73, "snow", "Snø")]
    [InlineData(45, "fog", "Tåke")]
    [InlineData(95, "rainandthunder", "Torden")]
    public void Codes_GiveRightIconAndText(int code, string expectedIcon, string expectedText)
    {
        var (icon, text) = WeatherSymbol.From(code, isDay: true);
        Assert.Equal(expectedIcon, icon);
        Assert.Equal(expectedText, text);
    }

    [Fact]
    public void Showers_HaveDayAndNightVersion()
    {
        Assert.Equal("rainshowers_day", WeatherSymbol.From(81, isDay: true).Icon);
        Assert.Equal("rainshowers_night", WeatherSymbol.From(81, isDay: false).Icon);
    }

    [Fact]
    public void UnknownCode_GivesUnknownText()
    {
        var (icon, text) = WeatherSymbol.From(1234, isDay: true);
        Assert.Equal("cloudy", icon);
        Assert.Equal("Ukjent", text);
    }
}
