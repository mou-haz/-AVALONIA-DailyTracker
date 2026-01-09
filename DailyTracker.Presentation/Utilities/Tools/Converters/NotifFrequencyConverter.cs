using DailyTracker.Base.Domain.Enums.Notification.Frequency;

namespace DailyTracker;

public sealed class NotifFrequencyConverter : IValueConverter
{
    private readonly SolidColorBrush YearlyColor = new(Colors.DarkRed);
    private readonly SolidColorBrush MonthlyColor = new(Colors.Red);
    private readonly SolidColorBrush WeeklyColor = new(Colors.Green);
    private readonly SolidColorBrush DailyColor = new(Colors.DarkGreen);
    private readonly SolidColorBrush OtherColor = new(Colors.DarkGray);

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {

        if (!(value is BaseNotificationFrequency))
        {
            return value;
        }

        if (targetType == typeof(Brush))
        {
            return value switch
            {
                _ when value.Equals(BaseNotificationFrequency.Yearly) => YearlyColor,
                _ when value.Equals(BaseNotificationFrequency.Monthly) => MonthlyColor,
                _ when value.Equals(BaseNotificationFrequency.Weekly) => WeeklyColor,
                _ when value.Equals(BaseNotificationFrequency.Daily) => DailyColor,
                _ when value.Equals(BaseNotificationFrequency.Hourly) => OtherColor,
                _ => OtherColor
            };
        }

        return value;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
}
