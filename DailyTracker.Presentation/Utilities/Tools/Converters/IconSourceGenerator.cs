namespace DailyTracker;
internal class IconSourceGenerator : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not Base.Application.IconSource _iconSource)
        {
            return null;
        }

        if (_iconSource.Glyph is not null)
        {
            return new FontIconSource() { Glyph = char.ConvertFromUtf32(_iconSource.Glyph.Value) };
        }

        if (_iconSource.UriSource is not null)
        {
            return null;
            //return new BitmapIconSource() { UriSource = _iconSource.UriSource };
        }

        return null;
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}
