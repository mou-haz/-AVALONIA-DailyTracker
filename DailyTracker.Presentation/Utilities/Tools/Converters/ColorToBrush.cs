using Avalonia.Media.Immutable;

namespace DailyTracker;

public sealed class ColorToBrushConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value switch
        {
            System.Drawing.Color _color => new ImmutableSolidColorBrush(Color.FromArgb(_color.A, _color.R, _color.G, _color.B)),
            Color _color2 => new ImmutableSolidColorBrush(Color.FromArgb(_color2.A, _color2.R, _color2.G, _color2.B)),
            _ => value
        };
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
}
