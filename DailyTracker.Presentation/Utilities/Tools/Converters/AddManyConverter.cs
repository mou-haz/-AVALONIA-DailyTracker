namespace DailyTracker;

internal sealed class AddManyConverter : IMultiValueConverter
{
    public object? Convert(IList<object?> values, Type targetType, object? parameter, CultureInfo culture)
    {
        double sum = 0;

        foreach (var value in values)
        {
            if (value is null || value == AvaloniaProperty.UnsetValue)
            {
                continue;
            }

            try
            {
                sum += System.Convert.ToDouble(value, culture);
            }
            catch (InvalidCastException)
            {
                // Ignore non-numeric values
            }
            catch (Exception)
            {
               Debug.WriteLine("[AddManyConverter] Cannot convert " + value + " to double");
            }
        }

        if (targetType == typeof(string))
        {
            return sum.ToString("0.##");
        }
        
        return sum;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}