namespace RegnbyenBergen.Models;

// A place together with its current temperature. One row in the list.
public record LocationWeather(Location Location, double Temperature);