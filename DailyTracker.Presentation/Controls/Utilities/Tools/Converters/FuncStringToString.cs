namespace DailyTracker;
internal sealed class FuncStringToString : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is Func<string> stringFunc)
        {
            return stringFunc();
        }
        
        return value!;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) => throw new NotImplementedException();
}