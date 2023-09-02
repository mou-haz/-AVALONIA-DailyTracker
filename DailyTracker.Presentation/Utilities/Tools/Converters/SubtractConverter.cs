namespace DailyTracker;

public sealed class SubtractConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (double.TryParse(value.ToString(), out double Int))
        {
            if (double.TryParse(parameter.ToString(), out double SubValue))
            {
                return Int - SubValue;
            }

            return Int;
        }
        return value;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
