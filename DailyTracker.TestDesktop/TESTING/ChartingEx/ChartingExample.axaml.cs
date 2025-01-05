using System;
using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using DailyTracker.Application.Common.Services.TimeConverterService;
using DailyTracker.Base.Application.Services.CommonServices;
using DailyTracker.Base.Application.Utilities.Charting.ChartingView.ChartDataPoint;
using DailyTracker.Base.Application.Utilities.Charting.ChartingView.ChartLineSeries;
using DailyTracker.Base.Application.ViewModels.ChartViewModelBase;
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
using Extensions = DailyTracker.Base.Domain.Common.Extensions.Extensions;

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

        //DataContext= new ChartingExViewModel(Ioc.Default.GetService<ICommonServices>());
    }

    private async void ChartingExample_Loaded(object? sender, RoutedEventArgs e)
    {
        //await ((ChartingExViewModel)DataContext).OnNavigatedTo(null);
    }
    
    public Func<object, IPieSeries<SkiaSharpDrawingContext>> SeriesGetter => TodoMainPieSeriesGetter;
    public Func<object, ICartesianSeries<SkiaSharpDrawingContext>> FinanceSeriesGetter => FinanceColumnSeriesGetter;
    public Func<object, ICartesianSeries<SkiaSharpDrawingContext>> TodoLineSeriesGetter => GetTodoLineSeries;
    public Func<object, ICartesianSeries<SkiaSharpDrawingContext>> TodoCategorySeriesGetter => TodoCategorySeriesGetterImpl;
    public Func<object, IPieSeries<SkiaSharpDrawingContext>> TodoPieSeriesGetter => TodoPieSeriesGetterImpl;

    public SolidColorPaint SeriesColorPaint => _seriesColorPaint; 
    private SolidColorPaint _seriesColorPaint = new SolidColorPaint()
    {
        SKTypeface = SKTypeface.FromFamilyName("El Messiri", SKFontStyle.Bold),
        Color = new SKColor(Colors.Red.R,Colors.Red.G,Colors.Red.B)
    };

    public static PieSeries<double> TodoMainPieSeriesGetter(object obj)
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

    }

    static string GetAngleAsPiePercent(double angle)
    {
        var result = angle / 360;
        return result.ToString("P2");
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

    private static readonly IList<string> todosXAxes2LabelsList = new List<string>();
    public Axis[] TodoXAxis2 => todosXAxes2;
    private Axis[] todosXAxes2 = 
    [
        new Axis
        {
            Labeler = index => index > todosXAxes2LabelsList.Count || index < 0 ? string.Empty : todosXAxes2LabelsList[(int)index],
            LabelsPaint = new SolidColorPaint(SKColors.Wheat,8),
            Name = "Category Axis",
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

    public static ICartesianSeries<SkiaSharpDrawingContext> TodoCategorySeriesGetterImpl(object obj)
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
            
            Mapping = (point, index) =>
            {
                var strName = point.Name.ToString();
                var categoryIndex = todosXAxes2LabelsList.IndexOf(strName);

                if (categoryIndex >= 0)
                {
                    return new Coordinate(categoryIndex, point.Value);
                }

                categoryIndex = todosXAxes2LabelsList.Count;
                todosXAxes2LabelsList.Add(strName);

                return new Coordinate(categoryIndex, point.Value);
            },
            
            Fill = fillPaint,
        };
    }
    
    public static IPieSeries<SkiaSharpDrawingContext> TodoPieSeriesGetterImpl(object obj)
    {
        if (obj is not ChartLineSeries chartSeries)
        {
            return null;
        }
        
        var fillColor = Extensions.StringToColor(chartSeries.DisplayName);
        var fillPaint = new SolidColorPaint(fillColor.AsSKColor());

        return  new PieSeries<ChartDataPoint>
            {
                Values = chartSeries.Points,
            
                Name = chartSeries.DisplayName,
            
                Fill = fillPaint,
            
                Mapping = (point , index) => new Coordinate(index,point.Value),
                
                ToolTipLabelFormatter = point => point.Model.Name + ": { " + GetAngleAsPiePercent(point.Visual.SweepAngle) + " }" +
                                                 Environment.NewLine +
                                                 point.Model.Value
            }
            /*new PieSeries<ChartDataPoint>
        {
            Stroke = new SolidColorPaint(SKColors.White,7),

            Values = chartSeries.Points,

            Name = chartSeries.DisplayName,
            
            Mapping = (point, index) =>
            {
                var strName = point.Name.ToString();
                var categoryIndex = todosXAxes2LabelsList.IndexOf(strName);

                if (categoryIndex >= 0)
                {
                    return new Coordinate(categoryIndex, point.Value);
                }

                categoryIndex = todosXAxes2LabelsList.Count;
                todosXAxes2LabelsList.Add(strName);

                return new Coordinate(categoryIndex, point.Value);
            },
            
            Fill = fillPaint,
        }*/;
    }
    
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
