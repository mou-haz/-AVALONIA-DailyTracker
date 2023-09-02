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
                var e when e.Equals(NotificationFrequency.Yearly) => YearlyColor,
                var e when e.Equals(NotificationFrequency.Monthly) => MonthlyColor,
                var e when e.Equals(NotificationFrequency.Weekly) => WeeklyColor,
                var e when e.Equals(NotificationFrequency.Daily) => DailyColor,
                var e when e.Equals(NotificationFrequency.Other) => OtherColor,
                _ => OtherColor
            };
        }

        return value;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
