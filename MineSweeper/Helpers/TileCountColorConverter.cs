using Avalonia;
using Avalonia.Data.Converters;
using Avalonia.Media;
using System;
using System.Globalization;

namespace MineSweeper.Helpers;

internal class TileCountColorConverter : IValueConverter
{
    public static TileCountColorConverter Instance { get; } = new();

    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is int number)
        {
            var color = number switch
            {
                0 => Colors.Transparent,
                1 => Colors.Blue,
                2 => Colors.Green,
                3 => Colors.Red,
                4 => Color.FromRgb(0x00, 0x00, 0x7f),
                5 => Color.FromRgb(0x7f, 0x00, 0x00),
                6 => Color.FromRgb(0x00, 0x7f, 0x7f),
                7 => Colors.Black,
                _ => Colors.Transparent
            };
            return new SolidColorBrush(color);
        }
        return AvaloniaProperty.UnsetValue;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
