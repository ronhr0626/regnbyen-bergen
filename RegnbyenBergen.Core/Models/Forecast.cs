using System.Collections.Generic;

namespace RegnbyenBergen.Models;

// Everything on the detail page for one place: next 24 hours and next 7 days.
public record Forecast(
    IReadOnlyList<HourlyForecast> Hours,
    IReadOnlyList<DailyForecast> Days);
