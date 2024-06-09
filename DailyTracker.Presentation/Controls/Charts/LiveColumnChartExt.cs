using System.Collections.Specialized;
using Avalonia.Controls.Primitives;
using Avalonia.Controls.Templates;
using Avalonia.Metadata;
using LiveChartsCore;
using LiveChartsCore.Drawing;
using LiveChartsCore.Kernel.Sketches;
using LiveChartsCore.Measure;
using LiveChartsCore.SkiaSharpView.Avalonia;
using LiveChartsCore.SkiaSharpView.Drawing;
using LiveChartsCore.VisualElements;

namespace DailyTracker.Controls;

public partial class LiveCartesianChartExt : TemplatedControl
{
    private CartesianChart? _chart;
    //protected override Type StyleKeyOverride { get; } = typeof(ColumnChart);

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        
        _chart = e.NameScope.Find<CartesianChart?>("PART_ColumnChart");
        OnChartUpdated();
    }

    private bool _initiated;
    private void OnChartUpdated(bool @override = false)
    {
        if (_initiated && !@override)
        {
            return;
        }
        
        UpdateAdjustedLegendPosition();
        UpdateInternalSeries();
        _initiated = true;
    }

    public RelayCommand<decimal?> ToggleVisiblityCommand => new RelayCommand<decimal?>(ToggleVisiblity);
    
    private void ToggleVisiblity(decimal? arg)
    {
        var contc = _chart?.Series?.OfType<ISeries>().ToList();

        int index = (int)arg;
        
        if (contc?.Count > index)
        {
            contc[index].IsVisible = !contc[index].IsVisible;
        }    
    }
    
    // public static readonly StyledProperty<ControlTheme> ChartThemeProperty = AvaloniaProperty.Register<LiveCartesianChartExt, ControlTheme>(nameof (ChartTheme), null);
    // public ControlTheme ChartTheme
    // {
    //     get => GetValue(ChartThemeProperty);
    //     set => SetValue(ChartThemeProperty, value);
    // }

    public static readonly StyledProperty<TooltipFindingStrategy> TooltipFindingStrategyProperty = AvaloniaProperty.Register<LiveCartesianChartExt, TooltipFindingStrategy>(nameof (TooltipFindingStrategy), TooltipFindingStrategy.CompareAllTakeClosest);
    public TooltipFindingStrategy TooltipFindingStrategy
    {
        get => GetValue(TooltipFindingStrategyProperty);
        set => SetValue(TooltipFindingStrategyProperty, value);
    }
    
    public static readonly StyledProperty<ZoomAndPanMode> ZoomModeProperty = AvaloniaProperty.Register<LiveCartesianChartExt, ZoomAndPanMode>(nameof (ZoomMode), ZoomAndPanMode.Both);
    public ZoomAndPanMode ZoomMode
    {
        get => GetValue(ZoomModeProperty);
        set => SetValue(ZoomModeProperty, value);
    }

    public static readonly StyledProperty<IDataTemplate> LegendTemplateProperty = AvaloniaProperty.Register<LiveCartesianChartExt, IDataTemplate>(nameof (LegendTemplate));
    
    public IDataTemplate LegendTemplate
    {
        get => GetValue(LegendTemplateProperty);
        set => SetValue(LegendTemplateProperty, value);
    }

    public static readonly StyledProperty<IEnumerable<ICartesianAxis>> XAxesProperty = AvaloniaProperty.Register<LiveCartesianChartExt, IEnumerable<ICartesianAxis>>(nameof (XAxes), []);
    /// <summary>The y axes property</summary>
    public static readonly StyledProperty<IEnumerable<ICartesianAxis>> YAxesProperty = AvaloniaProperty.Register<LiveCartesianChartExt, IEnumerable<ICartesianAxis>>(nameof (YAxes), []);
    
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
    
    public static readonly AvaloniaProperty<VisualElement<SkiaSharpDrawingContext>?> TitleProperty = AvaloniaProperty.Register<LiveCartesianChartExt, VisualElement<SkiaSharpDrawingContext>>(nameof (Title), inherits: true);
    /// <summary>The series property</summary>
    public static readonly AvaloniaProperty<IEnumerable<ISeries>> SeriesProperty = AvaloniaProperty.Register<LiveCartesianChartExt, IEnumerable<ISeries>>(nameof (Series), new ObservableCollection<ISeries>(), true);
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

    public static readonly StyledProperty<IEnumerable> SourceProperty = AvaloniaProperty.Register<LiveCartesianChartExt,IEnumerable>(nameof(Source));

    private async void OnSourceChanged(AvaloniaPropertyChangedEventArgs args)
    {
        if (args.OldValue is INotifyCollectionChanged oldCollection)
        {
            oldCollection.CollectionChanged -= OnSourceCollectionChanged;
        }
        
        if (Source is INotifyCollectionChanged collection)
        {
            collection.CollectionChanged += OnSourceCollectionChanged;
        }

        UpdateInternalSeries();
        return;

        async void OnSourceCollectionChanged(object? s, NotifyCollectionChangedEventArgs o)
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
        }
    }

    private async void UpdateInternalSeries()
    {
        if (_chart == null)
        {
            return;
        }

        _chart.Series = new ObservableCollection<ISeries>();
        await GenerateSeries().ConfigureAwait(false);
    }
    #endregion

    #region SeriesTemplate
    public Func<object, ICartesianSeries<SkiaSharpDrawingContext>> SeriesGetter
    {
        get => GetValue(SeriesGetterProperty);
        set => SetValue(SeriesGetterProperty, value);
    }

    public static readonly StyledProperty<Func<object, ICartesianSeries<SkiaSharpDrawingContext>>> SeriesGetterProperty = AvaloniaProperty.Register<LiveCartesianChartExt,Func<object, ICartesianSeries<SkiaSharpDrawingContext>>>(nameof(SeriesGetter));

    private async void OnSeriesGetterChanged()
    {
        await GenerateSeries().ConfigureAwait(false);
    }
    #endregion

    public static readonly DirectProperty<LiveCartesianChartExt, Dock> LegendPositionAdjustedProperty =
        AvaloniaProperty.RegisterDirect<LiveCartesianChartExt, Dock>(nameof(LegendPosition),
            owner => owner.LegendPositionAdjusted);
    
    public Dock LegendPositionAdjusted { get; set; }
    
    /// <summary>The tool tip position property</summary>
    public static readonly AvaloniaProperty<TooltipPosition> TooltipPositionProperty = AvaloniaProperty.Register<LiveCartesianChartExt, TooltipPosition>(nameof (TooltipPosition), LiveCharts.DefaultSettings.TooltipPosition, true);
    /// <summary>The tooltip background paint property</summary>
    public static readonly AvaloniaProperty<IPaint<SkiaSharpDrawingContext>?> TooltipBackgroundPaintProperty = AvaloniaProperty.Register<LiveCartesianChartExt, IPaint<SkiaSharpDrawingContext>>(nameof (TooltipBackgroundPaint), (IPaint<SkiaSharpDrawingContext>) LiveCharts.DefaultSettings.TooltipBackgroundPaint, true);
    /// <summary>The tooltip text paint property</summary>
    public static readonly AvaloniaProperty<IPaint<SkiaSharpDrawingContext>?> TooltipTextPaintProperty = AvaloniaProperty.Register<LiveCartesianChartExt, IPaint<SkiaSharpDrawingContext>>(nameof (TooltipTextPaint), (IPaint<SkiaSharpDrawingContext>) LiveCharts.DefaultSettings.TooltipTextPaint, true);
    /// <summary>The tooltip text size property</summary>
    public static readonly AvaloniaProperty<double?> TooltipTextSizeProperty = AvaloniaProperty.Register<LiveCartesianChartExt, double?>(nameof (TooltipTextSize), LiveCharts.DefaultSettings.TooltipTextSize, true);
    /// <summary>The legend position property</summary>
    public static readonly AvaloniaProperty<LegendPosition> LegendPositionProperty = AvaloniaProperty.Register<LiveCartesianChartExt, LegendPosition>(nameof (LegendPosition), LiveCharts.DefaultSettings.LegendPosition, true);
    /// <summary>The legend background paint property</summary>
    public static readonly AvaloniaProperty<IPaint<SkiaSharpDrawingContext>?> LegendBackgroundPaintProperty = AvaloniaProperty.Register<LiveCartesianChartExt, IPaint<SkiaSharpDrawingContext>>(nameof (LegendBackgroundPaint), (IPaint<SkiaSharpDrawingContext>) LiveCharts.DefaultSettings.LegendBackgroundPaint, true);
    /// <summary>The legend text paint property</summary>
    public static readonly AvaloniaProperty<IPaint<SkiaSharpDrawingContext>?> LegendTextPaintProperty = AvaloniaProperty.Register<LiveCartesianChartExt, IPaint<SkiaSharpDrawingContext>>(nameof (LegendTextPaint), (IPaint<SkiaSharpDrawingContext>) LiveCharts.DefaultSettings.LegendTextPaint, true);
    /// <summary>The legend text size property</summary>
    public static readonly AvaloniaProperty<double?> LegendTextSizeProperty = AvaloniaProperty.Register<LiveCartesianChartExt, double?>(nameof (LegendTextSize), LiveCharts.DefaultSettings.LegendTextSize, true);
    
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
        HandleSourceChanged(change);
        HandleSeriesTemplateChanged(change.Property);
    }

    private void HandleLegendPositionChanged(AvaloniaProperty property)
    {
        if (property != CartesianChart.LegendPositionProperty || _chart is null)
        {
            return;
        }

        UpdateAdjustedLegendPosition();
    }

    private void UpdateAdjustedLegendPosition()
    {
        LegendPositionAdjusted = LegendPosition switch
        {
            LegendPosition.Hidden => Dock.Top,
            LegendPosition.Top => Dock.Top,
            LegendPosition.Left => Dock.Left,
            LegendPosition.Right => Dock.Right,
            LegendPosition.Bottom => Dock.Bottom,
            _ => Dock.Left
        };

        RaisePropertyChanged(LegendPositionAdjustedProperty, default,LegendPositionAdjusted);
    }

    private void HandleSourceChanged(AvaloniaPropertyChangedEventArgs args)
    {
        if (args.Property != SourceProperty)
        {
            return;
        }

        OnSourceChanged(args);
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

        Series = new ObservableCollection<ISeries>();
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

        var series = SeriesGetter(item);
        series.Tag = item;

        //series.PropertyChanged += HandleSeriesIsVisibleChanged;
        
        if (_chart?.Series is ICollection<ISeries> seriesList)
        {
            seriesList.Add(series);
        }
        
        return Task.CompletedTask;
    }

    // void HandleSeriesIsVisibleChanged(object sender, PropertyChangedEventArgs args)
    // {
    //     if (args.PropertyName != nameof(ISeries.IsVisible))
    //     {
    //         return;
    //     }
    //     
    //     _chart?.InvalidateVisual();
    //     _chart?.InvalidateArrange();
    //     _chart?.InvalidateMeasure();
    // }
    
    private bool RemoveSeriesForItem(object item)
    {
        if (_chart?.Series is not ICollection<ISeries> seriesList)
        {
            return false;
        }

        var toRemove = seriesList.FirstOrDefault(s =>
            (s is ICartesianSeries<SkiaSharpDrawingContext> cartesianSeries && cartesianSeries.Tag == item) ||
            s.Equals(SeriesGetter(item)));

        // if (toRemove is ICartesianSeries<SkiaSharpDrawingContext> toRemoveCasted)
        // {
        //     toRemoveCasted.PropertyChanged -= HandleSeriesIsVisibleChanged;
        // }
        
        return toRemove is not null && seriesList.Remove(toRemove);
    }
}

public partial class CustomLiveCartesian : CartesianChart
{
    //protected override Type StyleKeyOverride { get; } = typeof(CustomLiveCartesian);
    
    private CartesianChart? _chart;

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);

        _chart = e.NameScope.Find<CartesianChart?>("PART_ColumnChart");
        //OnChartUpdated();
    }

    private bool _initiated;
    private void OnChartUpdated(bool @override = false)
    {
        if (_initiated && !@override)
        {
            return;
        }
        
        UpdateInternalSeries();
        _initiated = true;
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        HandleSourceChanged(change);
        HandleSeriesTemplateChanged(change.Property);
    }

    public RelayCommand<decimal?> ToggleVisiblityCommand => new RelayCommand<decimal?>(ToggleVisiblity);
    
    private void ToggleVisiblity(decimal? arg)
    {
        var contc = _chart?.Series?.OfType<ISeries>().ToList();

        int index = (int)arg;
        
        if (contc?.Count > index)
        {
            contc[index].IsVisible = !contc[index].IsVisible;
        }    
    }

    #region Source
    public IEnumerable Source
    {
        get => GetValue(SourceProperty);
        set => SetValue(SourceProperty, value);
    }

    public static readonly StyledProperty<IEnumerable> SourceProperty = AvaloniaProperty.Register<CustomLiveCartesian,IEnumerable>(nameof(Source));

    private async void OnSourceChanged(AvaloniaPropertyChangedEventArgs args)
    {
        if (args.OldValue is INotifyCollectionChanged oldCollection)
        {
            oldCollection.CollectionChanged -= OnSourceCollectionChanged;
        }
        
        if (Source is INotifyCollectionChanged collection)
        {
            collection.CollectionChanged += OnSourceCollectionChanged;
        }

        UpdateInternalSeries();
        return;

        async void OnSourceCollectionChanged(object? s, NotifyCollectionChangedEventArgs o)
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
        }
    }

    private async void UpdateInternalSeries()
    {
        if (_chart is null)
        {
            return;
        }
        
        _chart.Series = new ObservableCollection<ISeries>();
        await GenerateSeries().ConfigureAwait(false);
    }
    #endregion

    #region SeriesTemplate
    public Func<object, ICartesianSeries<SkiaSharpDrawingContext>> SeriesGetter
    {
        get => GetValue(SeriesGetterProperty);
        set => SetValue(SeriesGetterProperty, value);
    }

    public static readonly StyledProperty<Func<object, ICartesianSeries<SkiaSharpDrawingContext>>> SeriesGetterProperty = AvaloniaProperty.Register<CustomLiveCartesian,Func<object, ICartesianSeries<SkiaSharpDrawingContext>>>(nameof(SeriesGetter));

    private async void OnSeriesGetterChanged()
    {
        await GenerateSeries().ConfigureAwait(false);
    }
    #endregion

    private void HandleSourceChanged(AvaloniaPropertyChangedEventArgs args)
    {
        if (args.Property != SourceProperty)
        {
            return;
        }

        OnSourceChanged(args);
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
        if (_chart is null)
        {
            return;
        }
        
        if (!Dispatcher.UIThread.CheckAccess())
        {
            await Dispatcher.UIThread.InvokeAsync(GenerateSeries);
            return;
        }

        _chart.Series = new ObservableCollection<ISeries>();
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
        if (_chart is null)
        {
            return Task.CompletedTask;
        }
        
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => AddSeriesForItem(item));
        }

        var series = SeriesGetter(item);
        series.Tag = item;

        //series.PropertyChanged += HandleSeriesIsVisibleChanged;
        
        if (_chart.Series is ICollection<ISeries> seriesList)
        {
            seriesList.Add(series);
        }
        
        return Task.CompletedTask;
    }

    private bool RemoveSeriesForItem(object item)
    {
        if (_chart.Series is not ICollection<ISeries> seriesList)
        {
            return false;
        }

        var toRemove = seriesList.FirstOrDefault(s =>
            (s is ICartesianSeries<SkiaSharpDrawingContext> cartesianSeries && cartesianSeries.Tag == item) ||
            s.Equals(SeriesGetter(item)));

        // if (toRemove is ICartesianSeries<SkiaSharpDrawingContext> toRemoveCasted)
        // {
        //     toRemoveCasted.PropertyChanged -= HandleSeriesIsVisibleChanged;
        // }
        
        return toRemove is not null && seriesList.Remove(toRemove);
    }
}

public partial class LiveChartWrapper : TemplatedControl
{
    public static readonly StyledProperty<IDataTemplate> LegendTemplateProperty = AvaloniaProperty.Register<LiveChartWrapper, IDataTemplate>(nameof (LegendTemplate));
    
    public IDataTemplate LegendTemplate
    {
        get => GetValue(LegendTemplateProperty);
        set => SetValue(LegendTemplateProperty, value);
    }

    public static readonly StyledProperty<Dock> LegendPositionAdjustedProperty = AvaloniaProperty.Register<LiveChartWrapper, Dock>(nameof(LegendPositionAdjusted));
    
    public Dock LegendPositionAdjusted
    {
        get => GetValue(LegendPositionAdjustedProperty);
        set => SetValue(LegendPositionAdjustedProperty, value);
    }

    public static readonly DirectProperty<LiveChartWrapper, IEnumerable<ISeries>> SeriesProperty =
        AvaloniaProperty.RegisterDirect<LiveChartWrapper, IEnumerable<ISeries>>(nameof(Series),
            owner => owner.Series);
    
    public IEnumerable<ISeries> Series { get; set; }

    #region WrappedChart
    public static readonly StyledProperty<IChartView<SkiaSharpDrawingContext>?> WrappedChartProperty = AvaloniaProperty.Register<LiveChartWrapper, IChartView<SkiaSharpDrawingContext>?>(nameof(WrappedChart));

    [Content]
    public IChartView<SkiaSharpDrawingContext>? WrappedChart
    {
        get => GetValue(WrappedChartProperty);
        set => SetValue(WrappedChartProperty, value);
    }

    private void OnWrappedChartChanged(AvaloniaPropertyChangedEventArgs args)
    {
        if (args.OldValue is INotifyPropertyChanged oldInpc)
        {
            oldInpc.PropertyChanged -= MonitorWrappedChart;
        }
        
        if (WrappedChart is INotifyPropertyChanged inpc)
        {
            inpc.PropertyChanged += MonitorWrappedChart;
        }
    }

    private void MonitorWrappedChart(object? sender, PropertyChangedEventArgs e)
    {
        HandleSeriesChanged(e.PropertyName);
        //HandleLegendPositionChanged(e.PropertyName);
    }
    #endregion

    private void HandleSeriesChanged(string property)
    {
        if (property != nameof(CartesianChart.Series))
        {
            return;
        }

        switch (WrappedChart)
        {
            case CartesianChart when WrappedChart is CartesianChart cartesianChart:
                Series = cartesianChart.Series;
                break;
            case PieChart when WrappedChart is PieChart pieChart:
                Series = pieChart.Series;
                break;
            case PolarChart when WrappedChart is PolarChart polarChart:
                Series = polarChart.Series;
                break;
            default:
                Debug.WriteLine($"[{GetType().Name}]: Non handled chart of type: {WrappedChart?.GetType().Name}");
                break;
        }
    }

    /*
    private void HandleLegendPositionChanged(string property)
    {
        if (property != nameof(IChartView.LegendPosition))
        {
            return;
        }

        LegendPositionAdjusted = WrappedChart?.LegendPosition switch
        {
            LegendPosition.Hidden => Dock.Top,
            LegendPosition.Top => Dock.Top,
            LegendPosition.Left => Dock.Left,
            LegendPosition.Right => Dock.Right,
            LegendPosition.Bottom => Dock.Bottom,
            _ => Dock.Left
        };

        RaisePropertyChanged(LegendPositionAdjustedProperty, default,LegendPositionAdjusted);
    }
    */

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        OnWrappedChartChanged(change);
        
        HandleSourceChanged(change);
        HandleSeriesTemplateChanged(change.Property);
    }

    #region Source
    public IEnumerable? Source
    {
        get => GetValue(SourceProperty);
        set => SetValue(SourceProperty, value);
    }

    public static readonly StyledProperty<IEnumerable?> SourceProperty = AvaloniaProperty.Register<LiveChartWrapper,IEnumerable?>(nameof(Source));

    private async void OnSourceChanged(AvaloniaPropertyChangedEventArgs args)
    {
        if (args.OldValue is INotifyCollectionChanged oldCollection)
        {
            oldCollection.CollectionChanged -= OnSourceCollectionChanged;
        }
        
        if (Source is INotifyCollectionChanged collection)
        {
            collection.CollectionChanged += OnSourceCollectionChanged;
        }

        UpdateInternalSeries();
        return;

        async void OnSourceCollectionChanged(object? s, NotifyCollectionChangedEventArgs o)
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
        }
    }

    private async void UpdateInternalSeries()
    {
        if (WrappedChart is null)
        {
            return;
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

    public static readonly StyledProperty<Func<object, ICartesianSeries<SkiaSharpDrawingContext>>> SeriesGetterProperty = AvaloniaProperty.Register<LiveChartWrapper,Func<object, ICartesianSeries<SkiaSharpDrawingContext>>>(nameof(SeriesGetter));

    private async void OnSeriesGetterChanged()
    {
        await GenerateSeries().ConfigureAwait(false);
    }
    #endregion

    private void HandleSourceChanged(AvaloniaPropertyChangedEventArgs args)
    {
        if (args.Property != SourceProperty)
        {
            return;
        }

        OnSourceChanged(args);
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

        if (WrappedChart is null || Source is null || SeriesGetter is null)
        {
            return;
        }
        
        switch (WrappedChart)
        {
            case CartesianChart cartesianChart:
                cartesianChart.Series = new ObservableCollection<ISeries>();
                break;
            case PieChart pieChart:
                pieChart.Series = new ObservableCollection<ISeries>();
                break;
            case PolarChart polarChart:
                polarChart.Series = new ObservableCollection<ISeries>();
                break;
            default:
                Debug.WriteLine($"[{GetType().Name}]: Non handled chart of type: {WrappedChart?.GetType().Name}");
                break;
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

        if (WrappedChart is null)
        {
            return Task.CompletedTask;
        }

        var series = SeriesGetter(item);
        series.Tag = item;

        //series.PropertyChanged += HandleSeriesIsVisibleChanged;
        var chartSeries = WrappedChart switch
        {
            CartesianChart cartesianChart => Series = cartesianChart.Series,
            PieChart pieChart => Series = pieChart.Series,
            PolarChart polarChart => Series = polarChart.Series,
            _ => null
        };
        
        if (chartSeries is ICollection<ISeries> seriesList)
        {
            seriesList.Add(series);
        }
        
        return Task.CompletedTask;
    }

    private bool RemoveSeriesForItem(object item)
    {
        var chartSeries = WrappedChart switch
        {
            CartesianChart cartesianChart => Series = cartesianChart.Series,
            PieChart pieChart => Series = pieChart.Series,
            PolarChart polarChart => Series = polarChart.Series,
            _ => null
        };
        
        if (chartSeries is not ICollection<ISeries> seriesList)
        {
            return false;
        }

        var toRemove = seriesList.FirstOrDefault(s =>
            (s is ICartesianSeries<SkiaSharpDrawingContext> cartesianSeries && cartesianSeries.Tag == item) ||
            s.Equals(SeriesGetter(item)));

        return toRemove is not null && seriesList.Remove(toRemove);
    }
}