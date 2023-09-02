namespace DailyTracker;

public sealed class NameToColorConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var color = Colors.Black;

        if (value != null)
        {
            var hash = value.GetHashCode();

            var rnd = new Random(hash);

            //color = Color.FromArgb(255, (byte)rnd.Next(22, 222), (byte)rnd.Next(22, 222), (byte)rnd.Next(22, 222));
            color = Color.FromArgb(255, (byte)rnd.Next(64, 192), (byte)rnd.Next(64, 192), (byte)rnd.Next(64, 192));
        }

        return new SolidColorBrush(color);
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
