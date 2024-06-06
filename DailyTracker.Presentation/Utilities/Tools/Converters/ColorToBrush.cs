using Color = System.Drawing.Color;

namespace DailyTracker;

public sealed class ColorToBrushConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is not Color _color)
        {
            return value;
        }

        return new SolidColorBrush(Avalonia.Media.Color.FromArgb(_color.A, _color.R, _color.G, _color.B));
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
}
