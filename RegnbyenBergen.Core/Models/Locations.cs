using System.Collections.Generic;

namespace RegnbyenBergen.Models;

// Fixed list of places, sorted by distance from Minde.
public static class Locations
{
    public static readonly IReadOnlyList<Location> All = new List<Location>
    {
        // Bergen
        new("Minde",            60.3638, 5.3500),
        new("Bergen sentrum",   60.3925, 5.3234),
        new("Tveitevannet",     60.3545, 5.3537),
        new("Sletten",          60.3565, 5.3591),
        new("Fyllingsdalen",    60.3489, 5.2911),
        new("Nesttun",          60.3163, 5.3544),
        new("Loddefjord",       60.3688, 5.2261),
        new("Lagunen",          60.2971, 5.3306),
        new("Arna",             60.4177, 5.4709),
        new("Flesland",         60.2923, 5.2221),
        new("Åsane",            60.4712, 5.3275),

        // Fjell
        new("Ulriken",          60.3775, 5.3870),
        new("Fløyen",           60.3946, 5.3426),

        // Vest
        new("Sotrabrua",        60.3726, 5.1575),
        new("Straume",          60.3613, 5.1220),
        new("Ågotnes",          60.4031, 5.0193),
        new("Tjeldstø",         60.5962, 4.8445),
        new("Hellesøy",         60.6607, 4.7874),

        // Nord
        new("Askøy",            60.4084, 5.2276),
        new("Knarvik",          60.5453, 5.2821),
        new("Sævrøy ferjekai",  60.7885, 4.8304),
        new("Fedje ferjekai",   60.7823, 4.7144),
        new("Hellesøy fyr",     60.7521, 4.7107),
    };
}