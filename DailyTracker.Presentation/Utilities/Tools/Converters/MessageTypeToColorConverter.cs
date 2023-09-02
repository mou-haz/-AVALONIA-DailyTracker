namespace DailyTracker;
internal sealed class MessageTypeToColorConverter : IValueConverter
{
    private readonly SolidColorBrush InformationColor = new(Colors.Gray);
    private readonly SolidColorBrush WarningColor = new(Colors.Gold);
    private readonly SolidColorBrush ErrorColor = new(Colors.IndianRed);
    private readonly SolidColorBrush GoodColor = new(Colors.Green);

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is not MessageType messageType)
        {
            return InformationColor;
        }

        return messageType switch
        {
            MessageType.Warning => WarningColor,
            MessageType.Error => ErrorColor,
            MessageType.Information => InformationColor,
            MessageType.Good => GoodColor,
            _ => InformationColor
        };
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException("MessageTypeToColorConverter ConvertBack");
    }
}