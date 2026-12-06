using Avalonia.Metadata;
using DailyTracker.Base.Application.Charting.ChartingView.Series;
using DailyTracker.Base.Domain.Common.Extensions.ObjectExtensions;
using LiveChartsCore.SkiaSharpView.Avalonia;
using Visual = Avalonia.Visual;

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

        /*if (IsVisible)
        {
            await GenerateSeries().ConfigureAwait(false);
        }*/
    }

    #region Command

    public static readonly StyledProperty<ICommand> CommandProperty =
        AvaloniaProperty.Register<LiveChartWrapper, ICommand>(nameof(Command));

    public ICommand Command
    {
        get => GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    #endregion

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

    public static readonly StyledProperty<IChartView?> WrappedChartProperty =
        AvaloniaProperty.Register<LiveChartWrapper, IChartView?>(nameof(WrappedChart));

    [Content]
    public IChartView? WrappedChart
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

    public Func<object, ISeries[]> SeriesGetter
    {
        get => GetValue(SeriesGetterProperty);
        set => SetValue(SeriesGetterProperty, value);
    }

    public static readonly StyledProperty<Func<object, ISeries[]>> SeriesGetterProperty =
        AvaloniaProperty.Register<LiveChartWrapper, Func<object, ISeries[]>>(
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

        if (/*!IsVisible || */WrappedChart is null)
        {
            return Task.CompletedTask;
        }

        if (item is ChartSeries chartSeries)
        {
            chartSeries.Points.CollectionChanged += async (sender, args) =>
            {
                RemoveSeriesForItem(chartSeries);
                await AddSeriesForItem(chartSeries).ConfigureAwait(false);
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

        var chartLineSeries = WrappedChart switch
        {
            CartesianChart cartesianChart => Series = cartesianChart.Series,
            PieChart pieChart => Series = pieChart.Series,
            PolarChart polarChart => Series = polarChart.Series,
            _ => null
        };

        if (chartLineSeries is not ICollection<ISeries> seriesList)
        {
            return Task.CompletedTask;
        }

        foreach (var __series in series)
        {
            seriesList.Add(__series);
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
            (s is not null && s.Tag == item) ||
            s.NullableEquals(SeriesGetter(item)));

        return toRemove is not null && seriesList.Remove(toRemove);
    }
}