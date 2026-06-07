namespace DailyTracker;

internal partial class DecimalDoubleConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo language) =>
        value?.TryGetAsType(out double result) is true ? result : 0d;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo language) =>
        value?.TryGetAsType(out decimal result) is true ? result : 0;
}