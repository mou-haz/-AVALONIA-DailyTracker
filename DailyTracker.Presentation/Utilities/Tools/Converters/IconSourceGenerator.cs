using Avalonia.Media.Imaging;
using DailyTracker.Application.Common.Helpers;
using DailyTracker.Base.Application.Utilities.IconHelpers;

namespace DailyTracker;

internal class IconSourceGenerator : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var _result = value switch
        {
            FontIconVariant _fontIcon => new FontIconSource
            {
                Glyph = char.ConvertFromUtf32(_fontIcon.Glyph),
                FontSize = _fontIcon.FontSize,
                FontFamily = new FontFamily("avares://DailyTracker/Assets/Fonts/SegoeIcons.ttf#Segoe Fluent Icons")
            },
            PathIconVariant _pathIcon => new PathIconSource
            {
                Data = Geometry.Parse(_pathIcon.Data)
            },
            ImageResourceIconVariant _imageResource => HandleImageResourceIconVariant(_imageResource),
            _ => null
        };

        return _result;

        static IconSource HandleImageResourceIconVariant(ImageResourceIconVariant _imageResource)
        {
            if (Uri.TryCreate($@"avares:///{_imageResource.UriPath.Replace('\\', '/')}", UriKind.RelativeOrAbsolute,
                    out var _adjustedUri))
            {
                return new BitmapIconSource { UriSource = _adjustedUri };
            }

            try
            {
                var _image = ResourceFileLocator.GetResource(_imageResource.UriPath.Replace('\\', '.'),
                    _imageResource.ResourceAssembly);

                var _source = new ImageIconSource
                {
                    Source = WriteableBitmap.Decode(_image)
                };

                return _source;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotImplementedException();
}