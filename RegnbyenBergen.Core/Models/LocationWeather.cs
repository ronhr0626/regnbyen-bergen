namespace RegnbyenBergen.Models;

// A place with its current weather. One row in the list.
public record LocationWeather(
    Location Location,
    double Temperature,   // °C
    double WindSpeed,     // m/s
    double Precipitation  // mm
);