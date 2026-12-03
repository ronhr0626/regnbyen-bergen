using System.Linq;
using RegnbyenBergen.Models;
using Xunit;

namespace RegnbyenBergen.Tests;

public class RegionGroupTests
{
    // Same weather everywhere. We only test the grouping here.
    private static readonly LocationWeather[] Places = Locations.All
        .Select(l => new LocationWeather(l, 5.0, 3.0, 0.0, WeatherCode: 3, IsDay: true))
        .ToArray();

    [Fact]
    public void FromPlaces_MakesFiveTabsInRightOrder()
    {
        var groups = RegionGroup.FromPlaces(Places);

        Assert.Equal(new[] { "Bergen", "Fjell", "Vest", "Nord", "Sør" }, groups.Select(g => g.Name));
    }

    [Fact]
    public void FromPlaces_PutsRightNumberOfPlacesInEachTab()
    {
        var groups = RegionGroup.FromPlaces(Places);

        Assert.Equal(12, groups[0].Places.Count); // Bergen
        Assert.Equal(7, groups[1].Places.Count);  // Fjell (the 7 mountains)
        Assert.Equal(5, groups[2].Places.Count);  // Vest
        Assert.Equal(10, groups[3].Places.Count); // Nord
        Assert.Equal(4, groups[4].Places.Count);  // Sør
    }

    [Fact]
    public void FromPlaces_KeepsMindeFirstInBergen()
    {
        var groups = RegionGroup.FromPlaces(Places);

        Assert.Equal("Minde", groups[0].Places[0].Location.Name);
    }

    [Fact]
    public void AllSevenMountainsHaveElevation()
    {
        var withElevation = Locations.All.Where(l => l.Elevation is not null).Select(l => l.Name);

        Assert.Equal(7, withElevation.Count());
    }
}

public class LocationsTests
{
    [Fact]
    public void ThereAre38Places()
    {
        Assert.Equal(38, Locations.All.Count);
    }

    [Fact]
    public void PlaceNamesAreUnique()
    {
        // The hourly cache uses the name as key, so two places must never share a name.
        Assert.Equal(Locations.All.Count, Locations.All.Select(l => l.Name).Distinct().Count());
    }

    [Fact]
    public void OnlyMountainsHaveElevation()
    {
        Assert.All(Locations.All.Where(l => l.Elevation is not null),
                   l => Assert.Equal(Region.Fjell, l.Region));
    }
}
