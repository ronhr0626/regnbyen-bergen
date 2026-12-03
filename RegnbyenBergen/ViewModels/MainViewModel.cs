using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using RegnbyenBergen.Models;
using RegnbyenBergen.Services;

namespace RegnbyenBergen.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly WeatherService _weather = new();

    // Small status line under the title.
    [ObservableProperty]
    public partial string Status { get; set; } = "Henter vær...";

    // The list on screen. ObservableCollection tells the view when rows are added.
    public ObservableCollection<LocationWeather> Places { get; } = new();

    public MainViewModel()
    {
        _ = LoadAsync();
    }

    private async Task LoadAsync()
    {
        try
        {
            var result = await _weather.GetTemperaturesAsync(Locations.All);

            Places.Clear();
            foreach (var place in result)
                Places.Add(place);

            Status = $"Oppdatert kl. {DateTime.Now:HH:mm}";
        }
        catch (Exception ex)
        {
            Status = $"Feil: {ex.Message}";
        }
    }
}