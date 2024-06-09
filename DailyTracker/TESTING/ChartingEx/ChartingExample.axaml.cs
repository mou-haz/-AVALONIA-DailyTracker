using Avalonia.Interactivity;
using Avalonia.Media;
using DailyTracker.Application.Common.Services.TimeConverterService;
using DailyTracker.Base.Application.Services.CommonServices;
using DailyTracker.Base.Application.UtilityRecords.Charting.ChartingView;
using DailyTracker.Presentation.Utilities.Extensions;
using LiveChartsCore;
using LiveChartsCore.Drawing;
using LiveChartsCore.Kernel;
using LiveChartsCore.Kernel.Sketches;
using LiveChartsCore.Measure;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Drawing;
using LiveChartsCore.SkiaSharpView.Painting;
using OxyPlot;
using SkiaSharp;
using Extensions = DailyTracker.Base.Domain.Extensions;

namespace DailyTracker.Infrastructure.TESTING;

public sealed partial class ChartingExample : UserControl
{
    public ChartingExample()
    {
        InitializeComponent();
        todoCircleChart.ActualModel.PlotView.ActualController.BindMouseDown(OxyMouseButton.Left, OxyPlot.PlotCommands.HoverSnapTrack);
        financeColumnChart.ActualModel.PlotView.ActualController.BindMouseDown(OxyMouseButton.Left, OxyPlot.PlotCommands.HoverSnapTrack);
        todoLineChart.ActualModel.PlotView.ActualController.BindMouseDown(OxyMouseButton.Left, OxyPlot.PlotCommands.HoverSnapTrack);

        Loaded += ChartingExample_Loaded;

        DataContext= new ChartingExViewModel(Ioc.Default.GetService<ICommonServices>());
    }

    private async void ChartingExample_Loaded(object? sender, RoutedEventArgs e)
    {
        await ((ChartingExViewModel)DataContext).OnNavigatedTo(null);
    }
    
    public Func<object, IPieSeries<SkiaSharpDrawingContext>> SeriesGetter => TodoPieSeriesGetter;
    public Func<object, ICartesianSeries<SkiaSharpDrawingContext>> FinanceSeriesGetter => FinanceColumnSeriesGetter;
    public Func<object, ICartesianSeries<SkiaSharpDrawingContext>> TodoLineSeriesGetter => GetTodoLineSeries;

    public SolidColorPaint SeriesColorPaint => _seriesColorPaint; 
    private SolidColorPaint _seriesColorPaint = new SolidColorPaint()
    {
        SKTypeface = SKTypeface.FromFamilyName("El Messiri", SKFontStyle.Bold),
        Color = new SKColor(Colors.Red.R,Colors.Red.G,Colors.Red.B)
    };

    public static PieSeries<double> TodoPieSeriesGetter(object obj)
    {
        if (obj is not ChartDataPoint chartPoint)
        {
            return null;
        }
        
        return new PieSeries<double>
        {
            Values = new[] { chartPoint.Value },
            
            Name = chartPoint.Name.ToString(),
            
            Fill = new SolidColorPaint(Extensions.StringToColor(chartPoint.Name.ToString()).AsSKColor()),
            
            ToolTipLabelFormatter = point =>
            {
                return chartPoint.Name + ": { " + GetAngleAsPiePercent(point.Visual.SweepAngle) + " }" +
                       Environment.NewLine +
                       TimeConverterService.Default.GetStringFromTimeSpan(TimeSpan.FromMinutes(point.Model));
            }
        };

        string GetAngleAsPiePercent(double angle)
        {
            var result = angle / 360;
            return result.ToString("P2");
        }
    }

    public Axis[] TodoYAxis => todosYAxes;
    private Axis[] todosYAxes = 
    [
        new Axis
        {
            LabelsPaint = new SolidColorPaint(SKColors.Wheat,8),
            Name = "Duration Axis",
            CrosshairLabelsBackground = SKColors.DarkOrange.AsLvcColor(),
            CrosshairLabelsPaint = new SolidColorPaint(SKColors.DarkRed, 1),
            CrosshairPaint = new SolidColorPaint(SKColors.DarkOrange, 1),
            CrosshairSnapEnabled = true,
            Padding = new Padding(0),
        }
    ];

    public Axis[] TodoXAxis => todosXAxes;
    private Axis[] todosXAxes = 
    [
        new DateTimeAxis(TimeSpan.FromDays(30.4375),dateTime => dateTime.ToString("MMM - yy"))
        {
            LabelsPaint = new SolidColorPaint(SKColors.Wheat,8),
            Name = "Interval Axis",
            CrosshairLabelsBackground = SKColors.DarkOrange.AsLvcColor(),
            LabelsAlignment = Align.Start,
            CrosshairLabelsPaint = new SolidColorPaint(SKColors.DarkRed, 1),
            CrosshairPaint = new SolidColorPaint(SKColors.DarkOrange, 1),
            Position = AxisPosition.Start,
            Padding = new Padding(5,0)
            // MinLimit = DateTime.Now.AddYears(-1).Ticks,
            // MaxLimit = DateTime.Now.AddYears(1).Ticks,
        }
    ];

    public Axis[] FinanceYAxis => YAxes;
    private Axis[] YAxes = 
    [
        new Axis
        {
            Labeler = Labelers.Currency,
            LabelsPaint = new SolidColorPaint(SKColors.Wheat,8),
            Name = "Value Axis",
            CrosshairLabelsBackground = SKColors.DarkOrange.AsLvcColor(),
            CrosshairLabelsPaint = new SolidColorPaint(SKColors.DarkRed, 1),
            CrosshairPaint = new SolidColorPaint(SKColors.DarkOrange, 1),
            CrosshairSnapEnabled = true,
        }
    ];

    public Axis[] FinanceXAxis => XAxes;
    private Axis[] XAxes = 
    [
        new DateTimeAxis(TimeSpan.FromDays(30.4375),dateTime => dateTime.ToString("MMM - yy"))
        {
            LabelsPaint = new SolidColorPaint(SKColors.Wheat,8),
            Name = "Interval Axis",
            CrosshairLabelsBackground = SKColors.DarkOrange.AsLvcColor(),
            LabelsAlignment = Align.Start,
            CrosshairLabelsPaint = new SolidColorPaint(SKColors.DarkRed, 1),
            CrosshairPaint = new SolidColorPaint(SKColors.DarkOrange, 1),
            Position = AxisPosition.Start,
            Padding = new Padding(5,0)
            // MinLimit = DateTime.Now.AddYears(-1).Ticks,
            // MaxLimit = DateTime.Now.AddYears(1).Ticks,
        }
    ];
    
    public static ICartesianSeries<SkiaSharpDrawingContext> GetTodoLineSeries(object obj)
    {
        if (obj is not ChartLineSeries chartSeries)
        {
            return null;
        }

        var fillColor = Extensions.StringToColor(chartSeries.DisplayName);
        var fillPaint = new SolidColorPaint(fillColor.AsSKColor());
        
        return new LineSeries<ChartDataPoint>
        {
            GeometryStroke = new SolidColorPaint(SKColors.White,3),
            
            Values = chartSeries.Points,

            Name = chartSeries.DisplayName,
            
            Mapping = (point, index) => new Coordinate(((DateTime)point.Name).Ticks, point.Value),
            
            GeometrySize = 10,
            
            //Fill = fillPaint,
            
            GeometryFill = fillPaint,
            
            YToolTipLabelFormatter = point => TimeConverterService.Default.GetStringFromTimeSpan(TimeSpan.FromMinutes(point.Model.Value)),
        };
    }
    
    public static ICartesianSeries<SkiaSharpDrawingContext> FinanceColumnSeriesGetter(object obj)
    {
        if (obj is not ChartLineSeries chartSeries)
        {
            return null;
        }
        
        var fillColor = Extensions.StringToColor(chartSeries.DisplayName);
        var fillPaint = new SolidColorPaint(fillColor.AsSKColor());

        return new ColumnSeries<ChartDataPoint>
        {
            Stroke = new SolidColorPaint(SKColors.White,7),

            Values = chartSeries.Points,

            Name = chartSeries.DisplayName,
            
            Mapping = (point, index) => new Coordinate(((DateTime)point.Name).Ticks, point.Value),
            
            Fill = fillPaint,
        };
    }
}
