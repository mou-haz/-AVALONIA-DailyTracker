namespace DailyTracker;

internal sealed class NonnullToGridLengthConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo language)
    {
        if (value is null)
        {
            return new GridLength(0);
        }

        return GridLength.Parse(parameter.ToString());
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo language)
    {
        throw new NotImplementedException();
    }
}