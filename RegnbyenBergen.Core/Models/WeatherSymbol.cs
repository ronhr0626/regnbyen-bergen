namespace RegnbyenBergen.Models;

// Turns Open-Meteo's weather code (WMO standard) into an icon name and a Norwegian text.
// Icon names match the PNG files in RegnbyenBergen/Assets/Weather (MET Norway weathericons, MIT).
// Codes: https://open-meteo.com/en/docs (section "WMO Weather interpretation codes")
public static class WeatherSymbol
{
    public static (string Icon, string Text) From(int code, bool isDay)
    {
        // Some icons have a day and a night version, e.g. "fair_day" / "fair_night".
        string dn(string name) => name + (isDay ? "_day" : "_night");

        return code switch
        {
            0        => (dn("clearsky"), "Klart"),
            1        => (dn("fair"), "Lettskyet"),
            2        => (dn("partlycloudy"), "Delvis skyet"),
            3        => ("cloudy", "Skyet"),
            45 or 48 => ("fog", "Tåke"),
            51 or 53 => ("lightrain", "Yr"),
            55       => ("rain", "Kraftig yr"),
            56 or 57 => ("lightsleet", "Underkjølt yr"),
            61       => ("lightrain", "Lett regn"),
            63       => ("rain", "Regn"),
            65       => ("heavyrain", "Kraftig regn"),
            66       => ("lightsleet", "Lett sludd"),
            67       => ("sleet", "Sludd"),
            71 or 77 => ("lightsnow", "Lett snø"),
            73       => ("snow", "Snø"),
            75       => ("heavysnow", "Kraftig snø"),
            80       => (dn("lightrainshowers"), "Lette regnbyger"),
            81       => (dn("rainshowers"), "Regnbyger"),
            82       => (dn("heavyrainshowers"), "Kraftige regnbyger"),
            85       => (dn("snowshowers"), "Snøbyger"),
            86       => (dn("heavysnowshowers"), "Kraftige snøbyger"),
            95       => ("rainandthunder", "Torden"),
            96 or 99 => ("heavyrainandthunder", "Kraftig torden"),
            _        => ("cloudy", "Ukjent")
        };
    }
}
