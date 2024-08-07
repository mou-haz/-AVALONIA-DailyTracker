using System.Runtime.CompilerServices;

namespace DailyTracker;

internal sealed class NullableToNonnullableReplaceConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object parameter, CultureInfo culture) => value ?? RuntimeHelpers.GetUninitializedObject(targetType);

    public object ConvertBack(object? value, Type targetType, object parameter, CultureInfo culture) => value ?? RuntimeHelpers.GetUninitializedObject(targetType);
}