using DailyTracker.Application.Login;

namespace DailyTracker;

public sealed class LoginStateToIsFailedConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture) => value switch
    {
        LoginStates.Failed => true,
        _ => false
    };

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotImplementedException();
}