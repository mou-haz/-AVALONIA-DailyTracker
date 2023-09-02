namespace DailyTracker;

internal sealed class ToNullConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return new object();
    }
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return default;
    }
}
