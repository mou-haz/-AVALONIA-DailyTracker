using DailyTracker.Base.Domain.Common.Extensions;

namespace DailyTracker;

internal class TargetTypeAsserterConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value?.GetType().IsAssignableTo(targetType) ?? false)
        {
            return value;
        }

        return targetType.CanAcceptNull() ? null : Activator.CreateInstance(targetType);
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value?.GetType().IsAssignableTo(targetType) ?? false)
        {
            return value;
        }

        return targetType.CanAcceptNull() ? null : Activator.CreateInstance(targetType);
    }
}