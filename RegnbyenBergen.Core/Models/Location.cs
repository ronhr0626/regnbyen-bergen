namespace RegnbyenBergen.Models;

// A place we show weather for.
// Elevation (meters above sea level) is only set for mountains and is shown in the list.
public record Location(
    string Name,
    Region Region,
    double Latitude,
    double Longitude,
    int? Elevation = null);
