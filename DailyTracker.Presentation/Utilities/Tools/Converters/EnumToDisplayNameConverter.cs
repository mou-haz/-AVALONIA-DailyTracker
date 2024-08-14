using DailyTracker.Base.Domain.Common.Extensions;

namespace DailyTracker;

public sealed class EnumToDisplayNameConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is Enum @enum)
        {
            return @enum.GetDisplayName();
        }
        else
        {
            return value.ToString();
        }
    }
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
}
