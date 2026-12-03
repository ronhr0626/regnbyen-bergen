using System;
using System.Collections.Generic;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace RegnbyenBergen.Converters;

// Turns an icon name like "rain" into a picture from Assets/Weather/rain.png.
// Pictures are cached, so each PNG is only loaded once.
public class WeatherIconConverter : IValueConverter
{
    private static readonly Dictionary<string, Bitmap> Cache = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not string name)
            return null;

        if (!Cache.TryGetValue(name, out var bitmap))
        {
            var uri = new Uri($"avares://RegnbyenBergen/Assets/Weather/{name}.png");
            bitmap = new Bitmap(AssetLoader.Open(uri));
            Cache[name] = bitmap;
        }

        return bitmap;
    }

    // Not needed: we never convert a picture back to a name.
    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
