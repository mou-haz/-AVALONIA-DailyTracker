using LiveChartsCore;
using LiveChartsCore.Kernel.Sketches;
using LiveChartsCore.SkiaSharpView.Drawing;
using LiveChartsCore.SkiaSharpView.Painting;
using LiveChartsCore.Themes;

namespace DailyTracker;

internal sealed class SeriesIdToColorConverter : IValueConverter
{
    private static Theme<SkiaSharpDrawingContext> DefaultTheme = LiveCharts.DefaultSettings.GetTheme<SkiaSharpDrawingContext>();
    
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        // if (value is IStrokedAndFilled<SkiaSharpDrawingContext> strokedAndFilled)
        // {
        //     var fill = strokedAndFilled.Fill as SolidColorPaint;
        //     return new SolidColorBrush(new Color(fill.Color.Alpha,fill.Color.Red,fill.Color.Green,fill.Color.Blue));
        // }
        //
        if (value is not int seriesId)
        {
            return null;
        }

        var color = DefaultTheme.Colors[Math.Max(seriesId,0) % DefaultTheme.Colors.Length];
        return new SolidColorBrush(new Color(color.A,color.R,color.G,color.B));
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
}