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

public class LivePieChartExt : TemplatedControl
{
    private PieChart? _chart;
    //protected override Type StyleKeyOverride { get; } = typeof(PieChart);

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        _chart = e.NameScope.Find<PieChart?>("PART_PieChart");
    }

    public static readonly StyledProperty<IDataTemplate> LegendTemplateProperty = AvaloniaProperty.Register<LivePieChartExt, IDataTemplate>(nameof (LegendTemplate));
    
    public IDataTemplate LegendTemplate
    {
        get => GetValue(LegendTemplateProperty);
        set => SetValue(LegendTemplateProperty, value);
    }

    /// <inheritdoc cref="P:LiveChartsCore.Kernel.Sketches.IChartView.TooltipPosition" />
    public TooltipPosition TooltipPosition
    {
        get => (TooltipPosition) GetValue(PieChart.TooltipPositionProperty);
        set => SetValue(PieChart.TooltipPositionProperty, value);
    }

    /// <inheritdoc cref="P:LiveChartsCore.Kernel.Sketches.IChartView`1.TooltipBackgroundPaint" />
    public IPaint<SkiaSharpDrawingContext>? TooltipBackgroundPaint
    {
        get
        {
            return (IPaint<SkiaSharpDrawingContext>) GetValue(PieChart.TooltipBackgroundPaintProperty);
        }
        set
        {
            SetValue(PieChart.TooltipBackgroundPaintProperty, (object) value);
        }
    }

    /// <inheritdoc cref="P:LiveChartsCore.Kernel.Sketches.IChartView`1.TooltipTextPaint" />
    public IPaint<SkiaSharpDrawingContext>? TooltipTextPaint
    {
        get
        {
            return (IPaint<SkiaSharpDrawingContext>) GetValue(PieChart.TooltipTextPaintProperty);
        }
        set => SetValue(PieChart.TooltipTextPaintProperty, (object) value);
    }

    /// <inheritdoc cref="P:LiveChartsCore.Kernel.Sketches.IChartView`1.TooltipTextSize" />
    public double? TooltipTextSize
    {
        get => (double?) GetValue(PieChart.TooltipTextSizeProperty);
        set => SetValue(PieChart.TooltipTextSizeProperty, value);
    }

    protected IChartTooltip<SkiaSharpDrawingContext>? tooltip;
    /// <inheritdoc cref="P:LiveChartsCore.Kernel.Sketches.IChartView`1.Tooltip" />
    public IChartTooltip<SkiaSharpDrawingContext>? Tooltip
    {
        get => tooltip;
        set => tooltip = value;
    }
    
    public static readonly AvaloniaProperty<VisualElement<SkiaSharpDrawingContext>?> TitleProperty = AvaloniaProperty.Register<LivePieChartExt, VisualElement<SkiaSharpDrawingContext>>(nameof (Title), inherits: true);
    /// <summary>The series property</summary>
    public static readonly AvaloniaProperty<IEnumerable<ISeries>> SeriesProperty = AvaloniaProperty.Register<LivePieChartExt, IEnumerable<ISeries>>(nameof (Series), new List<ISeries>(), true);
    /// <summary>The visual elements property</summary>
    
    
    /// <inheritdoc cref="P:LiveChartsCore.Kernel.Sketches.IChartView`1.Title" />
    public VisualElement<SkiaSharpDrawingContext>? Title
    {
        get
        {
            return (VisualElement<SkiaSharpDrawingContext>) GetValue(PieChart.TitleProperty);
        }
        set => SetValue(PieChart.TitleProperty, (object) value);
    }

    /// <inheritdoc cref="P:LiveChartsCore.Kernel.Sketches.IPieChartView`1.Series" />
    public IEnumerable<ISeries> Series
    {
        get => (IEnumerable<ISeries>) GetValue(PieChart.SeriesProperty);
        set => SetValue(PieChart.SeriesProperty, value);
    }

    #region Source
    public IEnumerable Source
    {
        get => GetValue(SourceProperty);
        set => SetValue(SourceProperty, value);
    }

    public static readonly StyledProperty<IEnumerable> SourceProperty = AvaloniaProperty.Register<LivePieChartExt,IEnumerable>(nameof(Source));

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
    public Func<object, IPieSeries<SkiaSharpDrawingContext>> SeriesGetter
    {
        get => GetValue(SeriesGetterProperty);
        set => SetValue(SeriesGetterProperty, value);
    }

    public static readonly StyledProperty<Func<object, IPieSeries<SkiaSharpDrawingContext>>> SeriesGetterProperty = AvaloniaProperty.Register<LivePieChartExt,Func<object, IPieSeries<SkiaSharpDrawingContext>>>(nameof(SeriesGetter));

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
    public static readonly AvaloniaProperty<TooltipPosition> TooltipPositionProperty = AvaloniaProperty.Register<LivePieChartExt, TooltipPosition>(nameof (TooltipPosition), LiveCharts.DefaultSettings.TooltipPosition, true);
    /// <summary>The tooltip background paint property</summary>
    public static readonly AvaloniaProperty<IPaint<SkiaSharpDrawingContext>?> TooltipBackgroundPaintProperty = AvaloniaProperty.Register<LivePieChartExt, IPaint<SkiaSharpDrawingContext>>(nameof (TooltipBackgroundPaint), (IPaint<SkiaSharpDrawingContext>) LiveCharts.DefaultSettings.TooltipBackgroundPaint, true);
    /// <summary>The tooltip text paint property</summary>
    public static readonly AvaloniaProperty<IPaint<SkiaSharpDrawingContext>?> TooltipTextPaintProperty = AvaloniaProperty.Register<LivePieChartExt, IPaint<SkiaSharpDrawingContext>>(nameof (TooltipTextPaint), (IPaint<SkiaSharpDrawingContext>) LiveCharts.DefaultSettings.TooltipTextPaint, true);
    /// <summary>The tooltip text size property</summary>
    public static readonly AvaloniaProperty<double?> TooltipTextSizeProperty = AvaloniaProperty.Register<LivePieChartExt, double?>(nameof (TooltipTextSize), LiveCharts.DefaultSettings.TooltipTextSize, true);
    /// <summary>The legend position property</summary>
    public static readonly AvaloniaProperty<LegendPosition> LegendPositionProperty = AvaloniaProperty.Register<LivePieChartExt, LegendPosition>(nameof (LegendPosition), LiveCharts.DefaultSettings.LegendPosition, true);
    /// <summary>The legend background paint property</summary>
    public static readonly AvaloniaProperty<IPaint<SkiaSharpDrawingContext>?> LegendBackgroundPaintProperty = AvaloniaProperty.Register<LivePieChartExt, IPaint<SkiaSharpDrawingContext>>(nameof (LegendBackgroundPaint), (IPaint<SkiaSharpDrawingContext>) LiveCharts.DefaultSettings.LegendBackgroundPaint, true);
    /// <summary>The legend text paint property</summary>
    public static readonly AvaloniaProperty<IPaint<SkiaSharpDrawingContext>?> LegendTextPaintProperty = AvaloniaProperty.Register<LivePieChartExt, IPaint<SkiaSharpDrawingContext>>(nameof (LegendTextPaint), (IPaint<SkiaSharpDrawingContext>) LiveCharts.DefaultSettings.LegendTextPaint, true);
    /// <summary>The legend text size property</summary>
    public static readonly AvaloniaProperty<double?> LegendTextSizeProperty = AvaloniaProperty.Register<LivePieChartExt, double?>(nameof (LegendTextSize), LiveCharts.DefaultSettings.LegendTextSize, true);
    
    /// <inheritdoc cref="P:LiveChartsCore.Kernel.Sketches.IChartView.LegendPosition" />
    public LegendPosition LegendPosition
    {
      get => (LegendPosition) GetValue(PieChart.LegendPositionProperty);
      set => SetValue(PieChart.LegendPositionProperty, value);
    }

    /// <inheritdoc cref="P:LiveChartsCore.Kernel.Sketches.IChartView`1.LegendBackgroundPaint" />
    public IPaint<SkiaSharpDrawingContext>? LegendBackgroundPaint
    {
      get
      {
        return (IPaint<SkiaSharpDrawingContext>) GetValue(PieChart.LegendBackgroundPaintProperty);
      }
      set
      {
        SetValue(PieChart.LegendBackgroundPaintProperty, (object) value);
      }
    }

    /// <inheritdoc cref="P:LiveChartsCore.Kernel.Sketches.IChartView`1.LegendTextPaint" />
    public IPaint<SkiaSharpDrawingContext>? LegendTextPaint
    {
      get
      {
        return (IPaint<SkiaSharpDrawingContext>) GetValue(PieChart.LegendTextPaintProperty);
      }
      set => SetValue(PieChart.LegendTextPaintProperty, (object) value);
    }

    /// <inheritdoc cref="P:LiveChartsCore.Kernel.Sketches.IChartView`1.LegendTextSize" />
    public double? LegendTextSize
    {
      get => (double?) GetValue(PieChart.LegendTextSizeProperty);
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

/*
using System.Collections.Specialized;
using CommunityToolkit.WinUI;
using DailyTracker.Base.Application.UtilityRecords.Charting.ChartingView;

namespace DailyTracker.Controls;

public class LivePieChartExt : SfCircularChart
{
    public LivePieChartExt()
    {
    }

    #region Source
    public IEnumerable Source
    {
        get => (IEnumerable)GetValue(SourceProperty);
        set => SetValue(SourceProperty, value);
    }

    public static readonly DependencyProperty SourceProperty =
    DependencyProperty.Register(nameof(Source), typeof(IEnumerable), typeof(LivePieChartExt), new PropertyMetadata(null, OnSourceChanged));

    private static async void OnSourceChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (e.NewValue is INotifyCollectionChanged collection)
        {
            collection.CollectionChanged += async (s, o) =>
            {
                switch (o.Action)
                {
                    case NotifyCollectionChangedAction.Add:
                        var enumerator = o.NewItems.GetEnumerator();
                        while (enumerator.MoveNext())
                        {
                            await (d as LivePieChartExt).AddSeriesForItem(enumerator.Current).ConfigureAwait(false);
                        }
                        break;
                    case NotifyCollectionChangedAction.Remove:
                        enumerator = o.OldItems.GetEnumerator();
                        while (enumerator.MoveNext())
                        {
                            (d as LivePieChartExt).RemoveSeriesForItem(enumerator.Current);
                        }
                        break;
                    default:
                        await (d as LivePieChartExt).GenerateSeries().ConfigureAwait(false);
                        break;
                }
            };
        }
        await (d as LivePieChartExt).GenerateSeries().ConfigureAwait(false);
    }
    #endregion

    #region SeriesTemplateSelector
    public DataTemplateSelector SeriesTemplateSelector
    {
        get => (DataTemplateSelector)GetValue(SeriesTemplateSelectorProperty);
        set => SetValue(SeriesTemplateSelectorProperty, value);
    }

    public static readonly DependencyProperty SeriesTemplateSelectorProperty =
    DependencyProperty.Register(nameof(SeriesTemplateSelector), typeof(DataTemplateSelector), typeof(LivePieChartExt), new PropertyMetadata(null, OnTemplateChanged));
    #endregion

    #region SeriesTemplate
    public DataTemplate SeriesTemplate
    {
        get => (DataTemplate)GetValue(SeriesTemplateProperty);
        set => SetValue(SeriesTemplateProperty, value);
    }

    public static readonly DependencyProperty SeriesTemplateProperty =
    DependencyProperty.Register(nameof(SeriesTemplate), typeof(DataTemplate), typeof(LivePieChartExt), new PropertyMetadata(null, OnTemplateChanged));

    private static async void OnTemplateChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        await (d as LivePieChartExt).GenerateSeries().ConfigureAwait(false);
    }
    #endregion

    private async Task GenerateSeries()
    {
        if (!DispatcherQueue.HasThreadAccess)
        {
            await DispatcherQueue.EnqueueAsync(GenerateSeries).ConfigureAwait(false);
            return;
        }

        Series.Clear();

        if (Source == null || (SeriesTemplate == null && SeriesTemplateSelector == null))
        {
            return;
        }

        var commonItemsSource = Source.GetEnumerator();
        while (commonItemsSource.MoveNext())
        {
            await AddSeriesForItem(commonItemsSource.Current).ConfigureAwait(false);
        };
    }

    private DataTemplate GetSeriesTemplate(object currentItem)
    {
        if (SeriesTemplateSelector != null && currentItem is IChartTypeItem chartItem)
        {
            return SeriesTemplateSelector.SelectTemplate(chartItem);
        }
        else
        {
            return SeriesTemplate;
        }
    }

    private async Task AddSeriesForItem(object item)
    {
        await DispatcherQueue.EnqueueAsync(() =>
        {
            if (GetSeriesTemplate(item).LoadContent() is not CircularSeries _series)
            {
                return;
            }
            _series.DataContext = item;
            Series.Add(_series);
        })
        .ConfigureAwait(false);
    }

    private bool RemoveSeriesForItem(object item) =>
        Series.Remove(Series.FirstOrDefault(_ => _.DataContext == item));
}
*/