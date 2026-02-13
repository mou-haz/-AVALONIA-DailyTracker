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

        if (!(value is NotificationFrequency))
        {
            return value;
        }

        if (targetType == typeof(Brush))
        {
            return value switch
            {
                _ when value.Equals(NotificationFrequency.Yearly) => YearlyColor,
                _ when value.Equals(NotificationFrequency.Monthly) => MonthlyColor,
                _ when value.Equals(NotificationFrequency.Weekly) => WeeklyColor,
                _ when value.Equals(NotificationFrequency.Daily) => DailyColor,
                _ when value.Equals(NotificationFrequency.Hourly) => OtherColor,
                _ => OtherColor
            };
        }

        return value;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
}
