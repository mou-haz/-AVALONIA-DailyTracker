namespace DailyTracker;

public sealed class ListModelToObjectConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value?.GetType().IsCollectible ?? false)
        {
            return value;
        }
        return new List<object>();
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value?.GetType().IsCollectible ?? false)
        {
            return value;
        }
        return new List<object>();
    }
}
