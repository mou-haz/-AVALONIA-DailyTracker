namespace DailyTracker;

internal class DoubleDecimalConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is double decValue)
        {
            return (decimal)decValue;
        }

        return value;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is decimal decValue)
        {
            return (double)decValue;
        }

        return value;
    }
}