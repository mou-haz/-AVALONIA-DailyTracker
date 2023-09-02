namespace DailyTracker;

public sealed class NullDateTimeConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is not DateTime dateTime)
        {
            return null;
        }

        if (dateTime == default)
        {
            return null;
        }

        return dateTime;
    }
}
