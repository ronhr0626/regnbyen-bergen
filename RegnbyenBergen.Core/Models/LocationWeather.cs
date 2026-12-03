namespace RegnbyenBergen.Models;

// A place with its current weather. One row in the list.
public record LocationWeather(
    Location Location,
    double Temperature,   // °C
    double WindSpeed,     // m/s
    double Precipitation, // mm last 15 min
    int WeatherCode,      // WMO code from Open-Meteo
    bool IsDay)           // false = night (moon instead of sun)
{
    // Icon file name without ".png", e.g. "rain" or "fair_night".
    public string Icon => WeatherSymbol.From(WeatherCode, IsDay).Icon;
    public string Description => WeatherSymbol.From(WeatherCode, IsDay).Text;
}
