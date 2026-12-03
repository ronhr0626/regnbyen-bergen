namespace RegnbyenBergen.Models;

// A place we can show weather for. Latitude/Longitude are sent to Open-Meteo.
public record Location(string Name, double Latitude, double Longitude);