using System.Collections.Specialized;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using LiveChartsCore;
using LiveChartsCore.Drawing;
using LiveChartsCore.Kernel.Sketches;
using LiveChartsCore.Measure;
using LiveChartsCore.SkiaSharpView.Avalonia;
using LiveChartsCore.SkiaSharpView.Drawing;
using LiveChartsCore.VisualElements;

namespace DailyTracker.Controls;

public class LiveColumnChartExt : TemplatedControl
{
    private CartesianChart? _chart;
    //protected override Type StyleKeyOverride { get; } = typeof(ColumnChart);

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        _chart = e.NameScope.Find<CartesianChart?>("PART_ColumnChart");
        _chart.PropertyChanged += OnChartPropertyChanged;
    }

    private void OnChartPropertyChanged(object? sender, AvaloniaPropertyChangedEventArgs e)
    {
        HandleChartSeriesChanged(e);
    }

    private void HandleChartSeriesChanged(AvaloniaPropertyChangedEventArgs e)
    {
        if (e.Property != CartesianChart.SeriesProperty)
        {
            return;
        }

        if (_chart.Series is INotifyCollectionChanged notifyCollectionChanged)
        {
            notifyCollectionChanged.CollectionChanged += (sender,args) => UpdateLegends();
        }
        
        UpdateLegends();
    }

    private void UpdateLegends()
    {
        foreach (var series in _chart.Series)
        {
            AddLegendForSeries(series);
        }
    }

    private void AddLegendForSeries(ISeries series)
    {
        throw new NotImplementedException();
    }
    
    public static readonly StyledProperty<IDataTemplate> LegendTemplateProperty = AvaloniaProperty.Register<LiveColumnChartExt, IDataTemplate>(nameof (LegendTemplate), null);
    
    public IDataTemplate LegendTemplate
    {
        get => GetValue(LegendTemplateProperty);
        set => SetValue(LegendTemplateProperty, value);
    }

    public static readonly StyledProperty<IEnumerable<ICartesianAxis>> XAxesProperty = AvaloniaProperty.Register<LiveColumnChartExt, IEnumerable<ICartesianAxis>>(nameof (XAxes), []);
    /// <summary>The y axes property</summary>
    public static readonly StyledProperty<IEnumerable<ICartesianAxis>> YAxesProperty = AvaloniaProperty.Register<LiveColumnChartExt, IEnumerable<ICartesianAxis>>(nameof (YAxes), []);
    
    /// <inheritdoc cref="P:LiveChartsCore.Kernel.Sketches.ICartesianChartView`1.XAxes" />
    public IEnumerable<ICartesianAxis> XAxes
    {
        get => GetValue(XAxesProperty);
        set => SetValue(XAxesProperty, value);
    }

    /// <inheritdoc cref="P:LiveChartsCore.Kernel.Sketches.ICartesianChartView`1.YAxes" />
    public IEnumerable<ICartesianAxis> YAxes
    {
        get => GetValue(YAxesProperty);
        set => SetValue(YAxesProperty, value);
    }

    /// <inheritdoc cref="P:LiveChartsCore.Kernel.Sketches.IChartView.TooltipPosition" />
    public TooltipPosition TooltipPosition
    {
        get => (TooltipPosition) GetValue(TooltipPositionProperty);
        set => SetValue(TooltipPositionProperty, value);
    }

    /// <inheritdoc cref="P:LiveChartsCore.Kernel.Sketches.IChartView`1.TooltipBackgroundPaint" />
    public IPaint<SkiaSharpDrawingContext>? TooltipBackgroundPaint
    {
        get => (IPaint<SkiaSharpDrawingContext>) GetValue(TooltipBackgroundPaintProperty);
        set => SetValue(TooltipBackgroundPaintProperty, (object) value);
    }

    /// <inheritdoc cref="P:LiveChartsCore.Kernel.Sketches.IChartView`1.TooltipTextPaint" />
    public IPaint<SkiaSharpDrawingContext>? TooltipTextPaint
    {
        get => (IPaint<SkiaSharpDrawingContext>) GetValue(TooltipTextPaintProperty);
        set => SetValue(TooltipTextPaintProperty, (object) value);
    }

    /// <inheritdoc cref="P:LiveChartsCore.Kernel.Sketches.IChartView`1.TooltipTextSize" />
    public double? TooltipTextSize
    {
        get => (double?) GetValue(TooltipTextSizeProperty);
        set => SetValue(TooltipTextSizeProperty, value);
    }

    protected IChartTooltip<SkiaSharpDrawingContext>? tooltip;
    /// <inheritdoc cref="P:LiveChartsCore.Kernel.Sketches.IChartView`1.Tooltip" />
    public IChartTooltip<SkiaSharpDrawingContext>? Tooltip
    {
        get => tooltip;
        set => tooltip = value;
    }
    
    public static readonly AvaloniaProperty<VisualElement<SkiaSharpDrawingContext>?> TitleProperty = AvaloniaProperty.Register<LiveColumnChartExt, VisualElement<SkiaSharpDrawingContext>>(nameof (Title), inherits: true);
    /// <summary>The series property</summary>
    public static readonly AvaloniaProperty<IEnumerable<ISeries>> SeriesProperty = AvaloniaProperty.Register<LiveColumnChartExt, IEnumerable<ISeries>>(nameof (Series), new List<ISeries>(), true);
    /// <summary>The visual elements property</summary>
    
    
    /// <inheritdoc cref="P:LiveChartsCore.Kernel.Sketches.IChartView`1.Title" />
    public VisualElement<SkiaSharpDrawingContext>? Title
    {
        get => (VisualElement<SkiaSharpDrawingContext>) GetValue(TitleProperty);
        set => SetValue(TitleProperty, (object) value);
    }

    /// <inheritdoc cref="P:LiveChartsCore.Kernel.Sketches.IColumnChartView`1.Series" />
    public IEnumerable<ISeries> Series
    {
        get => (IEnumerable<ISeries>) GetValue(SeriesProperty);
        set => SetValue(SeriesProperty, value);
    }

    #region Source
    public IEnumerable Source
    {
        get => GetValue(SourceProperty);
        set => SetValue(SourceProperty, value);
    }

    public static readonly StyledProperty<IEnumerable> SourceProperty = AvaloniaProperty.Register<LiveColumnChartExt,IEnumerable>(nameof(Source));

    private async void OnSourceChanged()
    {
        if (Source is INotifyCollectionChanged collection)
        {
            collection.CollectionChanged += async (s, o) =>
            {
                switch (o.Action)
                {
                    case NotifyCollectionChangedAction.Add:
                        var enumerator = o.NewItems.GetEnumerator();
                        while (enumerator.MoveNext())
                        {
                            await AddSeriesForItem(enumerator.Current).ConfigureAwait(false);
                        }
                        break;
                    case NotifyCollectionChangedAction.Remove:
                        enumerator = o.OldItems.GetEnumerator();
                        while (enumerator.MoveNext())
                        {
                            RemoveSeriesForItem(enumerator.Current);
                        }
                        break;
                    default:
                        await GenerateSeries().ConfigureAwait(false);
                        break;
                }
            };
        }

        if (_chart != null)
        {
            _chart.Series = new List<ISeries>();
        }

        await GenerateSeries().ConfigureAwait(false);
    }
    
    #endregion

    #region SeriesTemplate
    public Func<object, ICartesianSeries<SkiaSharpDrawingContext>> SeriesGetter
    {
        get => GetValue(SeriesGetterProperty);
        set => SetValue(SeriesGetterProperty, value);
    }

    public static readonly StyledProperty<Func<object, ICartesianSeries<SkiaSharpDrawingContext>>> SeriesGetterProperty = AvaloniaProperty.Register<LiveColumnChartExt,Func<object, ICartesianSeries<SkiaSharpDrawingContext>>>(nameof(SeriesGetter));

    private async void OnSeriesGetterChanged()
    {
        await GenerateSeries().ConfigureAwait(false);
    }
    #endregion

    public static readonly DirectProperty<LiveColumnChartExt, Dock> LegendPositionAdjustedProperty =
        AvaloniaProperty.RegisterDirect<LiveColumnChartExt, Dock>(nameof(LegendPosition),
            owner => owner.LegendPositionAdjusted);
    
    public Dock LegendPositionAdjusted { get; set; }
    
    // public Dock LegendPositionAdjusted => LegendPosition switch
    // {
    //     LegendPosition.Hidden => Dock.Top,
    //     LegendPosition.Top => Dock.Top,
    //     LegendPosition.Left => Dock.Left,
    //     LegendPosition.Right => Dock.Right,
    //     LegendPosition.Bottom => Dock.Bottom,
    //     _ => throw new ArgumentOutOfRangeException()
    // };
    /// <summary>The tool tip position property</summary>
    public static readonly AvaloniaProperty<TooltipPosition> TooltipPositionProperty = AvaloniaProperty.Register<LiveColumnChartExt, TooltipPosition>(nameof (TooltipPosition), LiveCharts.DefaultSettings.TooltipPosition, true);
    /// <summary>The tooltip background paint property</summary>
    public static readonly AvaloniaProperty<IPaint<SkiaSharpDrawingContext>?> TooltipBackgroundPaintProperty = AvaloniaProperty.Register<LiveColumnChartExt, IPaint<SkiaSharpDrawingContext>>(nameof (TooltipBackgroundPaint), (IPaint<SkiaSharpDrawingContext>) LiveCharts.DefaultSettings.TooltipBackgroundPaint, true);
    /// <summary>The tooltip text paint property</summary>
    public static readonly AvaloniaProperty<IPaint<SkiaSharpDrawingContext>?> TooltipTextPaintProperty = AvaloniaProperty.Register<LiveColumnChartExt, IPaint<SkiaSharpDrawingContext>>(nameof (TooltipTextPaint), (IPaint<SkiaSharpDrawingContext>) LiveCharts.DefaultSettings.TooltipTextPaint, true);
    /// <summary>The tooltip text size property</summary>
    public static readonly AvaloniaProperty<double?> TooltipTextSizeProperty = AvaloniaProperty.Register<LiveColumnChartExt, double?>(nameof (TooltipTextSize), LiveCharts.DefaultSettings.TooltipTextSize, true);
    /// <summary>The legend position property</summary>
    public static readonly AvaloniaProperty<LegendPosition> LegendPositionProperty = AvaloniaProperty.Register<LiveColumnChartExt, LegendPosition>(nameof (LegendPosition), LiveCharts.DefaultSettings.LegendPosition, true);
    /// <summary>The legend background paint property</summary>
    public static readonly AvaloniaProperty<IPaint<SkiaSharpDrawingContext>?> LegendBackgroundPaintProperty = AvaloniaProperty.Register<LiveColumnChartExt, IPaint<SkiaSharpDrawingContext>>(nameof (LegendBackgroundPaint), (IPaint<SkiaSharpDrawingContext>) LiveCharts.DefaultSettings.LegendBackgroundPaint, true);
    /// <summary>The legend text paint property</summary>
    public static readonly AvaloniaProperty<IPaint<SkiaSharpDrawingContext>?> LegendTextPaintProperty = AvaloniaProperty.Register<LiveColumnChartExt, IPaint<SkiaSharpDrawingContext>>(nameof (LegendTextPaint), (IPaint<SkiaSharpDrawingContext>) LiveCharts.DefaultSettings.LegendTextPaint, true);
    /// <summary>The legend text size property</summary>
    public static readonly AvaloniaProperty<double?> LegendTextSizeProperty = AvaloniaProperty.Register<LiveColumnChartExt, double?>(nameof (LegendTextSize), LiveCharts.DefaultSettings.LegendTextSize, true);
    
    /// <inheritdoc cref="P:LiveChartsCore.Kernel.Sketches.IChartView.LegendPosition" />
    public LegendPosition LegendPosition
    {
        get => (LegendPosition) GetValue(LegendPositionProperty);
        set => SetValue(LegendPositionProperty, value);
    }

    /// <inheritdoc cref="P:LiveChartsCore.Kernel.Sketches.IChartView`1.LegendBackgroundPaint" />
    public IPaint<SkiaSharpDrawingContext>? LegendBackgroundPaint
    {
        get => (IPaint<SkiaSharpDrawingContext>) GetValue(LegendBackgroundPaintProperty);
        set => SetValue(LegendBackgroundPaintProperty, (object) value);
    }

    /// <inheritdoc cref="P:LiveChartsCore.Kernel.Sketches.IChartView`1.LegendTextPaint" />
    public IPaint<SkiaSharpDrawingContext>? LegendTextPaint
    {
        get => (IPaint<SkiaSharpDrawingContext>) GetValue(LegendTextPaintProperty);
        set => SetValue(LegendTextPaintProperty, (object) value);
    }

    /// <inheritdoc cref="P:LiveChartsCore.Kernel.Sketches.IChartView`1.LegendTextSize" />
    public double? LegendTextSize
    {
        get => (double?) GetValue(LegendTextSizeProperty);
        set => SetValue(LegendTextSizeProperty, value);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        HandleLegendPositionChanged(change.Property);
        HandleSourceChanged(change.Property);
        HandleSeriesTemplateChanged(change.Property);
    }

    private void HandleLegendPositionChanged(AvaloniaProperty property)
    {
        if (property != CartesianChart.LegendPositionProperty)
        {
            return;
        }
        
        LegendPositionAdjusted = _chart?.LegendPosition switch
        {
            LegendPosition.Hidden => Dock.Top,
            LegendPosition.Top => Dock.Top,
            LegendPosition.Left => Dock.Left,
            LegendPosition.Right => Dock.Right,
            LegendPosition.Bottom => Dock.Bottom,
            _ => throw new ArgumentOutOfRangeException()
        };

        if (_chart != null)
        {
            _chart.LegendPosition = LegendPosition.Hidden;
        }

        RaisePropertyChanged(LegendPositionAdjustedProperty, default,LegendPositionAdjusted);
    }

    private void HandleSourceChanged(AvaloniaProperty property)
    {
        if (property != SourceProperty)
        {
            return;
        }

        OnSourceChanged();
    }

    private void HandleSeriesTemplateChanged(AvaloniaProperty property)
    {
        if (property != SeriesGetterProperty)
        {
            return;
        }

        OnSeriesGetterChanged();
    }

    private async Task GenerateSeries()
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            await Dispatcher.UIThread.InvokeAsync(GenerateSeries);
            return;
        }

        Series = new List<ISeries>();
        if (Source is null || SeriesGetter is null)
        {
            return;
        }

        var commonItemsSource = Source.GetEnumerator();
        while (commonItemsSource.MoveNext())
        {
            await AddSeriesForItem(commonItemsSource.Current).ConfigureAwait(false);
        };
    }

    private Task AddSeriesForItem(object item)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => AddSeriesForItem(item));
        }

        var _series = SeriesGetter(item);
        if (_chart?.Series is ICollection<ISeries> seriesList)
        {
            seriesList.Add(_series);
        }

        //TODO: handle if series not list
        return Task.CompletedTask;
    }

    private bool RemoveSeriesForItem(object item)
    {
        var series = SeriesGetter(item);
        
        if (_chart?.Series is ICollection<ISeries> seriesList)
        {
            return seriesList.Remove(seriesList.FirstOrDefault(_ => _.Equals(series)));
        }

        //TODO: handle if series not list
        return false;
    }
}