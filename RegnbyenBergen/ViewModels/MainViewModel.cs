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

    public ObservableCollection<LocationWeather> Places { get; } = new();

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

            Places.Clear();
            foreach (var place in result.Places)
                Places.Add(place);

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