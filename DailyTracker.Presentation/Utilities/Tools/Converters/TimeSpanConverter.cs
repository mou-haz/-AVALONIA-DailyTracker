namespace DailyTracker;

public sealed class TimeSpanConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (targetType == value?.GetType())
        {
            return value;
        }

        return value;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (targetType == value?.GetType())
        {
            return value;
        }

        return value;
    }
}
