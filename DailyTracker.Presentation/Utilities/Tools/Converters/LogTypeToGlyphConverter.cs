namespace DailyTracker;

public sealed class LogTypeToGlyphConverter : IValueConverter
{
    private readonly SolidColorBrush InformationColor = new(Colors.Navy);
    private readonly SolidColorBrush WarningColor = new(Colors.Gold);
    private readonly SolidColorBrush ErrorColor = new(Colors.IndianRed);

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value switch
        {
            LogType.Information => char.ConvertFromUtf32(0xE946),
            LogType.Warning => char.ConvertFromUtf32(0xE814),
            LogType.Error => char.ConvertFromUtf32(0xEB90),
            _ => char.ConvertFromUtf32(0xE946)
        };
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
}