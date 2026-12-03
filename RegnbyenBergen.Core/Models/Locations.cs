using System.Collections.Generic;

namespace RegnbyenBergen.Models;

// Fixed list of places. Within each region: sorted by distance from Minde.
public static class Locations
{
    public static readonly IReadOnlyList<Location> All = new List<Location>
    {
        // Bergen
        new("Minde",            Region.Bergen, 60.3638, 5.3500),
        new("Bergen sentrum",   Region.Bergen, 60.3925, 5.3234),
        new("Tveitevannet",     Region.Bergen, 60.3545, 5.3537),
        new("Sletten",          Region.Bergen, 60.3565, 5.3591),
        new("Fyllingsdalen",    Region.Bergen, 60.3489, 5.2911),
        new("Nesttun",          Region.Bergen, 60.3163, 5.3544),
        new("Loddefjord",       Region.Bergen, 60.3688, 5.2261),
        new("Lagunen",          Region.Bergen, 60.2971, 5.3306),
        new("Arna",             Region.Bergen, 60.4177, 5.4709),
        new("Flesland",         Region.Bergen, 60.2923, 5.2221),
        new("Åsane",            Region.Bergen, 60.4712, 5.3275),

        // Fjell (mountains)
        new("Ulriken",          Region.Fjell,  60.3775, 5.3870, Elevation: 643),
        new("Fløyen",           Region.Fjell,  60.3946, 5.3426, Elevation: 320),

        // Vest
        new("Sotrabrua",        Region.Vest,   60.3726, 5.1575),
        new("Straume",          Region.Vest,   60.3613, 5.1220),
        new("Ågotnes",          Region.Vest,   60.4031, 5.0193),
        new("Tjeldstø",         Region.Vest,   60.5962, 4.8445),
        new("Hellesøy",         Region.Vest,   60.6607, 4.7874),

        // Nord
        new("Askøy",            Region.Nord,   60.4084, 5.2276),
        new("Knarvik",          Region.Nord,   60.5453, 5.2821),
        new("Sævrøy ferjekai",  Region.Nord,   60.7885, 4.8304),
        new("Fedje ferjekai",   Region.Nord,   60.7823, 4.7144),
        new("Hellesøy fyr",     Region.Nord,   60.7521, 4.7107),
    };
}
