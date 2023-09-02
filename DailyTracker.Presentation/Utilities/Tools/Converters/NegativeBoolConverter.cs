namespace DailyTracker;

public sealed class NegativeBoolConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is bool)
        {
            return !(value as bool?).Value;
        }

        return value;
    }
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is bool)
        {
            return !(value as bool?).Value;
        }

        return value;
    }
}
