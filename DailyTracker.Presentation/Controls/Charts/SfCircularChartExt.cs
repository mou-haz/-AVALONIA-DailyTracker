/*
using System.Collections.Specialized;
using CommunityToolkit.WinUI;
using DailyTracker.Base.Application.UtilityRecords.Charting.ChartingView;

namespace DailyTracker.Controls;

public class SfCircularChartExt : SfCircularChart
{
    public SfCircularChartExt()
    {
    }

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
                            await (d as SfCircularChartExt).AddSeriesForItem(enumerator.Current).ConfigureAwait(false);
                        }
                        break;
                    case NotifyCollectionChangedAction.Remove:
                        enumerator = o.OldItems.GetEnumerator();
                        while (enumerator.MoveNext())
                        {
                            (d as SfCircularChartExt).RemoveSeriesForItem(enumerator.Current);
                        }
                        break;
                    default:
                        await (d as SfCircularChartExt).GenerateSeries().ConfigureAwait(false);
                        break;
                }
            };
        }
        await (d as SfCircularChartExt).GenerateSeries().ConfigureAwait(false);
    }
    #endregion

    #region SeriesTemplateSelector
    public DataTemplateSelector SeriesTemplateSelector
    {
        get => (DataTemplateSelector)GetValue(SeriesTemplateSelectorProperty);
        set => SetValue(SeriesTemplateSelectorProperty, value);
    }

    public static readonly DependencyProperty SeriesTemplateSelectorProperty =
    DependencyProperty.Register(nameof(SeriesTemplateSelector), typeof(DataTemplateSelector), typeof(SfCircularChartExt), new PropertyMetadata(null, OnTemplateChanged));
    #endregion

    #region SeriesTemplate
    public DataTemplate SeriesTemplate
    {
        get => (DataTemplate)GetValue(SeriesTemplateProperty);
        set => SetValue(SeriesTemplateProperty, value);
    }

    public static readonly DependencyProperty SeriesTemplateProperty =
    DependencyProperty.Register(nameof(SeriesTemplate), typeof(DataTemplate), typeof(SfCircularChartExt), new PropertyMetadata(null, OnTemplateChanged));

    private static async void OnTemplateChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        await (d as SfCircularChartExt).GenerateSeries().ConfigureAwait(false);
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