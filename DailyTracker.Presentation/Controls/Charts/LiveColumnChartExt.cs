using System.Collections.Specialized;
using Avalonia.Controls.Templates;
using Avalonia.Metadata;
using DailyTracker.Base.Application.Utilities.Charting.ChartingView.ChartLineSeries;
using LiveChartsCore;
using LiveChartsCore.Kernel.Sketches;
using LiveChartsCore.SkiaSharpView.Avalonia;

namespace DailyTracker.Controls;

public partial class LiveChartWrapper : TemplatedControl
{
    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        OnWrappedChartChanged(change);

        HandleSourceChanged(change);
        HandleSeriesTemplateChanged(change.Property);
        HandleIsVisibleChanged(change);
    }

    private async void HandleIsVisibleChanged(AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property != IsVisibleProperty)
        {
            return;
        }

        if (IsVisible)
        {
            await GenerateSeries().ConfigureAwait(false);
        }
    }

    #region LegendTemplate

    public static readonly StyledProperty<IDataTemplate> LegendTemplateProperty =
        AvaloniaProperty.Register<LiveChartWrapper, IDataTemplate>(nameof(LegendTemplate));

    public IDataTemplate LegendTemplate
    {
        get => GetValue(LegendTemplateProperty);
        set => SetValue(LegendTemplateProperty, value);
    }

    #endregion

    #region AdjustedLegendPosition

    public static readonly StyledProperty<Dock> LegendPositionAdjustedProperty =
        AvaloniaProperty.Register<LiveChartWrapper, Dock>(nameof(LegendPositionAdjusted));

    public Dock LegendPositionAdjusted
    {
        get => GetValue(LegendPositionAdjustedProperty);
        set => SetValue(LegendPositionAdjustedProperty, value);
    }

    #endregion

    #region Series

    public static readonly DirectProperty<LiveChartWrapper, IEnumerable<ISeries>> SeriesProperty =
        AvaloniaProperty.RegisterDirect<LiveChartWrapper, IEnumerable<ISeries>>(nameof(Series),
            owner => owner.Series);

    private IEnumerable<ISeries> _series;

    public IEnumerable<ISeries> Series
    {
        get => _series;
        set => SetAndRaise(SeriesProperty, ref _series, value);
    }

    private void HandleSeriesChanged(string property)
    {
        if (property != nameof(CartesianChart.Series))
        {
            return;
        }

        switch (WrappedChart)
        {
            case CartesianChart cartesianChart:
                Series = cartesianChart.Series;
                break;
            case PieChart pieChart:
                Series = pieChart.Series;
                break;
            case PolarChart polarChart:
                Series = polarChart.Series;
                break;
            default:
                Debug.WriteLine($"[{GetType().Name}]: Non handled chart of type: {WrappedChart?.GetType().Name}");
                break;
        }
    }

    #endregion

    #region WrappedChart

    public static readonly StyledProperty<IChartView<SkiaSharpDrawingContext>?> WrappedChartProperty =
        AvaloniaProperty.Register<LiveChartWrapper, IChartView<SkiaSharpDrawingContext>?>(nameof(WrappedChart));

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

    #region Source

    public IEnumerable? Source
    {
        get => GetValue(SourceProperty);
        set => SetValue(SourceProperty, value);
    }

    public static readonly StyledProperty<IEnumerable?> SourceProperty =
        AvaloniaProperty.Register<LiveChartWrapper, IEnumerable?>(nameof(Source));

    private void HandleSourceChanged(AvaloniaPropertyChangedEventArgs args)
    {
        if (args.Property != SourceProperty)
        {
            return;
        }

        OnSourceChanged(args);
    }

    private void OnSourceChanged(AvaloniaPropertyChangedEventArgs args)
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

    #region SeriesGetter

    public Func<object, IChartSeries<SkiaSharpDrawingContext>[]> SeriesGetter
    {
        get => GetValue(SeriesGetterProperty);
        set => SetValue(SeriesGetterProperty, value);
    }

    public static readonly StyledProperty<Func<object, IChartSeries<SkiaSharpDrawingContext>[]>> SeriesGetterProperty =
        AvaloniaProperty.Register<LiveChartWrapper, Func<object, IChartSeries<SkiaSharpDrawingContext>[]>>(
            nameof(SeriesGetter));

    private void HandleSeriesTemplateChanged(AvaloniaProperty property)
    {
        if (property != SeriesGetterProperty)
        {
            return;
        }

        OnSeriesGetterChanged();
    }

    private async void OnSeriesGetterChanged()
    {
        await GenerateSeries().ConfigureAwait(false);
    }

    #endregion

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

        foreach (var item in Source)
        {
            await AddSeriesForItem(item).ConfigureAwait(false);
        }
    }

    private Task AddSeriesForItem(object item)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => AddSeriesForItem(item));
        }

        if (!IsVisible || WrappedChart is null)
        {
            return Task.CompletedTask;
        }

        if (item is ChartLineSeries chartLineSeries)
        {
            chartLineSeries.Points.CollectionChanged += async (sender, args) =>
            {
                var res = RemoveSeriesForItem(chartLineSeries);
                await AddSeriesForItem(chartLineSeries).ConfigureAwait(false);
            };
        }

        var series = SeriesGetter(item);

        if (series is null)
        {
            Debug.WriteLine($"[Empty chart]");
            return Task.CompletedTask;
        }
        
        foreach (var _series in series)
        {
            _series.Tag = item;
        }

        //series.PropertyChanged += HandleSeriesIsVisibleChanged;
        var chartSeries = WrappedChart switch
        {
            CartesianChart cartesianChart => Series = cartesianChart.Series,
            PieChart pieChart => Series = pieChart.Series,
            PolarChart polarChart => Series = polarChart.Series,
            _ => null
        };

        if (chartSeries is not ICollection<ISeries> seriesList)
        {
            return Task.CompletedTask;
        }

        foreach (var _series in series)
        {
            seriesList.Add(_series);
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
            (s is IChartSeries<SkiaSharpDrawingContext> cartesianSeries && cartesianSeries.Tag == item) ||
            s.Equals(SeriesGetter(item)));

        return toRemove is not null && seriesList.Remove(toRemove);
    }
}