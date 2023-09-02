namespace DailyTracker;

public sealed class LogTypeConverter : IValueConverter
{
    private readonly SolidColorBrush InformationColor = new(Colors.Navy);
    private readonly SolidColorBrush WarningColor = new(Colors.Gold);
    private readonly SolidColorBrush ErrorColor = new(Colors.IndianRed);

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (targetType == typeof(String))
        {
            if (value is LogType logType)
            {
                switch (logType)
                {
                    case LogType.Information:
                        return Char.ConvertFromUtf32(0xE946).ToString();
                    case LogType.Warning:
                        return Char.ConvertFromUtf32(0xE814).ToString();
                    case LogType.Error:
                        return Char.ConvertFromUtf32(0xEB90).ToString();
                }
            }
            return Char.ConvertFromUtf32(0xE946).ToString();
        }

        if (targetType == typeof(Brush))
        {
            if (value is LogType logType)
            {
                switch (logType)
                {
                    case LogType.Information:
                        return InformationColor;
                    case LogType.Warning:
                        return WarningColor;
                    case LogType.Error:
                        return ErrorColor;
                }
            }
            return InformationColor;
        }

        return value;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
