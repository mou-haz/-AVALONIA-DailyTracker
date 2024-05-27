namespace DailyTracker;

internal sealed class ToNullConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) => new();

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => default;
}
