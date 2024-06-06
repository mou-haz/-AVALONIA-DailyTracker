using DailyTracker.Base.Application.UtilityRecords.DashboardUtitlityRecords;

namespace DailyTracker;

public sealed class DashboardLabelToBrushConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is not DashboardLabelValue labelValue)
        {
            return null;
        }

        return labelValue.CommentValue switch
        {
            > 0 => new SolidColorBrush(Colors.Green),
            < 0 => new SolidColorBrush(Colors.Red),
            _ => new SolidColorBrush(Colors.AntiqueWhite)
        };
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
}
