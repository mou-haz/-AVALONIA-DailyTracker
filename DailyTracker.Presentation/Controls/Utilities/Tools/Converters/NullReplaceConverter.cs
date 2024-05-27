namespace DailyTracker;

public sealed class NullReplaceConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) => value ?? parameter;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => value.Equals(parameter) ? null : value;
}
