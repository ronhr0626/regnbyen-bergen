using System.Collections.Generic;
using System.Linq;

namespace RegnbyenBergen.Models;

// One tab in the app: a region name and the places in it.
public record RegionGroup(string Name, IReadOnlyList<LocationWeather> Places)
{
    // Splits a flat list into tabs (Bergen, Fjell, Vest, Nord).
    // Order inside each tab is kept as in Locations.All.
    public static List<RegionGroup> FromPlaces(IEnumerable<LocationWeather> places) =>
        places
            .GroupBy(p => p.Location.Region)
            .OrderBy(g => g.Key)
            .Select(g => new RegionGroup(g.Key.ToString(), g.ToList()))
            .ToList();
}
