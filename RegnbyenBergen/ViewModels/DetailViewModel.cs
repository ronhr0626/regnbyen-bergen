using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RegnbyenBergen.Models;
using RegnbyenBergen.Services;

namespace RegnbyenBergen.ViewModels;

// The detail page for one place: current weather on top, then 24 hours or 7 days.
public partial class DetailViewModel : ViewModelBase
{
    private readonly WeatherService _weather;
    private readonly Action _close;

    public LocationWeather Place { get; }

    public ObservableCollection<HourlyForecast> Hours { get; } = new();
    public ObservableCollection<DailyForecast> Days { get; } = new();

    [ObservableProperty]
    public partial string Status { get; set; } = "Henter varsel...";

    // false = 24-hour list, true = 7-day list.
    // NotifyPropertyChangedFor: when ShowWeek changes, the screen also re-reads the texts below.
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Heading), nameof(ToggleText))]
    public partial bool ShowWeek { get; set; }

    public string Heading => ShowWeek ? "Neste 7 dager" : "Neste 24 timer";
    public string ToggleText => ShowWeek ? "Vis 24 timer" : "Vis 7-dagersvarsel";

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
            var forecast = await _weather.GetForecastAsync(Place.Location);

            Hours.Clear();
            foreach (var hour in forecast.Hours)
                Hours.Add(hour);

            Days.Clear();
            foreach (var day in forecast.Days)
                Days.Add(day);

            Status = "";
        }
        catch (Exception ex)
        {
            Status = $"Feil: {ex.Message}";
        }
    }

    [RelayCommand]
    private void ToggleWeek() => ShowWeek = !ShowWeek;

    [RelayCommand]
    private void Back() => _close();
}
