using System.Collections.Specialized;
using Avalonia.Controls.Templates;
using LiveChartsCore;
using LiveChartsCore.Drawing;
using LiveChartsCore.Kernel.Sketches;
using LiveChartsCore.Measure;
using LiveChartsCore.SkiaSharpView.Avalonia;
using LiveChartsCore.VisualElements;

namespace DailyTracker.Controls;

public class LivePieChartExt : TemplatedControl
{
    private PieChart? _chart;
    //protected override Type StyleKeyOverride { get; } = typeof(PieChart);

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        _chart = e.NameScope.Find<PieChart?>("PART_PieChart");
    }

    public static readonly StyledProperty<IDataTemplate> LegendTemplateProperty =
        AvaloniaProperty.Register<LivePieChartExt, IDataTemplate>(nameof(LegendTemplate));

    public IDataTemplate LegendTemplate
    {
        get => GetValue(LegendTemplateProperty);
        set => SetValue(LegendTemplateProperty, value);
    }

    /// <inheritdoc cref="P:LiveChartsCore.Kernel.Sketches.IChartView.TooltipPosition" />
    public TooltipPosition TooltipPosition
    {
        get => (TooltipPosition)GetValue(PieChart.TooltipPositionProperty);
        set => SetValue(PieChart.TooltipPositionProperty, value);
    }

    /// <inheritdoc cref="P:LiveChartsCore.Kernel.Sketches.IChartView`1.TooltipBackgroundPaint" />
    public IPaint<SkiaSharpDrawingContext>? TooltipBackgroundPaint
    {
        get { return (IPaint<SkiaSharpDrawingContext>)GetValue(PieChart.TooltipBackgroundPaintProperty); }
        set { SetValue(PieChart.TooltipBackgroundPaintProperty, (object)value); }
    }

    /// <inheritdoc cref="P:LiveChartsCore.Kernel.Sketches.IChartView`1.TooltipTextPaint" />
    public IPaint<SkiaSharpDrawingContext>? TooltipTextPaint
    {
        get { return (IPaint<SkiaSharpDrawingContext>)GetValue(PieChart.TooltipTextPaintProperty); }
        set => SetValue(PieChart.TooltipTextPaintProperty, (object)value);
    }

    /// <inheritdoc cref="P:LiveChartsCore.Kernel.Sketches.IChartView`1.TooltipTextSize" />
    public double? TooltipTextSize
    {
        get => (double?)GetValue(PieChart.TooltipTextSizeProperty);
        set => SetValue(PieChart.TooltipTextSizeProperty, value);
    }

    protected IChartTooltip<SkiaSharpDrawingContext>? tooltip;

    /// <inheritdoc cref="P:LiveChartsCore.Kernel.Sketches.IChartView`1.Tooltip" />
    public IChartTooltip<SkiaSharpDrawingContext>? Tooltip
    {
        get => tooltip;
        set => tooltip = value;
    }

    public static readonly AvaloniaProperty<VisualElement<SkiaSharpDrawingContext>?> TitleProperty =
        AvaloniaProperty.Register<LivePieChartExt, VisualElement<SkiaSharpDrawingContext>>(nameof(Title),
            inherits: true);

    /// <summary>The series property</summary>
    public static readonly AvaloniaProperty<IEnumerable<ISeries>> SeriesProperty =
        AvaloniaProperty.Register<LivePieChartExt, IEnumerable<ISeries>>(nameof(Series), new List<ISeries>(), true);

    /// <summary>The visual elements property</summary>


    /// <inheritdoc cref="P:LiveChartsCore.Kernel.Sketches.IChartView`1.Title" />
    public VisualElement<SkiaSharpDrawingContext>? Title
    {
        get { return (VisualElement<SkiaSharpDrawingContext>)GetValue(PieChart.TitleProperty); }
        set => SetValue(PieChart.TitleProperty, (object)value);
    }

    /// <inheritdoc cref="P:LiveChartsCore.Kernel.Sketches.IPieChartView`1.Series" />
    public IEnumerable<ISeries> Series
    {
        get => (IEnumerable<ISeries>)GetValue(PieChart.SeriesProperty);
        set => SetValue(PieChart.SeriesProperty, value);
    }

    #region Source

    public IEnumerable Source
    {
        get => GetValue(SourceProperty);
        set => SetValue(SourceProperty, value);
    }

    public static readonly StyledProperty<IEnumerable> SourceProperty =
        AvaloniaProperty.Register<LivePieChartExt, IEnumerable>(nameof(Source));

    private async void OnSourceChanged()
    {
        if (Source is INotifyCollectionChanged collection)
        {
            collection.CollectionChanged += async (s, o) =>
            {
                switch (o.Action)
                {
                    case NotifyCollectionChangedAction.Add:
                        foreach (var item in o.NewItems)
                        {
                            await AddSeriesForItem(item).ConfigureAwait(false);
                        }

                        break;
                    case NotifyCollectionChangedAction.Remove:
                        foreach (var item in o.OldItems)
                        {
                            RemoveSeriesForItem(item);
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

    public Func<object, IPieSeries<SkiaSharpDrawingContext>> SeriesGetter
    {
        get => GetValue(SeriesGetterProperty);
        set => SetValue(SeriesGetterProperty, value);
    }

    public static readonly StyledProperty<Func<object, IPieSeries<SkiaSharpDrawingContext>>> SeriesGetterProperty =
        AvaloniaProperty.Register<LivePieChartExt, Func<object, IPieSeries<SkiaSharpDrawingContext>>>(
            nameof(SeriesGetter));

    private async void OnSeriesGetterChanged()
    {
        await GenerateSeries().ConfigureAwait(false);
    }

    #endregion

    public static readonly DirectProperty<LivePieChartExt, Dock> LegendPositionAdjustedProperty =
        AvaloniaProperty.RegisterDirect<LivePieChartExt, Dock>(nameof(LegendPosition),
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
    public static readonly AvaloniaProperty<TooltipPosition> TooltipPositionProperty =
        AvaloniaProperty.Register<LivePieChartExt, TooltipPosition>(nameof(TooltipPosition),
            LiveCharts.DefaultSettings.TooltipPosition, true);

    /// <summary>The tooltip background paint property</summary>
    public static readonly AvaloniaProperty<IPaint<SkiaSharpDrawingContext>?> TooltipBackgroundPaintProperty =
        AvaloniaProperty.Register<LivePieChartExt, IPaint<SkiaSharpDrawingContext>>(nameof(TooltipBackgroundPaint),
            (IPaint<SkiaSharpDrawingContext>)LiveCharts.DefaultSettings.TooltipBackgroundPaint, true);

    /// <summary>The tooltip text paint property</summary>
    public static readonly AvaloniaProperty<IPaint<SkiaSharpDrawingContext>?> TooltipTextPaintProperty =
        AvaloniaProperty.Register<LivePieChartExt, IPaint<SkiaSharpDrawingContext>>(nameof(TooltipTextPaint),
            (IPaint<SkiaSharpDrawingContext>)LiveCharts.DefaultSettings.TooltipTextPaint, true);

    /// <summary>The tooltip text size property</summary>
    public static readonly AvaloniaProperty<double?> TooltipTextSizeProperty =
        AvaloniaProperty.Register<LivePieChartExt, double?>(nameof(TooltipTextSize),
            LiveCharts.DefaultSettings.TooltipTextSize, true);

    /// <summary>The legend position property</summary>
    public static readonly AvaloniaProperty<LegendPosition> LegendPositionProperty =
        AvaloniaProperty.Register<LivePieChartExt, LegendPosition>(nameof(LegendPosition),
            LiveCharts.DefaultSettings.LegendPosition, true);

    /// <summary>The legend background paint property</summary>
    public static readonly AvaloniaProperty<IPaint<SkiaSharpDrawingContext>?> LegendBackgroundPaintProperty =
        AvaloniaProperty.Register<LivePieChartExt, IPaint<SkiaSharpDrawingContext>>(nameof(LegendBackgroundPaint),
            (IPaint<SkiaSharpDrawingContext>)LiveCharts.DefaultSettings.LegendBackgroundPaint, true);

    /// <summary>The legend text paint property</summary>
    public static readonly AvaloniaProperty<IPaint<SkiaSharpDrawingContext>?> LegendTextPaintProperty =
        AvaloniaProperty.Register<LivePieChartExt, IPaint<SkiaSharpDrawingContext>>(nameof(LegendTextPaint),
            (IPaint<SkiaSharpDrawingContext>)LiveCharts.DefaultSettings.LegendTextPaint, true);

    /// <summary>The legend text size property</summary>
    public static readonly AvaloniaProperty<double?> LegendTextSizeProperty =
        AvaloniaProperty.Register<LivePieChartExt, double?>(nameof(LegendTextSize),
            LiveCharts.DefaultSettings.LegendTextSize, true);

    /// <inheritdoc cref="P:LiveChartsCore.Kernel.Sketches.IChartView.LegendPosition" />
    public LegendPosition LegendPosition
    {
        get => (LegendPosition)GetValue(PieChart.LegendPositionProperty);
        set => SetValue(PieChart.LegendPositionProperty, value);
    }

    /// <inheritdoc cref="P:LiveChartsCore.Kernel.Sketches.IChartView`1.LegendBackgroundPaint" />
    public IPaint<SkiaSharpDrawingContext>? LegendBackgroundPaint
    {
        get { return (IPaint<SkiaSharpDrawingContext>)GetValue(PieChart.LegendBackgroundPaintProperty); }
        set { SetValue(PieChart.LegendBackgroundPaintProperty, (object)value); }
    }

    /// <inheritdoc cref="P:LiveChartsCore.Kernel.Sketches.IChartView`1.LegendTextPaint" />
    public IPaint<SkiaSharpDrawingContext>? LegendTextPaint
    {
        get { return (IPaint<SkiaSharpDrawingContext>)GetValue(PieChart.LegendTextPaintProperty); }
        set => SetValue(PieChart.LegendTextPaintProperty, (object)value);
    }

    /// <inheritdoc cref="P:LiveChartsCore.Kernel.Sketches.IChartView`1.LegendTextSize" />
    public double? LegendTextSize
    {
        get => (double?)GetValue(PieChart.LegendTextSizeProperty);
        set => SetValue(PieChart.LegendTextSizeProperty, value);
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
        if (property != PieChart.LegendPositionProperty)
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

        RaisePropertyChanged(LegendPositionAdjustedProperty, default, LegendPositionAdjusted);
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
        }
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