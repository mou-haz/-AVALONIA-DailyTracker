namespace DailyTracker;

public sealed class NotifStateConverter : IValueConverter
{
    private readonly SolidColorBrush Warning = new(Colors.Red);
    private readonly SolidColorBrush Good = new(Colors.Green);
    private readonly SolidColorBrush Alert = new(Colors.Yellow);
    private readonly SolidColorBrush AlertWarning = new(Colors.OrangeRed);
    private readonly SolidColorBrush Information = new(Colors.DarkGray);

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (!(value is NotificationState))
        {
            return value;
        }

        if (targetType == typeof(Brush))
        {
            return value switch
            {
                var e when e.Equals(NotificationState.Good) => Good,
                var e when e.Equals(NotificationState.Warning) => Warning,
                var e when e.Equals(NotificationState.Alert) => Alert,
                var e when e.Equals(NotificationState.WarningAndAlert) => AlertWarning,
                _ => Information
            };
        }

        return value;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
