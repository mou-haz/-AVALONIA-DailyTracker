using DailyTracker.Base.Domain.Enums.Notification.Repeat;

namespace DailyTracker;

public sealed class NotifRepeatConverter : IValueConverter
{
    private readonly SolidColorBrush LimitColor = new(Colors.Red);
    private readonly SolidColorBrush PermColor = new(Colors.Green);
    private readonly SolidColorBrush OtherColor = new(Colors.DarkGray);

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {

        if (value is not BaseNotificationRepeat notRepeat)
        {
            return value;
        }

        if (targetType == typeof(Brush))
        {
            return notRepeat switch
            {
                var e when e.Equals(BaseNotificationRepeat.Continuous) => PermColor,
                _/*var e when e.Equals(NotificationRepeat.)*/ => LimitColor,
                //_ => OtherColor
            };
        }
        return OtherColor;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
}
