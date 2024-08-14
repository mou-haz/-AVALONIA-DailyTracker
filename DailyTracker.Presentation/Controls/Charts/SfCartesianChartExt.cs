using System.Collections.Specialized;
using Avalonia.Controls.Templates;
using DailyTracker.Base.Domain.Common.Extensions;
using OxyPlot.Avalonia;
using OxyPlot.Axes;
using Axis = OxyPlot.Avalonia.Axis;
using CategoryAxis = OxyPlot.Avalonia.CategoryAxis;
using DateTimeAxis = OxyPlot.Avalonia.DateTimeAxis;

namespace DailyTracker.Controls;

public class SfCartesianChartExt : Plot
{
    protected override Type StyleKeyOverride => typeof(Plot);

    #region XAxisPercision
    public DateTimePercision XAxisPercision
    {
        get => GetValue(XAxisPercisionProperty);
        set => SetValue(XAxisPercisionProperty, value);
    }

    public static readonly StyledProperty<DateTimePercision> XAxisPercisionProperty = AvaloniaProperty.Register<SfCartesianChartExt,DateTimePercision>(nameof(XAxisPercision), DateTimePercision.Month);
    #endregion

    #region XAxisProperty
    public PropertyInfo XAxis
    {
        get => GetValue(XAxisProperty);
        set => SetValue(XAxisProperty, value);
    }

    public static readonly StyledProperty<PropertyInfo> XAxisProperty = AvaloniaProperty.Register<SfCartesianChartExt,PropertyInfo>(nameof(XAxis));

    private void OnXPropertyChanged()
    {
        foreach (var axis in Axes)
        {
            if (axis.Position == AxisPosition.Bottom)
            {
                Axes.Remove(axis);
            }
        }
        
        Axis newAxis = XAxis.PropertyType switch
        {
            var a when a.IsTypeOrNullableType<DateTime>() => new DateTimeAxis
            {
                Position = AxisPosition.Bottom,
                IntervalType = XAxisPercision switch
                {
                    DateTimePercision.Exact => DateTimeIntervalType.Manual,
                    DateTimePercision.Hour => DateTimeIntervalType.Hours,
                    DateTimePercision.Day => DateTimeIntervalType.Days,
                    DateTimePercision.Week => DateTimeIntervalType.Weeks,
                    DateTimePercision.Month => DateTimeIntervalType.Months,
                    DateTimePercision.Year => DateTimeIntervalType.Years,
                    _ => throw new ArgumentOutOfRangeException()
                },
            },
            _ => new CategoryAxis
            {
                Position = AxisPosition.Bottom,
            }
        };
        
        Axes.Add(newAxis);
    }

    #endregion

    #region Source
    public IEnumerable Source
    {
        get => GetValue(SourceProperty);
        set => SetValue(SourceProperty, value);
    }

    public static readonly StyledProperty<IEnumerable> SourceProperty = AvaloniaProperty.Register<SfCartesianChartExt,IEnumerable>(nameof(Source));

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
        await GenerateSeries().ConfigureAwait(false);
    }
    #endregion

    #region SeriesTemplate
    public IDataTemplate SeriesTemplate
    {
        get => GetValue(SeriesTemplateProperty);
        set => SetValue(SeriesTemplateProperty, value);
    }

    public static readonly StyledProperty<IDataTemplate> SeriesTemplateProperty = AvaloniaProperty.Register<SfCartesianChartExt,IDataTemplate>(nameof(SeriesTemplate));

    private async void OnTemplateChanged()
    {
        await GenerateSeries().ConfigureAwait(false);
    }
    #endregion

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);
        HandleXPropertyChanged(change.Property);
        HandleSourceChanged(change.Property);
        HandleSeriesTemplateChanged(change.Property);
    }

    private void HandleXPropertyChanged(AvaloniaProperty property)
    {
        if (property != XAxisProperty)
        {
            return;
        }

        OnXPropertyChanged();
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
        if (property != SeriesTemplateProperty)
        {
            return;
        }

        OnTemplateChanged();
    }

    private ObservableCollection<Series> ObservableSeries => (ObservableCollection<Series>)Series;
    private async Task GenerateSeries()
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            await Dispatcher.UIThread.InvokeAsync(GenerateSeries);
            return;
        }

        ObservableSeries.Clear();
        if (Source is null || SeriesTemplate is null)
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
        
        if (SeriesTemplate.Build(item) is not XYAxisSeries _series)
        {
            return Task.CompletedTask;
        }

        _series.DataContext = item;
        ObservableSeries.Add(_series);

        InvalidateFlag++;
        
        return Task.CompletedTask;
    }

    private bool RemoveSeriesForItem(object item) => ObservableSeries.Remove(Series.FirstOrDefault(_ => _.DataContext == item));
}

/*using System.Collections.Specialized;
using CommunityToolkit.WinUI;
using DailyTracker.Base.Application.UtilityRecords.Charting.ChartingView;

namespace DailyTracker.Controls;

public class SfCartesianChartExt : SfCartesianChart
{
    #region XAxisPercision
    public DateTimePercision XAxisPercision
    {
        get => (DateTimePercision)GetValue(XAxisPercisionProperty);
        set => SetValue(XAxisPercisionProperty, value);
    }

    public static readonly DependencyProperty XAxisPercisionProperty =
    DependencyProperty.Register(nameof(XAxisPercision), typeof(DateTimePercision), typeof(SfCartesianChartExt), new PropertyMetadata(DateTimePercision.Month));

    #endregion

    #region XAxisProperty

    public PropertyInfo XAxis
    {
        get => (PropertyInfo)GetValue(XAxisProperty);
        set => SetValue(XAxisProperty, value);
    }

    public static readonly DependencyProperty XAxisProperty =
    DependencyProperty.Register(nameof(XAxis), typeof(PropertyInfo), typeof(SfCartesianChartExt), new PropertyMetadata(null, OnXPropertyChanged));

    private static void OnXPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not SfCartesianChartExt _chart)
        {
            return;
        }

        var _interval = (DateTimeIntervalType)new PercisionToIntervalConverter().Convert(_chart.XAxisPercision, null, null, "");

        _chart.XAxes.Clear();

        _chart.XAxes.Add(
            _chart.XAxis.PropertyType switch
            {
                var a when a.IsTypeOrNullableType<DateTime>() => new DateTimeAxis()
                {
                    EnableAutoIntervalOnZooming = true,
                    Header = _chart.XAxis.GetPropertyDisplayName(),
                    IntervalType = _interval,
                    LabelsIntersectAction = AxisLabelsIntersectAction.MultipleRows,
                    ShowTrackballLabel = true,
                    Interval = 1,
                    EdgeLabelsDrawingMode = EdgeLabelsDrawingMode.Center,

                    EdgeLabelsVisibilityMode = EdgeLabelsVisibilityMode.AlwaysVisible,
                    HeaderStyle = new LabelStyle()
                    {
                        FontFamily = new FontFamily("El Messiri")
                    },
                },
                _ => new CategoryAxis()
                {
                    EdgeLabelsDrawingMode = EdgeLabelsDrawingMode.Center,
                    LabelPlacement = LabelPlacement.BetweenTicks,
                    LabelsIntersectAction = AxisLabelsIntersectAction.MultipleRows,
                    ShowTrackballLabel = true,
                    HeaderStyle = new LabelStyle() { FontFamily = new FontFamily("El Messiri") }
                }
            });
    }

    #endregion

    #region Source
    public IEnumerable Source
    {
        get => (IEnumerable)GetValue(SourceProperty);
        set => SetValue(SourceProperty, value);
    }

    public static readonly DependencyProperty SourceProperty =
    DependencyProperty.Register(nameof(Source), typeof(IEnumerable), typeof(SfCircularChartExt), new PropertyMetadata(null, OnSourceChanged));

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
                            await (d as SfCartesianChartExt).AddSeriesForItem(enumerator.Current).ConfigureAwait(false);
                        }
                        break;
                    case NotifyCollectionChangedAction.Remove:
                        enumerator = o.OldItems.GetEnumerator();
                        while (enumerator.MoveNext())
                        {
                            (d as SfCartesianChartExt).RemoveSeriesForItem(enumerator.Current);
                        }
                        break;
                    default:
                        await (d as SfCartesianChartExt).GenerateSeries().ConfigureAwait(false);
                        break;
                }
            };
        }
        await (d as SfCartesianChartExt).GenerateSeries().ConfigureAwait(false);
    }
    #endregion

    #region SeriesTemplateSelector
    public DataTemplateSelector SeriesTemplateSelector
    {
        get => (DataTemplateSelector)GetValue(SeriesTemplateSelectorProperty);
        set => SetValue(SeriesTemplateSelectorProperty, value);
    }

    public static readonly DependencyProperty SeriesTemplateSelectorProperty =
    DependencyProperty.Register(nameof(SeriesTemplateSelector), typeof(DataTemplateSelector), typeof(SfCartesianChartExt), new PropertyMetadata(null, OnTemplateChanged));

    #endregion

    #region SeriesTemplate
    public DataTemplate SeriesTemplate
    {
        get => (DataTemplate)GetValue(SeriesTemplateProperty);
        set => SetValue(SeriesTemplateProperty, value);
    }

    public static readonly DependencyProperty SeriesTemplateProperty =
    DependencyProperty.Register(nameof(SeriesTemplate), typeof(DataTemplate), typeof(SfCartesianChartExt), new PropertyMetadata(null, OnTemplateChanged));

    private static async void OnTemplateChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        await (d as SfCartesianChartExt).GenerateSeries().ConfigureAwait(false);
    }
    #endregion

    private async Task GenerateSeries()
    {
        if (!DispatcherQueue.HasThreadAccess)
        {
            await DispatcherQueue.EnqueueAsync(GenerateSeries);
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

    private Task AddSeriesForItem(object item)
    {
        if (!DispatcherQueue.HasThreadAccess)
        {
            return DispatcherQueue.EnqueueAsync(() => AddSeriesForItem(item));
        }

        if (GetSeriesTemplate(item).LoadContent() is not CartesianSeries _series)
        {
            return Task.CompletedTask;
        }

        _series.DataContext = item;
        Series.Add(_series);

        return Task.CompletedTask;
    }

    private bool RemoveSeriesForItem(object item) => Series.Remove(Series.FirstOrDefault(_ => _.DataContext == item));
}
*/