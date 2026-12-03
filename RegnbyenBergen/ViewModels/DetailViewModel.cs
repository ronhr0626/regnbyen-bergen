using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RegnbyenBergen.Models;
using RegnbyenBergen.Services;

namespace RegnbyenBergen.ViewModels;

// The detail page for one place: current weather on top, then 24 hours.
public partial class DetailViewModel : ViewModelBase
{
    private readonly WeatherService _weather;
    private readonly Action _close;

    public LocationWeather Place { get; }

    public ObservableCollection<HourlyForecast> Hours { get; } = new();

    [ObservableProperty]
    public partial string Status { get; set; } = "Henter timevarsel...";

    // close = what to do when the user taps "back" (MainViewModel decides).
    public DetailViewModel(LocationWeather place, WeatherService weather, Action close)
    {
        Place = place;
        _weather = weather;
        _close = close;
        _ = LoadAsync();
    }

    private async Task LoadAsync()
    {
        try
        {
            var hours = await _weather.GetHourlyAsync(Place.Location);

            Hours.Clear();
            foreach (var hour in hours)
                Hours.Add(hour);

            Status = "Neste 24 timer";
        }
        catch (Exception ex)
        {
            Status = $"Feil: {ex.Message}";
        }
    }

    [RelayCommand]
    private void Back() => _close();
}
