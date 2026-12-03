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
    // Real data from Open-Meteo, real clock, and the last result saved to a file.
    private readonly WeatherService _weather = new(
        new OpenMeteoClient(),
        TimeProvider.System,
        new FileWeatherCache(FileWeatherCache.DefaultPath));

    [ObservableProperty]
    public partial string Status { get; set; } = "Henter vær...";

    // Which tab is open (0 = Bergen). Kept when we refresh.
    [ObservableProperty]
    public partial int SelectedTab { get; set; }

    // The open detail page, or null when the list is shown.
    [ObservableProperty]
    public partial DetailViewModel? Detail { get; set; }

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

            Status = result switch
            {
                { Offline: true }   => $"Ingen nett. Viser data fra kl. {fetched:HH:mm}",
                { FromCache: true } => $"Oppdatert kl. {fetched:HH:mm}. Ny oppdatering tidligst kl. {next:HH:mm}",
                _                   => $"Oppdatert kl. {fetched:HH:mm}"
            };
        }
        catch (Exception ex)
        {
            Status = $"Feil: {ex.Message}";
        }
    }

    // Tapping a row opens the detail page. "Back" sets Detail to null again.
    [RelayCommand]
    private void ShowDetail(LocationWeather place)
    {
        Detail = new DetailViewModel(place, _weather, close: () => Detail = null);
    }
}
