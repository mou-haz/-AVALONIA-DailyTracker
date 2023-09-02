namespace DailyTracker;

public sealed class EnumToIntConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value != null && value.GetType().IsEnum)
        {
            return System.Convert.ChangeType(value, typeof(int));
        }
        else
        {
            return value;
        }
    }
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (targetType.IsEnum && value is int intValue)
        {
            if (intValue < 0)
            {
                intValue = 0;
            }

            return targetType.GetEnumValues().GetValue(intValue);
        }
        else
        {
            return value;
        }
    }
}
