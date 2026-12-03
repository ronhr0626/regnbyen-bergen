using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RegnbyenBergen.Models;
using RegnbyenBergen.Services;

namespace RegnbyenBergen.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly WeatherService _weather = new(new OpenMeteoClient(), TimeProvider.System);

    [ObservableProperty]
    public partial string Status { get; set; } = "Henter vær...";

    // Which tab is open (0 = Bergen). Kept when we refresh.
    [ObservableProperty]
    public partial int SelectedTab { get; set; }

    // One entry per tab: Bergen, Fjell, Vest, Nord.
    public ObservableCollection<RegionGroup> Groups { get; } = new();

    public MainViewModel()
    {
        _ = RefreshAsync();
    }

    // [RelayCommand] creates "RefreshCommand" that the button binds to.
    [RelayCommand]
    private async Task RefreshAsync()
    {
        try
        {
            var result = await _weather.GetAsync(Locations.All);

            // Rebuilding the tabs resets the selection, so remember it first.
            var tab = Math.Max(SelectedTab, 0);
            Groups.Clear();
            foreach (var group in RegionGroup.FromPlaces(result.Places))
                Groups.Add(group);
            SelectedTab = tab;

            var fetched = result.FetchedAt.ToLocalTime();
            var next = result.NextAllowed.ToLocalTime();

            Status = result.FromCache
                ? $"Oppdatert kl. {fetched:HH:mm}. Ny oppdatering tidligst kl. {next:HH:mm}"
                : $"Oppdatert kl. {fetched:HH:mm}";
        }
        catch (Exception ex)
        {
            Status = $"Feil: {ex.Message}";
        }
    }
}
