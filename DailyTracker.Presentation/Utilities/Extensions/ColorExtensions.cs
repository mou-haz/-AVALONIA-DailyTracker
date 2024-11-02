using SkiaSharp;
using Color = System.Drawing.Color;

namespace DailyTracker.Presentation.Utilities.Extensions;

public static class ColorExtensions
{
    public static Color GetColorFromHSL2(double hue, double sat, double lum, byte alpha = 0xFF)
    {
        var a = sat * Math.Min(lum, 1 - lum);
        return Color.FromArgb(alpha, nFunk(0), nFunk(8), nFunk(4));

        byte nFunk(double n)
        {
            var k = (n + hue / 30) % 12;
            var factor = Math.Max(-1, Math.Min(Math.Min(k - 3, 9 - k), 1));
            return (byte)Math.Round((lum - a * factor) * 255);
        }
    }
    
    public static Color GetColorFromHSL(double hue, double sat, double lum)
    {
        if (lum == 0)
        {
            return Color.FromArgb(0xFF, 0, 0, 0);
        }

        if (sat == 0)
        {
            var _lum = (byte)(255 * lum);
            return Color.FromArgb(0xFF, _lum, _lum, _lum);
        }

        var temp = lum < 0.5
            ? lum * (1.0 + sat)
            : (lum + sat - (lum * sat));

        var temp1 = 2.0 * lum - temp;

        var r = GetColorComponent(temp, temp1, hue + 1.0 / 3.0);
        var g = GetColorComponent(temp, temp1, hue);
        var b = GetColorComponent(temp, temp1, hue - 1.0 / 3.0);
        return Color.FromArgb(0xFF, r, g, b);
    }

    private static byte GetColorComponent(double temp, double temp1, double adjustedHue)
    {
        if (adjustedHue < 0)
        {
            adjustedHue += 1;
        }

        if (adjustedHue > 1)
        {
            adjustedHue -= 1;
        }

        var component = adjustedHue switch
        {
            < 1 / 6d => temp1 + (temp - temp1) * 6.0 * adjustedHue,
            < 0.5 => temp,
            < 2 / 3d => temp1 + (temp - temp1) * (2.0 / 3.0 - adjustedHue) * 6.0,
            _ => temp1
        };

        return (byte)(component * 255);
    }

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