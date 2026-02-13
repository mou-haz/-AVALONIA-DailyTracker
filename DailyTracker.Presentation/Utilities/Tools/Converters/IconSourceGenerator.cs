using Avalonia.Media.Imaging;
using Avalonia.Platform;
using DailyTracker.Base.Application.Icons;
using FluentAvalonia.UI.Controls;

namespace DailyTracker;

internal class IconSourceGenerator : IValueConverter
{
    private static readonly FontFamily IconsFont =
        new("avares://DailyTracker/Assets/Fonts/SegoeIcons.ttf#Segoe Fluent Icons");
    
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        var result = GenerateIconFromSource(value);

        return result;
    }

    public static IconSource? GenerateIconFromSource(object? value) => value switch
    {
        FontIconVariant fontIcon => GetFontIcon(fontIcon),
        PathIconVariant pathIcon => new PathIconSource
        {
            Data = Geometry.Parse(pathIcon.Data)
        },
        ImageResourceIconVariant imageResource => HandleImageResourceIconVariant(imageResource),
        _ => null
    };

    private static FontIconSource GetFontIcon(FontIconVariant fontIcon)
    {
        var result = new FontIconSource
        {
            Glyph = char.ConvertFromUtf32(fontIcon.Glyph),
            FontSize = fontIcon.FontSize,
            FontFamily = IconsFont,
        };

        if (fontIcon.Foreground is { } color)
        {
            result.Foreground = new SolidColorBrush(color.AsAvaColor());
        }
        
        return result;
    }

    private static IconSource HandleImageResourceIconVariant(ImageResourceIconVariant imageResource)
    {
        if (!Uri.TryCreate($@"avares:///{imageResource.UriPath.Replace('\\', '/')}", UriKind.RelativeOrAbsolute,
                out var adjustedUri))
        {
            return null;
        }

        try
        {
            var image =AssetLoader.Open(adjustedUri);
            return new BitmapIconSource()
            {
                UriSource = adjustedUri
            };
            
            // var source = new Image
            // {
            //     Source = WriteableBitmap.Decode(image)
            // };
            //
            // return source;
        }
        catch (Exception)
        {
            return null;
        }
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotImplementedException();
}