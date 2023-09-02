namespace DailyTracker;

public sealed class DatetimeToStringConverter : IValueConverter
{
    public object Convert(object value, Type targetType,
        object parameter, CultureInfo culture)
    {
        if (double.TryParse(value?.ToString() ?? "", out double minutes))
        {
            var t = value.GetType();

            if (double.IsNaN(minutes))
            {
                minutes = 0;
            }

            return new TimeConverterService().GetString(minutes);
        }
        else
        {
            return value;
        }
    }

    // ConvertBack is not implemented for a OneWay binding.
    public object ConvertBack(object value, Type targetType,
        object parameter, CultureInfo culture)
    {
        if (value is string StringValue)
        {
            return new TimeConverterService().GetMinutes(StringValue);
        }
        return value;
    }
}
