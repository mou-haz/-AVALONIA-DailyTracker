using DailyTracker.Base.Application.Services.LoginService.LoginArguments;

namespace DailyTracker;

internal sealed class PasswordToLoginArgs : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is string _stringPassword)
        {
            return new DefaultLoginArgument(_stringPassword);
        }
        return new DefaultLoginArgument("");
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
}