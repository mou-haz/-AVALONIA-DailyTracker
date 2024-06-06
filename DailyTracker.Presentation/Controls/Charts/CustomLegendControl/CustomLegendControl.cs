using Avalonia.Controls.Primitives;
using LiveChartsCore;
using LiveChartsCore.Drawing;

namespace DailyTracker.Controls;

public class CustomLegendControl : TemplatedControl
{
    public Geometry DefaultIcon => CircleIcon;
    private static Geometry CircleIcon = Geometry.Parse(SVGPoints.Circle);
    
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

    private EventHandler<PointerReleasedEventArgs>? _cachedHandler;
    private void HandleSeriesContextChanged(AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property != SeriesContextProperty)
        {
            return;
        }

        if (_cachedHandler is not null)
        {
            PointerReleased -= _cachedHandler;
        }

        EventHandler<PointerReleasedEventArgs> newHandler = (_, _) =>
        {
            SeriesContext.IsVisible = !SeriesContext.IsVisible;
        };
        
        PointerReleased += newHandler;
        _cachedHandler = newHandler;
    }
}