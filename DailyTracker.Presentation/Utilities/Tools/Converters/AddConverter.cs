namespace DailyTracker;

public sealed class AddConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var result = double.TryParse(value.ToString(), out var Int)
            ? double.TryParse(parameter.ToString(), out var AddValue) ? Int + AddValue : (object)Int
            : value;

        if (result is not double)
        {
            return result;
        }

        if (targetType == typeof(string))
        {
            return result.ToString();
        }

        return result;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
