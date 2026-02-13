using DrawingContext = Avalonia.Media.DrawingContext;

namespace DailyTracker.Controls;

public class YPlot : Control
{
    public static readonly StyledProperty<IReadOnlyList<double>?> SourceProperty =
        AvaloniaProperty.Register<YPlot, IReadOnlyList<double>?>(nameof(Source));

    public IReadOnlyList<double>? Source
    {
        get => GetValue(SourceProperty);
        set => SetValue(SourceProperty, value);
    }

    public static readonly StyledProperty<double?> AverageProperty =
        AvaloniaProperty.Register<YPlot, double?>(nameof(Average));

    public double? Average
    {
        get => GetValue(AverageProperty);
        set => SetValue(AverageProperty, value);
    }

    public static readonly StyledProperty<IBrush> LineStrokeBrushProperty =
        AvaloniaProperty.Register<YPlot, IBrush>(nameof(LineStrokeBrush), Brushes.DeepSkyBlue);

    public IBrush LineStrokeBrush
    {
        get => GetValue(LineStrokeBrushProperty);
        set => SetValue(LineStrokeBrushProperty, value);
    }

    public static readonly StyledProperty<double> LineStrokeThicknessProperty =
        AvaloniaProperty.Register<YPlot, double>(nameof(LineStrokeThickness), 2.0);

    public double LineStrokeThickness
    {
        get => GetValue(LineStrokeThicknessProperty);
        set => SetValue(LineStrokeThicknessProperty, value);
    }

    public static readonly StyledProperty<IBrush> EllipseFillProperty =
        AvaloniaProperty.Register<YPlot, IBrush>(nameof(EllipseFill), Brushes.White);

    public IBrush EllipseFill
    {
        get => GetValue(EllipseFillProperty);
        set => SetValue(EllipseFillProperty, value);
    }

    public static readonly StyledProperty<IBrush> EllipseStrokeBrushProperty =
        AvaloniaProperty.Register<YPlot, IBrush>(nameof(EllipseStrokeBrush), Brushes.Black);

    public IBrush EllipseStrokeBrush
    {
        get => GetValue(EllipseStrokeBrushProperty);
        set => SetValue(EllipseStrokeBrushProperty, value);
    }

    public static readonly StyledProperty<double> EllipseStrokeThicknessProperty =
        AvaloniaProperty.Register<YPlot, double>(nameof(EllipseStrokeThickness), 1.5);

    public double EllipseStrokeThickness
    {
        get => GetValue(EllipseStrokeThicknessProperty);
        set => SetValue(EllipseStrokeThicknessProperty, value);
    }

    public static readonly StyledProperty<double> EllipseRadiusProperty =
        AvaloniaProperty.Register<YPlot, double>(nameof(EllipseRadius), 4.0);

    public double EllipseRadius
    {
        get => GetValue(EllipseRadiusProperty);
        set => SetValue(EllipseRadiusProperty, value);
    }

    public static readonly StyledProperty<IBrush> AverageLineStrokeProperty =
        AvaloniaProperty.Register<YPlot, IBrush>(nameof(AverageLineStroke), Brushes.Gray);

    public IBrush AverageLineStroke
    {
        get => GetValue(AverageLineStrokeProperty);
        set => SetValue(AverageLineStrokeProperty, value);
    }

    public static readonly StyledProperty<double> AverageLineStrokeThicknessProperty =
        AvaloniaProperty.Register<YPlot, double>(nameof(AverageLineStrokeThickness), 1.0);

    public double AverageLineStrokeThickness
    {
        get => GetValue(AverageLineStrokeThicknessProperty);
        set => SetValue(AverageLineStrokeThicknessProperty, value);
    }

    public YPlot()
    {
        this.GetObservable(SourceProperty).Subscribe(_ => InvalidateVisual());
        this.GetObservable(AverageProperty).Subscribe(_ => InvalidateVisual());
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property == SourceProperty)
        {
            MaxHeight = Source?.Count > 0 ? double.PositiveInfinity : 0;
        }

        base.OnPropertyChanged(change);
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);

        if (Source is not { Count: > 1 })
        {
            return;
        }

        var values = Source;
        var width = Bounds.Width;
        var height = Bounds.Height;

        var average = Average;

        var all = average.HasValue ? [..values, average.Value] : values;
        
        var max = all.Max();
        var min = all.Min();

        var range = max - min is 0 ? 1 : max - min;
        
        var margin = Margin;
        var offset = new Vector(0, 0);
        var chartHeight = height - margin.Top - margin.Bottom;

        var typeface = new Typeface("Segoe UI");
        // Draw average line and label
        if (Average is { } avg)
        {
            var avgText = new FormattedText(
                avg.ToString("0.##"),
                CultureInfo.InvariantCulture,
                FlowDirection.LeftToRight,
                typeface,
                12,
                AverageLineStroke);

            offset = new(avgText.Width + 3, 0);

            var avgY = margin.Top + (max - avg) / range * chartHeight;
            var start = new Point(margin.Left + offset.X, avgY);
            var end = new Point(width - margin.Right, avgY);
            var avgPen = new Pen(AverageLineStroke, AverageLineStrokeThickness)
            {
                DashStyle = DashStyle.Dash
            };
            context.DrawLine(avgPen, start, end);

            context.DrawText(avgText, new Point(0, avgY - avgText.Height * 2 / 3));
        }

        var chartWidth = width - offset.X - margin.Left - margin.Right;
        var xStep = chartWidth / (values.Count - 1);

        var textBrush = LineStrokeBrush;

        // Compute points
        // Draw ellipses and labels
        // Draw connecting line

        var ptPen = new Pen(EllipseStrokeBrush, EllipseStrokeThickness);
        var pen = new Pen(LineStrokeBrush, LineStrokeThickness);
        
        Point? previousPt = null;
        for (var index = 0; index < values.Count; index++)
        {
            var val = values[index];
            var x = margin.Left + offset.X + index * xStep;
            var y = margin.Top + (max - val) / range * chartHeight;
            var pt = new Point(x, y);

            if (previousPt is not null)
            {
                context.DrawLine(pen, previousPt.Value, pt);
                
                context.DrawEllipse(EllipseFill,
                    ptPen,
                    previousPt.Value,
                    EllipseRadius,
                    EllipseRadius);
            }

            previousPt = pt;

            var formatted = new FormattedText(
                val.ToString("0.##"),
                CultureInfo.InvariantCulture,
                FlowDirection.LeftToRight,
                typeface,
                12,
                textBrush);

            var textY = pt.Y - formatted.Height - 2;
            if (textY < 0) textY = pt.Y + 6;
            context.DrawText(formatted, new Point(pt.X - formatted.Width / 2, textY));
        }
        
        context.DrawEllipse(EllipseFill,
            ptPen,
            previousPt!.Value,
            EllipseRadius,
            EllipseRadius);
    }
}