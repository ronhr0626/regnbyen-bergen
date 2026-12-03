using System;

namespace RegnbyenBergen.Models;

// Weather for one hour. One row on the detail page.
public record HourlyForecast(
    DateTime Time,        // local Norwegian time (we ask Open-Meteo for Europe/Oslo)
    double Temperature,   // °C
    double Precipitation, // mm this hour
    double WindSpeed,     // m/s
    int WeatherCode,      // WMO code
    bool IsDay)
{
    public string Icon => WeatherSymbol.From(WeatherCode, IsDay).Icon;
    public string Description => WeatherSymbol.From(WeatherCode, IsDay).Text;
}
