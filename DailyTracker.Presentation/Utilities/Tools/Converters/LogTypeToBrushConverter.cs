namespace DailyTracker;

public sealed class LogTypeToBrushConverter : IValueConverter
{
    private readonly SolidColorBrush InformationColor = new(Colors.Navy);
    private readonly SolidColorBrush WarningColor = new(Colors.Gold);
    private readonly SolidColorBrush ErrorColor = new(Colors.IndianRed);

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value switch
        {
            LogType.Information => InformationColor,
            LogType.Warning => WarningColor,
            LogType.Error => ErrorColor,
            _ => InformationColor
        };
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
}
