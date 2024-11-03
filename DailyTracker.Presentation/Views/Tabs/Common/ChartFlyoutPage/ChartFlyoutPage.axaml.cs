using System.Collections.Specialized;
using DailyTracker.Base.Application.Utilities.Charting.ChartingView.ChartDataPoint;
using DailyTracker.Base.Application.Utilities.Charting.ChartingView.ChartLineSeries;
using DailyTracker.Base.Application.Utilities.Enums;
using DailyTracker.Base.Application.ViewModels.ChartViewModelBase;
using DailyTracker.Base.Domain.Attributes;
using DailyTracker.Presentation.Utilities.Extensions;
using LiveChartsCore.Drawing;
using LiveChartsCore.Kernel;
using LiveChartsCore.Kernel.Sketches;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;

namespace DailyTracker.Presentation.Views;

public sealed partial class ChartFlyoutPage : UserControl, IPageWithViewModel<ChartFlyoutViewModelBase>
{
    private ChartXAxisType _xAxisType;
    
    public ChartFlyoutPage()
    {
        InitializeComponent();
    }

    public static FuncMultiValueConverter<object, IList<Axis>> PropertyToAxisConverter = new(
        args =>
        {
            var argArray = args.AsArray();
            if (argArray.Length < 2 || argArray[0] is not PropertyInfo axisProperty || argArray[2] is not ChartFlyoutPage page)
            {
                return [];
            }

            var axisName = axisProperty.GetPropertyDisplayName();
            var padding = new Padding(5, 0);

            var axisPropertyType = axisProperty.PropertyType;
            Axis axisResult;
            
            if (axisPropertyType.IsTypeOrNullableType<DateTime>())
            {
                page._xAxisType = ChartXAxisType.Datetime;
                axisResult = GetAxisForPercision(argArray[1], axisName, padding);
            }
            else if (axisPropertyType.IsNumericType())
            {
                page._xAxisType = ChartXAxisType.Numeric;
                axisResult = DefaultLiveChart.GetDoubleAxis(axisName, padding: padding);
            }
            else
            {
                page._xAxisType = ChartXAxisType.Category;
                axisResult = InitiateStringAxis();
            }
            
            return [axisResult];

            Axis InitiateStringAxis()
            {
                var axis = DefaultLiveChart.GetStringAxis(axisName, padding: padding);
                axis.Labels = categoryAxisLabels;
                return axis;
            }

            Axis GetAxisForPercision(object? percisionArg, string axisHeader,Padding? _padding)
            {
                if (percisionArg is not DateTimePercision percision)
                {
                    return DefaultLiveChart.GetDatetimeAxis(axisHeader, padding: _padding);
                }

                return percision switch
                {
                    DateTimePercision.Year => DefaultLiveChart.GetDatetimeAxis(
                        axisHeader,
                        TimeSpan.FromDays(365.25),
                        datetime => datetime.ToString("yyyy"),
                        padding: _padding),

                    DateTimePercision.Month => DefaultLiveChart.GetDatetimeAxis(
                        axisHeader,
                        datetime => datetime.ToString("MMM - yyyy"),
                        padding: _padding),

                    DateTimePercision.Week => DefaultLiveChart.GetDatetimeAxis(
                        axisHeader,
                        TimeSpan.FromDays(7),
                        datetime => datetime.ToString("dd - MMM - yy"),
                        padding: _padding),

                    DateTimePercision.Day => DefaultLiveChart.GetDatetimeAxis(
                        axisHeader,
                        TimeSpan.FromDays(1),
                        datetime => datetime.ToString("dd - MMM - yy"),
                        padding: _padding),

                    DateTimePercision.Hour => DefaultLiveChart.GetDatetimeAxis(
                        axisHeader,
                        TimeSpan.FromHours(1),
                        datetime => datetime.ToString("dd - MM - yy - hh tt"),
                        padding: _padding),

                    _ => DefaultLiveChart.GetDatetimeAxis(
                        axisHeader,
                        TimeSpan.FromMinutes(1),
                        datetime => datetime.ToString("dd - MM - yy - hh:mm tt"),
                        padding: _padding),
                };
            }
        });

    public static FuncValueConverter<string, IList<Axis>> YAxisGetter = new(
        axisHeader => [DefaultLiveChart.GetDoubleAxis(axisHeader)]);
    
    // public IEnumerable<ChartDataPoint>? PieSource => GetValue(PieSourceProperty);
    //
    // public static readonly DirectProperty<ChartFlyoutPage, IEnumerable<ChartDataPoint>?> PieSourceProperty =
    //     AvaloniaProperty.RegisterDirect<ChartFlyoutPage, IEnumerable<ChartDataPoint>?>(nameof(PieSource),
    //         owner => owner?.PageViewModelImpl?.ChartSeries?[0].Points ?? null);
    //
    
    public Func<object, IChartSeries<SkiaSharpDrawingContext>[]> PieSeriesGetter => DefaultLiveChart.DefaultPieSeriesGetter;

    public Func<object, IChartSeries<SkiaSharpDrawingContext>[]> CartesianSeriesGetter => CartesianSeriesGetterImpl;

    private IChartSeries<SkiaSharpDrawingContext>[] CartesianSeriesGetterImpl(object item)
    {
        if (item is not ChartLineSeries chartItem)
        {
            return null;
        }

        return chartItem.ChartType switch
        {
            ChartType.Line => DefaultLiveChart.GetDefaultLineSeries(
                chartItem,
                GetMappingFuncForSeries(_xAxisType, GetOrUpdateCategoryIndex),
                0),

            ChartType.SPline => DefaultLiveChart.GetDefaultLineSeries(
                chartItem,
                GetMappingFuncForSeries(_xAxisType, GetOrUpdateCategoryIndex)),
            
            _ => DefaultLiveChart.GetDefaultColumnSeries(
                chartItem,
                GetMappingFuncForSeries(_xAxisType, GetOrUpdateCategoryIndex)),
        };
    }

    private static Func<ChartDataPoint, int, Coordinate>? GetMappingFuncForSeries(ChartXAxisType axisType,
        Func<ChartDataPoint, int>? labelIndexFinder)
    {
        return (point, index) => axisType switch
        {
            ChartXAxisType.Datetime => new Coordinate((Convert.ToDateTime(point.Name)).Ticks, point.Value),
            ChartXAxisType.Numeric => new Coordinate(Convert.ToDouble(point.Name), point.Value),
            ChartXAxisType.Category => new Coordinate(
                labelIndexFinder?.Invoke(point) ?? throw new ArgumentNullException(nameof(labelIndexFinder)),
                point.Value),
            _ => throw new ArgumentOutOfRangeException()
        };
    }

    private int GetOrUpdateCategoryIndex(ChartDataPoint point)
    {
        var strName = point.Name.ToString();
        var categoryIndex = categoryAxisLabels.IndexOf(strName);

        if (categoryIndex >= 0)
        {
            return categoryIndex;
        }

        categoryIndex = categoryAxisLabels.Count;
        categoryAxisLabels.Add(strName);

        return categoryIndex;
    }

    public ChartFlyoutViewModelBase PageViewModelImpl => (DataContext as ChartFlyoutViewModelBase)!;
    
    public Task SetViewModelImpl(ChartFlyoutViewModelBase viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModelImpl(viewModel), DispatcherPriority.Send);
        }

        DataContext = viewModel;
        // viewModel.PropertyChanged += OnContextPropertyChanged;
        // AttachChartSeriesListener();
        //
        return Task.CompletedTask;
    }

    /*
    private void OnContextPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        HandleIsPieChanged(e);
    }

    private void HandleIsPieChanged(PropertyChangedEventArgs propertyChangedEventArgs)
    {
        if (propertyChangedEventArgs.PropertyName != nameof(PageViewModelImpl.ChartSeries))
        {
            return;
        }

        AttachChartSeriesListener();
    }

    private void AttachChartSeriesListener()
    {
        var weakListener = new WeakEventListener<ChartFlyoutPage, object?, NotifyCollectionChangedEventArgs>(this)
        {
            OnEventAction = (instance, sender, args) =>
            {
                if (instance.PageViewModelImpl is { IsPie: true, ChartSeries.Count: 1 })
                {
                    RaisePropertyChanged(PieSourceProperty,null,  instance.PageViewModelImpl.ChartSeries[0].Points);
                }

            },
            OnDetachAction = (listener) => PageViewModelImpl.ChartSeries.CollectionChanged -= listener.OnEvent,
        };

        PageViewModelImpl.ChartSeries.CollectionChanged += weakListener.OnEvent;
    }
    */

    private static readonly IList<string> categoryAxisLabels = new List<string>();
}

enum ChartXAxisType
{
    Datetime,
    Numeric,
    Category
}