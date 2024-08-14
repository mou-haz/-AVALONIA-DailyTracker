using System.Collections.Specialized;
using Avalonia.Controls.Templates;
using DailyTracker.Base.Application.UtilityRecords.Charting.ChartingView;
using DailyTracker.Base.Domain.Common.Extensions;
using OxyPlot.Avalonia;
using OxyPlot.Axes;
using Axis = OxyPlot.Avalonia.Axis;
using CategoryAxis = OxyPlot.Avalonia.CategoryAxis;
using DateTimeAxis = OxyPlot.Avalonia.DateTimeAxis;
using LinearAxis = OxyPlot.Avalonia.LinearAxis;
using LineSeries = OxyPlot.Avalonia.LineSeries;

namespace DailyTracker.Controls;

public class OxyCartesianPlotExt : Plot
{
    public OxyCartesianPlotExt()
    {
        // Axes.Add(new CategoryAxis()
        // {
        //     Position = AxisPosition.Bottom,
        //     Items = new List<string>() { "item1", "item2", "item3", "item4" }
        // });
        
        Axes.Add(new DateTimeAxis
        {
            Position = AxisPosition.Bottom,
            // FirstDateTime = DateTime.Now.AddYears(-2),
            // LastDateTime = DateTime.Now.AddYears(2),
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
        });

        Axes.Add(new LinearAxis
        {
            Position = AxisPosition.Left,
            // Minimum = 0,
            // Maximum = 100,
        });
    }
    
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
                FirstDateTime = DateTime.Now,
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

    private async Task GenerateSeries()
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            await Dispatcher.UIThread.InvokeAsync(GenerateSeries);
            return;
        }

        Series.Clear();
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
        
        // if (SeriesTemplate.Build(item) is not OxyPlot.Avalonia.BarSeries _series)
        // {
        //     return Task.CompletedTask;
        // }
        //
        // _series.DataContext = item;
        if (item is not ChartLineSeries chart)
        {
            return Task.CompletedTask;
        }
        
        /*Series.Add(new OxyPlot.Avalonia.LineSeries()
        {
            Name = chart.DisplayName,
            
            Color = Colors.Green,
            
            ItemsSource = new List<BarItem>()
            {
                new (5),
                new (15),
                new (35),
                new (50),
            }
        });*/
        
        Series.Add(new LineSeries
        {
            Name = chart.DisplayName,

            Color = Colors.Green,

            DataFieldX = "Name",
            DataFieldY = "Value",
            
            ItemsSource = chart.Points,
        });

        return Task.CompletedTask;
    }

    private bool RemoveSeriesForItem(object item) => Series.Remove(Series.FirstOrDefault(_ => _.Name == ((ChartLineSeries)item).DisplayName));
}