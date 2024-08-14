using Avalonia.Controls.Primitives;
using DailyTracker.Presentation.Utilities.Extensions;
using LiveChartsCore;
using LiveChartsCore.Drawing;
using LiveChartsCore.Kernel.Sketches;
using LiveChartsCore.SkiaSharpView.Drawing;
using LiveChartsCore.SkiaSharpView.Painting;
using Extensions = DailyTracker.Base.Domain.Common.Extensions.Extensions;

namespace DailyTracker.Controls;

public class CustomLegendControl : TemplatedControl
{
    public IBrush Stroke { get; private set; } = new SolidColorBrush(Colors.White);

    public static readonly DirectProperty<CustomLegendControl, IBrush> StrokeProperty = AvaloniaProperty.RegisterDirect<CustomLegendControl,IBrush>(nameof(Stroke),
        owner => owner.Stroke,
        (owner, value) => owner.Stroke = value);
    
    public IBrush Fill { get; private set; } = new SolidColorBrush(Extensions.StringToColor("Default").AsAvaColor());
    
    public static readonly DirectProperty<CustomLegendControl, IBrush> FillProperty = AvaloniaProperty.RegisterDirect<CustomLegendControl,IBrush>(nameof(Fill),
        owner => owner.Fill,
        (owner, value) => owner.Fill = value);

    public Geometry DefaultIcon => CircleIcon;
    
    private static readonly Geometry CircleIcon = Geometry.Parse(SVGPoints.Circle);

    public ICommand LegendClickedCommand => new RelayCommand(() =>
    {
        SeriesContext.IsVisible = !SeriesContext.IsVisible;
    });
    
    public ISeries SeriesContext
    {
        get => GetValue(SeriesContextProperty);
        set => SetValue(SeriesContextProperty, value);
    }

    public static readonly StyledProperty<ISeries> SeriesContextProperty = AvaloniaProperty.Register<CustomLegendControl,ISeries>(nameof(SeriesContext));

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);

        HandleSeriesContextChanged(e);
    }

    private void HandleSeriesContextChanged(AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property != SeriesContextProperty)
        {
            return;
        }

        UpdateStrokeAndFill();
    }

    private void UpdateStrokeAndFill()
    {
        switch (SeriesContext)
        {
            case ILineSeries<SkiaSharpDrawingContext> lineSeries:
            {
                if (lineSeries.GeometryStroke is Paint strokePaint)
                {
                    Stroke = new SolidColorBrush(strokePaint.Color.AsAvaColor());
                    RaisePropertyChanged(StrokeProperty!, null, Stroke);
                }

                if (lineSeries.GeometryFill is Paint fillPaint)
                {
                    Fill = new SolidColorBrush(fillPaint.Color.AsAvaColor());
                    RaisePropertyChanged(FillProperty!, null, Fill);
                }

                break;
            }
            case IStrokedAndFilled<SkiaSharpDrawingContext> strokedAndFilled:
            {
                if (strokedAndFilled.Stroke is Paint strokePaint)
                {
                    Stroke = new SolidColorBrush(strokePaint.Color.AsAvaColor());
                    RaisePropertyChanged(StrokeProperty!, null, Stroke);
                }

                if (strokedAndFilled.Fill is Paint fillPaint)
                {
                    Fill = new SolidColorBrush(fillPaint.Color.AsAvaColor());
                    RaisePropertyChanged(FillProperty!, null, Fill);
                }

                break;
            }
        }
    }
}