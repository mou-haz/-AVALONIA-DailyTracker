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
using SkiaSharp;

namespace DailyTracker;

public static class DefaultLiveChart
{
    internal const string LRM = "\u200E";
    internal const string LREmbedding = "\u202A";
    internal const string RLEmbedding = "\u202B";
    internal const double daysInMonth = 30.4375;

    private static SolidColorPaint? _labelPaint;

    public static SolidColorPaint LabelPaint => _labelPaint ??= new SolidColorPaint(SKColors.Black)
    {
        SKTypeface = SKTypeface.FromFamilyName("El Messiri", SKFontStyle.Normal),
        StrokeThickness = 3
    };

    private static SolidColorPaint? _labelBackgroundPaint;

    public static SolidColorPaint LabelBackgroundPaint => _labelBackgroundPaint ??=
        new SolidColorPaint(SKColors.LightGreen)
        {
            SKTypeface = SKTypeface.FromFamilyName("El Messiri", SKFontStyle.Bold),

        };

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

    public static FuncValueConverter<string?, LabelVisual> StringToTitleConverter = new(GetTitleVisual);

    public static LabelVisual GetTitleVisual(string? title) => new LabelVisual()
    {
        Text = title,
    };

    private static SolidColorPaint? _axisColorPaint;

    private static SolidColorPaint DefaultAxisPaint => _axisColorPaint ??= new(SKColors.Wheat, 8)
    {
        SKTypeface = SKTypeface.FromFamilyName("El Messiri", SKFontStyleWeight.Bold, SKFontStyleWidth.Normal,
            SKFontStyleSlant.Upright)
    };

    public static Axis GetStringAxis(string title, Padding? padding = null, Padding? namePadding = null) => new Axis
    {
        LabelsPaint = _axisColorPaint ??= DefaultAxisPaint,
        LabelsAlignment = Align.Middle,
        Name = title,
        Padding = padding ?? new(0),
        NamePadding = namePadding ?? new(5),
    };

    public static Axis GetDoubleAxis(string? title, Func<double, string>? labeller = null, Padding? namePadding = null,
        Padding? padding = null)
    {
        var axis = new Axis
        {
            LabelsPaint = _axisColorPaint ??= DefaultAxisPaint,
            LabelsAlignment = Align.Middle,

            Name = title,
            Padding = padding ?? new(0),
            NamePadding = namePadding ?? new(5),

            CrosshairSnapEnabled = true,
        };

        if (labeller is not null)
        {
            axis.Labeler = labeller;
        }

        return axis;
    }

    public static Axis GetDatetimeAxis(string title, Func<DateTime, string>? labeller = null,
        Padding? padding = null,
        Padding? namePadding = null)
    {
        return GetDatetimeAxis(title, TimeSpan.FromDays(daysInMonth), labeller, padding, namePadding);
    }

    public static Axis GetDatetimeAxis(string title, TimeSpan interval, Func<DateTime, string>? labeller = null,
        Padding? padding = null,
        Padding? namePadding = null) =>
        new DateTimeAxis(
            interval,
            labeller ?? (dateTime => dateTime.ToString("yy - MMM - dd , hh tt")))
        {
            LabelsPaint = _axisColorPaint ??= DefaultAxisPaint,
            Name = title,
            LabelsAlignment = Align.Middle,
            Position = AxisPosition.Start,
            Padding = padding ?? new Padding(0),
            NamePadding = namePadding ?? new(5),
            ShowSeparatorLines = true,
        };

    public static Func<object, ISeries[]?> DefaultColumnSeriesGetter =>
        DefaultColumnSeriesGetterImpl;

    public static ColumnSeries<ChartDataPoint>[]? DefaultColumnSeriesGetterImpl(object obj)
    {
        return obj is not ChartLineSeries chartSeries
            ? null
            : GetDefaultColumnSeries(chartSeries);
    }

    public static ColumnSeries<ChartDataPoint>[] GetDefaultColumnSeries(ChartLineSeries chartSeries)
    {
        return GetDefaultColumnSeries(chartSeries,
            (point, _) => new Coordinate(((DateTime)point.Name).Ticks, point.Value));
    }

    public static ColumnSeries<ChartDataPoint>[] GetDefaultColumnSeries(ChartLineSeries chartSeries,
        Func<ChartDataPoint, int, Coordinate>? mapping)
    {
        var fillColor = DailyTracker.Base.Domain.Common.Extensions.Extensions.StringToColor(chartSeries.DisplayName);
        var fillPaint = new SolidColorPaint(fillColor.AsSKColor(), 7);

        return
        [
            new ColumnSeries<ChartDataPoint>
            {
                Stroke = new SolidColorPaint(SKColors.White, 2.5f),

                Values = chartSeries.Points,

                Name = chartSeries.DisplayName,

                //DataLabelsPaint = LabelPaint, 

                Mapping = mapping,

                Fill = fillPaint,

                YToolTipLabelFormatter = point => point.Model?.ValueString ?? string.Empty,

                DataLabelsFormatter = point =>
                    $"[{chartSeries.DisplayName}] " + point.Model.Name + ": " + LRM + point.Model.ValueString + LRM,
            }
        ];
    }

    public static Func<object, ISeries[]?> DefaultLineSeriesGetter =>
        DefaultLineSeriesGetterImpl;

    public static LineSeries<ChartDataPoint, VariableSVGPathGeometry>[]? DefaultLineSeriesGetterImpl(object obj)
    {
        return obj is not ChartLineSeries chartSeries
            ? null
            : GetDefaultLineSeries(chartSeries);
    }

    public static LineSeries<ChartDataPoint, VariableSVGPathGeometry>[] GetDefaultLineSeries(ChartLineSeries chartSeries)
    {
        return GetDefaultLineSeries(chartSeries,
            (point, _) => new Coordinate(((DateTime)point.Name).Ticks, point.Value));
    }

    public static LineSeries<ChartDataPoint, VariableSVGPathGeometry>[] GetDefaultLineSeries(ChartLineSeries chartSeries,
        Func<ChartDataPoint, int, Coordinate>? mapping, double smoothness = 8) =>
        GetDefaultLineSeries(
            chartSeries.DisplayName,
            chartSeries.Points,
            mapping,
            point => point.Model?.ValueString ?? string.Empty,
            point =>
                $"[{chartSeries.DisplayName}] " + point.Model.Name + ": " + LRM + point.Model.ValueString + LRM);

    public static LineSeries<T, VariableSVGPathGeometry>[] GetDefaultLineSeries<T>(
        string displayName,
        ICollection<T> pointsSource,
        Func<T, int, Coordinate>? mapping,
        Func<ChartPoint<T, VariableSVGPathGeometry, LabelGeometry>, string> customYLabelsFormatter,
        Func<ChartPoint<T, VariableSVGPathGeometry, LabelGeometry>, string> customDataLabelsFormatter,
        double smoothness = 8)
    {
        var strokeColor = DailyTracker.Base.Domain.Common.Extensions.Extensions.StringToColor(displayName);
        //var strokeColor = DefaultColors[new Random(displayName.GetHashCode()).Next(0, DefaultColors.Length)];
        var strokePaint = new SolidColorPaint(strokeColor.AsSKColor(), 2.5f);
        var geometryStrokePaint = new SolidColorPaint(strokeColor.AsSKColor(), 4f);

        var fillColor = new SKColor(strokeColor.R, strokeColor.G, strokeColor.B, 0);
        var fillPaint = new SolidColorPaint(fillColor, 1f);
        var fillGeometryPaint = new SolidColorPaint(fillColor, 3f);

        return
        [
            new LineSeries<T, VariableSVGPathGeometry>
            {
                LineSmoothness = smoothness,

                GeometrySize = 12,

                GeometrySvg = "M 50,10 A 40,40 0 1,1 49.9,10 Z",

                Stroke = strokePaint,

                Values = pointsSource.AsArray().AsReadOnly(),

                Name = displayName,

                Mapping = mapping,

                Fill = fillPaint,

                GeometryFill = fillGeometryPaint,

                GeometryStroke = geometryStrokePaint,

                YToolTipLabelFormatter = customYLabelsFormatter,

                DataLabelsFormatter = customDataLabelsFormatter,
            }
        ];
    }

    public static Func<object, ISeries[]> DefaultPieSeriesGetter =>
        DefaultPieSeriesGetterImpl;

    public static PieSeries<double>[] DefaultPieSeriesGetterImpl(object obj)
    {
        if (obj is not ChartDataPoint point)
        {
            return null;
        }

        var pieFillColor = DailyTracker.Base.Domain.Common.Extensions.Extensions.StringToColor(point.Name.ToString());
        //var index = new Random(point.Name.GetHashCode()).Next(0, DefaultColors.Length);
        //var pieFillColor = DefaultColors[index];
        var pieFillPaint = new SolidColorPaint(pieFillColor.AsSKColor())
        {
            SKTypeface = SKTypeface.FromFamilyName("El Messiri", SKFontStyle.Bold)
        };

        var tipFormatter = LabelFormatter(point);
        return
        [
            new PieSeries<double>
            {
                Values = new[] { point.Value },

                Name = point.Name.ToString(),

                Fill = pieFillPaint,

                //DataLabelsPaint = DefaultLiveChart.LabelPaint,

                ToolTipLabelFormatter = tipFormatter,

                //DataLabelsFormatter = _ => "[LBL is here]",
            }
        ];

        static Func<ChartPoint<double, DoughnutGeometry, LabelGeometry>, string>? LabelFormatter(ChartDataPoint point)
        {
            return chartPoint => point.ValueString +
                                 Environment.NewLine +
                                 GetAngleAsPiePercent(chartPoint.Visual.SweepAngle);
            /*return chartPoint =>
                point.Name + ": { " +
                DefaultLiveChart.LRM + GetAngleAsPiePercent(chartPoint.Visual.SweepAngle) + DefaultLiveChart.LRM +
                " }" +
                Environment.NewLine +
                point.ValueString;*/
        }
    }

    public static string GetAngleAsPiePercent(double angle)
    {
        var result = angle / 360;
        return result.ToString("P2");
    }

    /*
    public static List<Brush> DefaultBrushes =
    [
        new SolidColorBrush(Color.FromArgb(byte.MaxValue, 0, 189, 174)),
        new SolidColorBrush(Color.FromArgb(byte.MaxValue, 64, 64, 65)),
        new SolidColorBrush(Color.FromArgb(byte.MaxValue, 53, 124, 210)),
        new SolidColorBrush(Color.FromArgb(byte.MaxValue, 229, 101, 144)),
        new SolidColorBrush(Color.FromArgb(byte.MaxValue, 248, 184, 131)),
        new SolidColorBrush(Color.FromArgb(byte.MaxValue, 112, 173, 71)),
        new SolidColorBrush(Color.FromArgb(byte.MaxValue, 221, 138, 189)),
        new SolidColorBrush(Color.FromArgb(byte.MaxValue, 27, 132, 232)),
        new SolidColorBrush(Color.FromArgb(byte.MaxValue, 123, 180, 235)),
        new SolidColorBrush(Color.FromArgb(byte.MaxValue, 234, 122, 87))
    ];
    */

    private static Color[] DefaultColors =
    [
        Color.FromArgb(byte.MaxValue, 0, 189, 174),
        Color.FromArgb(byte.MaxValue, 64, 64, 65),
        Color.FromArgb(byte.MaxValue, 53, 124, 210),
        Color.FromArgb(byte.MaxValue, 229, 101, 144),
        Color.FromArgb(byte.MaxValue, 248, 184, 131),
        Color.FromArgb(byte.MaxValue, 112, 173, 71),
        Color.FromArgb(byte.MaxValue, 221, 138, 189),
        Color.FromArgb(byte.MaxValue, 27, 132, 232),
        Color.FromArgb(byte.MaxValue, 123, 180, 235),
        Color.FromArgb(byte.MaxValue, 234, 122, 87),
    ];
}