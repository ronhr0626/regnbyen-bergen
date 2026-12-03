using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using RegnbyenBergen.Models;
using RegnbyenBergen.Services;

namespace RegnbyenBergen.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly WeatherService _weather = new();

    // The view shows this text. [ObservableProperty] tells the screen to update when it changes.
    [ObservableProperty]
    public partial string Greeting { get; set; } = "Henter vær...";

    public MainViewModel()
    {
        // Start loading without blocking the constructor ("fire and forget").
        _ = LoadAsync();
    }

    private async Task LoadAsync()
    {
        var minde = Locations.All[0]; // Minde is first in the list

        try
        {
            var temperature = await _weather.GetTemperatureAsync(minde);
            Greeting = $"{minde.Name}: {temperature:0.0} °C";
        }
        catch (Exception ex)
        {
            // No internet, wrong URL etc. Show the error instead of crashing.
            Greeting = $"Feil: {ex.Message}";
        }
    }
}