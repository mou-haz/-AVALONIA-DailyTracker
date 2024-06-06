using DailyTracker.Base.Application.UtilityRecords.Enums;

namespace DailyTracker;

internal sealed class MessageTypeToBackColorConverter : IValueConverter
{
    private readonly SolidColorBrush _informationColor = new(Colors.Gray);
    //private readonly SolidColorBrush WarningColor = new(Windows.UI.Color.FromArgb(255, 255, 219, 88));//#FFFFDB58
    private readonly SolidColorBrush _warningColor = new(Color.FromArgb(255, 252, 255, 0));//#FFFFDB58//#FFFCE100
    private readonly SolidColorBrush _errorColor = new(Colors.IndianRed);
    private readonly SolidColorBrush _goodColor = new(Colors.Green);

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value switch
        {
            MessageType.Warning => _warningColor,
            MessageType.Error => _errorColor,
            MessageType.Information => _informationColor,
            MessageType.Good => _goodColor,
            _ => _informationColor
        };
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException("MessageTypeToBackColorConverter ConvertBack");
    }
}

internal sealed class MessageTypeToForeColorConverter : IValueConverter
{
    private readonly SolidColorBrush _whiteColorBrush = new(Colors.White);
    private readonly SolidColorBrush _blackColorBrush = new(Colors.Black);

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value switch
        {
            MessageType.Warning => _blackColorBrush,
            _ => _whiteColorBrush
        };
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException("MessageTypeToForeColorConverter ConvertBack");
    }
}