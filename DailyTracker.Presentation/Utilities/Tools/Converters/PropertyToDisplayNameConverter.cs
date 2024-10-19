using DailyTracker.Base.Domain.Attributes;

namespace DailyTracker;

public sealed class PropertyToDisplayNameConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is MemberInfo member)
        {
            return member.GetPropertyDisplayName();
        }
        return value;
    } 

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
}
