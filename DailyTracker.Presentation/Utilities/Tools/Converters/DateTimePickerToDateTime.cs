namespace DailyTracker;

public sealed class DateTimePickerToDateTime : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is DateTime dateTime)
        {
            if (targetType == typeof(DateTimeOffset))
            {
                return new DateTimeOffset(dateTime);
            }
            else if (targetType == typeof(TimeSpan))
            {
                return new TimeSpan(dateTime.Hour, dateTime.Minute, dateTime.Second);
            }
        }

        return value;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value;
    }
}
