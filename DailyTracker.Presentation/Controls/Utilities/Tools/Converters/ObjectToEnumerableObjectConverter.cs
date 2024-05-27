namespace DailyTracker;

internal sealed class ObjectToEnumerableObjectConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value is null ? value : (new[] { value });
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is IEnumerable _enumerable)
        {
            return _enumerable.Cast<object>().FirstOrDefault();
        }

        return value;
    }
}

