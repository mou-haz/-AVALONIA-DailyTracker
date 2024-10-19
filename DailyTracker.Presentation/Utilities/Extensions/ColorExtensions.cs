using SkiaSharp;
using Color = System.Drawing.Color;

namespace DailyTracker.Presentation.Utilities.Extensions;

public static class ColorExtensions
{
    public static Color AsColor(this SKColor skColor)
    {
        return Color.FromArgb(skColor.Alpha, skColor.Red, skColor.Green, skColor.Blue);
    }
    
    public static Color AsColor(this Avalonia.Media.Color  avaColor)
    {
        return Color.FromArgb(avaColor.A, avaColor.R, avaColor.G, avaColor.B);
    }

    public static SKColor AsSKColor(this Color color)
    {
        return new SKColor(color.R, color.G, color.B, color.A);
    }
    
    public static SKColor AsSKColor(this Avalonia.Media.Color color)
    {
        return new SKColor(color.R, color.G, color.B, color.A);
    }

    public static Avalonia.Media.Color AsAvaColor(this Color color)
    {
        return new  Avalonia.Media.Color(color.R, color.G, color.B, color.A);
    }
    
    public static Avalonia.Media.Color AsAvaColor(this SKColor skColor)
    {
        return Avalonia.Media.Color.FromArgb(skColor.Alpha, skColor.Red, skColor.Green, skColor.Blue);
    }
}