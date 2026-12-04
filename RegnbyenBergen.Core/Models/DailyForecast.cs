using System;

namespace RegnbyenBergen.Models;

// Weather for one day. One row in the 7-day view.
public record DailyForecast(
    DateTime Date,
    double TemperatureMax,    // °C
    double TemperatureMin,    // °C
    double PrecipitationSum,  // mm for the whole day
    double WindSpeedMax,      // m/s, strongest wind that day
    int WeatherCode)          // WMO code for the day
{
    // Day symbols always use the day version (sun, not moon).
    public string Icon => WeatherSymbol.From(WeatherCode, isDay: true).Icon;
    public string Description => WeatherSymbol.From(WeatherCode, isDay: true).Text;

    // Norwegian short day name, e.g. "fre 4."
    // Own list instead of CultureInfo, so it is the same on every PC and phone.
    private static readonly string[] DayNames = { "søn", "man", "tir", "ons", "tor", "fre", "lør" };
    public string DayLabel => $"{DayNames[(int)Date.DayOfWeek]} {Date.Day}.";
}
