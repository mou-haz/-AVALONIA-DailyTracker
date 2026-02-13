using DailyTracker.Base.Application.Messages.Status;

namespace DailyTracker;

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