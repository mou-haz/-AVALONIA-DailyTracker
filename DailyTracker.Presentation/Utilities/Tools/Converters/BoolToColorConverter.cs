namespace DailyTracker;

public sealed class BoolToColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var color = Colors.Black;

        if (value != null && value is bool)
        {
            if ((value as bool?).Value)
            {
                color = Colors.Green;
            }
            else
            {
                color = Colors.Red;
            }
        }

        return new SolidColorBrush(color);
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
