using DailyTracker.Base.Application.Utilities.Charting.ChartingView.ChartDataPoint;
using DailyTracker.Base.Application.Utilities.Charting.ChartingView.ChartLineSeries;
using DailyTracker.Base.Application.Utilities.Enums;
using DailyTracker.Base.Application.ViewModels.ChartViewModelBase;
using DailyTracker.Base.Application.ViewModels.ChartViewModelBase.ChartPropertySelectors;
using DailyTracker.Base.Domain.Attributes;
using LiveChartsCore.Drawing;
using LiveChartsCore.Kernel;
using LiveChartsCore.Kernel.Sketches;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Drawing.Geometries;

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
            if (argArray.Length < 2 || argArray[0] is not IChartPropertySelector axisProperty || argArray[1] is not ChartFlyoutPage page)
            {
                return [DefaultLiveChart.GetStringAxis(string.Empty)];
            }

            var axisName = axisProperty.SelectedProperty.GetPropertyDisplayName();
            var padding = new Padding(5, 0);

            var axisPropertyType = axisProperty.SelectedProperty.PropertyType;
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
                axis.Labels = page.categoryAxisLabels;
                return axis;
            }

            Axis GetAxisForPercision(object? percisionArg, string axisHeader,Padding? _padding)
            {
                if (percisionArg is not DateTimePercision percision)
                {
                    return DefaultLiveChart.GetDatetimeAxis(axisHeader, padding: _padding);
                }

                (TimeSpan timeSpan, string format) = percision switch
                {
                    DateTimePercision.Year => (TimeSpan.FromDays(365.25), "yyyy"),
                    DateTimePercision.Month => (TimeSpan.FromDays(DefaultLiveChart.daysInMonth), "MMM - yyyy"),
                    DateTimePercision.Week => (TimeSpan.FromDays(7), "dd - MMM - yy"),
                    DateTimePercision.Day => (TimeSpan.FromDays(1), "dd - MMM - yy"),
                    DateTimePercision.Hour => (TimeSpan.FromHours(1), "dd - MM - yy - hh tt"),
                    _ => (TimeSpan.FromMinutes(1), "dd - MM - yy - hh:mm tt"),
                };

                return DefaultLiveChart.GetDatetimeAxis(
                    axisHeader,
                    timeSpan,
                    datetime => datetime.ToString(format),
                    padding: _padding
                );
            }
        });

    public static FuncValueConverter<string?, IList<Axis>> YAxisGetter = new(
        axisHeader => [DefaultLiveChart.GetDoubleAxis(axisHeader)]);
    
    public Func<object, IChartSeries<SkiaSharpDrawingContext>[]> PieSeriesGetter => DefaultLiveChart.DefaultPieSeriesGetter;

    public Func<object, IChartSeries<SkiaSharpDrawingContext>[]?> CartesianSeriesGetter => CartesianSeriesGetterImpl;

    private IChartSeries<SkiaSharpDrawingContext>[]? CartesianSeriesGetterImpl(object item)
    {
        if (item is not ChartLineSeries chartItem)
        {
            return null;
        }

        if (chartItem.ChartType is ChartType.Column)
        {
            return DefaultLiveChart.GetDefaultColumnSeries(
                chartItem,
                GetMappingFuncForSeries(_xAxisType, GetOrUpdateCategoryIndex));
        }
        
        double smoothness = chartItem.ChartType switch
        {
            ChartType.Line => 0,
            _ => 8,
        };

        return DefaultLiveChart.GetDefaultLineSeries(
            chartItem,
            GetMappingFuncForSeries(_xAxisType, GetOrUpdateCategoryIndex),
            smoothness);
    }

    public static FuncValueConverter<GeneralChartType?, bool> CanSelectXAxisProperty = new(selectedChartType =>
        selectedChartType is GeneralChartType.Cartesian);

    private static Func<ChartDataPoint, int, Coordinate> GetMappingFuncForSeries(ChartXAxisType axisType,
        Func<ChartDataPoint, int>? labelIndexFinder) => (point, _) =>
    {
        return axisType switch
        {
            ChartXAxisType.Datetime => new Coordinate(GetAsTicks(point.Name), point.Value),
            ChartXAxisType.Numeric => new Coordinate(GetAsDouble(point.Name), point.Value),
            ChartXAxisType.Category => new Coordinate(
                labelIndexFinder?.Invoke(point) ?? throw new ArgumentNullException(nameof(labelIndexFinder)),
                point.Value),
            _ => throw new ArgumentOutOfRangeException()
        };

        static long GetAsTicks(object? name) => name.TryGetAsType<DateTime>(out var result) ? result.Ticks : 0;
        static double GetAsDouble(object? name) => name.TryGetAsType<double>(out var result) ? result : 0;
    };

    private int GetOrUpdateCategoryIndex(ChartDataPoint point)
    {
        var strName = point.Name?.ToString() ?? string.Empty;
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
        return Task.CompletedTask;
    }

    private readonly IList<string> categoryAxisLabels = new List<string>();
}