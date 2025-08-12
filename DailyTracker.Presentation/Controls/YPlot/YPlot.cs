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

        var values = Source.ToArray();
        var width = Bounds.Width;
        var height = Bounds.Height;

        var min = values.Min();
        var max = values.Max();
        var range = max - min == 0 ? 1 : max - min;

        var margin = new Thickness(10); // Custom margin
        var chartWidth = width - margin.Left - margin.Right;
        var chartHeight = height - margin.Top - margin.Bottom;
        var xStep = chartWidth / (values.Length - 1);

        var points = values.Select((val, i) =>
        {
            var x = margin.Left + i * xStep;
            var y = margin.Top + (max - val) / range * chartHeight;
            return new Point(x, y);
        }).ToList();

        // Draw line path
        var geometry = new StreamGeometry();
        using (var ctx = geometry.Open())
        {
            ctx.BeginFigure(points[0], false);
            for (var i = 1; i < points.Count; i++)
            {
                ctx.LineTo(points[i]);
            }
        }

        context.DrawGeometry(null, new Pen(LineStrokeBrush, LineStrokeThickness), geometry);

        // Draw ellipses
        foreach (var pt in points)
        {
            context.DrawEllipse(EllipseFill, new Pen(EllipseStrokeBrush, EllipseStrokeThickness), pt, EllipseRadius,
                EllipseRadius);
        }

        // Draw average line
        if (Average is { } avg)
        {
            var avgY = margin.Top + (max - avg) / range * chartHeight;
            var start = new Point(margin.Left, avgY);
            var end = new Point(width - margin.Right, avgY);
            context.DrawLine(new Pen(AverageLineStroke, AverageLineStrokeThickness, DashStyle.Dash), start, end);
        }
    }
}