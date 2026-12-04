using System.Collections.Generic;

namespace RegnbyenBergen.Models;

// Fixed list of places. Within each region: sorted by distance from Minde.
// Mountains: the 7 from Bergen Turlag's 7-fjellstur (coordinates from Kartverket,
// heights from Bergen kommune). Fløyen is the funicular top station (320 moh).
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
        new("Søreide",          Region.Bergen, 60.3156, 5.2706),
        new("Lagunen",          Region.Bergen, 60.2971, 5.3306),
        new("Arna",             Region.Bergen, 60.4177, 5.4709),
        new("Flesland",         Region.Bergen, 60.2923, 5.2221),
        new("Åsane",            Region.Bergen, 60.4712, 5.3275),
        new("Tysse (Samnanger)", Region.Bergen, 60.3740, 5.7596),

        // Fjell (the 7 mountains)
        new("Løvstakken",       Region.Fjell,  60.3609, 5.3191, Elevation: 477),
        new("Ulriken",          Region.Fjell,  60.3775, 5.3870, Elevation: 643),
        new("Damsgårdsfjellet", Region.Fjell,  60.3749, 5.2928, Elevation: 317),
        new("Fløyen",           Region.Fjell,  60.3946, 5.3426, Elevation: 320),
        new("Sandviksfjellet",  Region.Fjell,  60.4095, 5.3406, Elevation: 417),
        new("Rundemanen",       Region.Fjell,  60.4112, 5.3613, Elevation: 568),
        new("Lyderhorn",        Region.Fjell,  60.3739, 5.2420, Elevation: 396),

        // Vest
        new("Sotrabrua",        Region.Vest,   60.3726, 5.1575),
        new("Straume",          Region.Vest,   60.3613, 5.1220),
        new("Ågotnes",          Region.Vest,   60.4031, 5.0193),
        new("Tjeldstø",         Region.Vest,   60.5962, 4.8445),
        new("Hellesøy",         Region.Vest,   60.6607, 4.7874),

        // Nord (coordinates from Kartverket)
        new("Askøy",            Region.Nord,   60.4084, 5.2276),
        new("Hauglandshella",   Region.Nord,   60.4461, 5.1554),
        new("Lonevåg",          Region.Nord,   60.5256, 5.4956),
        new("Knarvik",          Region.Nord,   60.5453, 5.2821),
        new("Manger",           Region.Nord,   60.6414, 5.0414),
        new("Lindås",           Region.Nord,   60.7364, 5.1610),
        new("Mongstad",         Region.Nord,   60.8177, 5.0310),
        new("Sævrøy ferjekai",  Region.Nord,   60.7885, 4.8304),
        new("Hellisøy fyr",     Region.Nord,   60.7521, 4.7107),
        new("Fedje ferjekai",   Region.Nord,   60.7823, 4.7144),

        // Sør (coordinates from Kartverket)
        new("Hjellestad",       Region.Sør,    60.2570, 5.2447),
        new("Os",               Region.Sør,    60.1846, 5.4691),
        new("Klokkarvik",       Region.Sør,    60.2247, 5.1509),
        new("Storebø (Austevoll)", Region.Sør, 60.0929, 5.2318),
    };
}
