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
    public void FromPlaces_MakesFourTabsInRightOrder()
    {
        var groups = RegionGroup.FromPlaces(Places);

        Assert.Equal(new[] { "Bergen", "Fjell", "Vest", "Nord" }, groups.Select(g => g.Name));
    }

    [Fact]
    public void FromPlaces_PutsRightNumberOfPlacesInEachTab()
    {
        var groups = RegionGroup.FromPlaces(Places);

        Assert.Equal(11, groups[0].Places.Count); // Bergen
        Assert.Equal(2, groups[1].Places.Count);  // Fjell
        Assert.Equal(5, groups[2].Places.Count);  // Vest
        Assert.Equal(5, groups[3].Places.Count);  // Nord
    }

    [Fact]
    public void FromPlaces_KeepsMindeFirstInBergen()
    {
        var groups = RegionGroup.FromPlaces(Places);

        Assert.Equal("Minde", groups[0].Places[0].Location.Name);
    }

    [Fact]
    public void OnlyMountainsHaveElevation()
    {
        var withElevation = Locations.All.Where(l => l.Elevation is not null).Select(l => l.Name);

        Assert.Equal(new[] { "Ulriken", "Fløyen" }, withElevation);
    }
}
