using DailyTracker.Base.Application.Utilities.Charting.ChartingView.ChartDataPoint;
using DailyTracker.Base.Application.Utilities.Charting.ChartingView.ChartLineSeries;
using DailyTracker.Presentation.Utilities.Extensions;
using LiveChartsCore;
using LiveChartsCore.Drawing;
using LiveChartsCore.Kernel;
using LiveChartsCore.Kernel.Sketches;
using LiveChartsCore.Measure;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Drawing.Geometries;
using LiveChartsCore.SkiaSharpView.Painting;
using LiveChartsCore.SkiaSharpView.VisualElements;
using LiveChartsCore.VisualElements;
using SkiaSharp;

namespace DailyTracker;

public static class DefaultLiveChart
{
    private static SolidColorPaint? _seriesColorPaint;

    public static SolidColorPaint DefaultSeriesColorPaint => _seriesColorPaint ??= new SolidColorPaint()
    {
        SKTypeface = SKTypeface.FromFamilyName("Noto", SKFontStyle.Bold),
        Color = new SKColor(Colors.Red.R, Colors.Red.G, Colors.Red.B)
    };

    private static SolidColorPaint? _titleColorPaint;

    public static SolidColorPaint DefaultTitleColorPaint => _titleColorPaint ??= new SolidColorPaint()
    {
        SKTypeface = SKTypeface.FromFamilyName("Noto", SKFontStyle.Bold),
        Color = SKColors.White,
    };

    public static VisualElement<SkiaSharpDrawingContext> GetTitleVisual(string title) => new LabelVisual()
    {
        Text = title,
    };

    private static SolidColorPaint? _axisColorPaint;

    public static Axis GetDoubleAxis(string title, Func<double, string>? labeller = null) => new Axis
    {
        Labeler = labeller ?? Labelers.Default,

        LabelsPaint = _axisColorPaint ??= GetDefaultAxisPaint(),

        Name = title,
        CrosshairSnapEnabled = true,
    };

    public static Axis GetDatetimeAxis(string title, TimeSpan interval, Func<DateTime, string>? labeller = null) =>
        new DateTimeAxis(interval, labeller ?? (dateTime => dateTime.ToString("yy - MMM - dd , hh tt")))
        {
            LabelsPaint = _axisColorPaint ??= GetDefaultAxisPaint(),
            Name = title,
            LabelsAlignment = Align.Middle,
            Position = AxisPosition.Start,
            Padding = new Padding(5, 0)
        };

    private static SolidColorPaint GetDefaultAxisPaint() =>
        new(SKColors.Wheat, 8)
        {
            SKTypeface = SKTypeface.FromFamilyName("El Messiri", SKFontStyleWeight.Bold, SKFontStyleWidth.Normal,
                SKFontStyleSlant.Upright)
        };

    public static Func<object, IChartSeries<SkiaSharpDrawingContext>[]> DefaultColumnSeriesGetter =>
        DefaultColumnSeriesGetterImpl;

    public static ColumnSeries<ChartDataPoint>[] DefaultColumnSeriesGetterImpl(object obj)
    {
        if (obj is not ChartLineSeries chartSeries)
        {
            return null;
        }

        var fillColor = Base.Domain.Common.Extensions.Extensions.StringToColor(chartSeries.DisplayName);
        var fillPaint = new SolidColorPaint(fillColor.AsSKColor(), 7);

        return
        [
            new ColumnSeries<ChartDataPoint>
            {
                Stroke = new SolidColorPaint(SKColors.White, 2.5f),

                Values = chartSeries.Points,

                Name = chartSeries.DisplayName,

                Mapping = (point, _) => new Coordinate(((DateTime)point.Name).Ticks, point.Value),

                Fill = fillPaint,

                DataLabelsFormatter = point =>
                    $"[{chartSeries.DisplayName}] " + point.Model.Name + ": " + point.Model.Value,
            }
        ];
    }

    public static Func<object, IChartSeries<SkiaSharpDrawingContext>[]> DefaultLineSeriesGetter =>
        DefaultLineSeriesGetterImpl;

    public static LineSeries<ChartDataPoint, SVGPathGeometry>[] DefaultLineSeriesGetterImpl(object obj)
    {
        if (obj is not ChartLineSeries chartSeries)
        {
            return null;
        }

        var strokeColor = Base.Domain.Common.Extensions.Extensions.StringToColor(chartSeries.DisplayName);
        var strokePaint = new SolidColorPaint(strokeColor.AsSKColor(), 2.5f);
        var geometryStrokePaint = new SolidColorPaint(strokeColor.AsSKColor(), 4f);

        var fillColor = new SKColor(strokeColor.R, strokeColor.G, strokeColor.B, 0);
        var fillPaint = new SolidColorPaint(fillColor, 1f);
        var fillGeometryPaint = new SolidColorPaint(fillColor, 3f);

        return
        [
            new LineSeries<ChartDataPoint, SVGPathGeometry>
            {
                LineSmoothness = 8,

                GeometrySvg = SVGPoints.Circle,
                
                // GeometrySvg =/*new SVGPathGeometry()
                // {
                //     SVGPath =*/ SVGPoints.Pin
                // /*}*/,
                
                Stroke = strokePaint,

                Values = chartSeries.Points,

                Name = chartSeries.DisplayName,

                Mapping = (point, _) => new Coordinate(((DateTime)point.Name).Ticks, point.Value),

                Fill = fillPaint,

                GeometryFill = fillGeometryPaint,

                GeometryStroke = geometryStrokePaint,
                
                DataLabelsFormatter = point =>
                    $"[{chartSeries.DisplayName}] " + point.Model.Name + ": " + point.Model.Value,
            }
        ];
    }
}