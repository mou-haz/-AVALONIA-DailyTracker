using DailyTracker.Base.Application.UtilityRecords.DashboardUtitlityRecords;

namespace DailyTracker;

public sealed class DashboardLabelToStringConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is not DashboardLabelValue labelValue)
        {
            return null;
        }

        return labelValue.CommentValue switch
        {
            > 0 => $"  {Math.Abs(labelValue.CommentValue).ToString("P")} عن المتوسط",
            < 0 => $" {Math.Abs(labelValue.CommentValue).ToString("P")} عن المتوسط",
            _ => $" لا تغير عن المتوسط"
        };
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
}
