using System.Drawing;
using Color = System.Drawing.Color;

namespace DailyTracker;

internal sealed class ColorArrayToVerticalLinearBrushConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo language)
    {
        if (value is IEnumerable<Color> enumerable)
        {
            value = enumerable.AsArray();
        }

        if (value is not ICollection<Color> color)
        {
            return value;
        }

        var start = new RelativePoint(0, 0.5, RelativeUnit.Relative);
        var end = new RelativePoint(1, 0.5, RelativeUnit.Relative);

        var result = new LinearGradientBrush
        {
            StartPoint = start,
            EndPoint = end,
        };

        var counter = 1d;
        foreach (var _color in color)
        {
            var offset = counter++ / (color.Count + 1);
            result.GradientStops.Add(
                new GradientStop()
                {
                    Offset = offset,
                    Color = Avalonia.Media.Color.FromArgb(_color.A, _color.R, _color.G, _color.B)
                });
        }

        return result;
    }
    
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo language)
    {
        throw new NotImplementedException();
    }
}