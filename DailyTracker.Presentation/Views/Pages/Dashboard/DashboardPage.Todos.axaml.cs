using DailyTracker.Application.Common.Services.TimeConverterService;
using DailyTracker.Application.Dashboard.TodosDashboard;
using DailyTracker.Base.Application.Utilities.Charting.ChartingView.ChartDataPoint;
using DailyTracker.Presentation.Utilities.Extensions;
using LiveChartsCore.Kernel.Sketches;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using Extensions = DailyTracker.Base.Domain.Common.Extensions.Extensions;

namespace DailyTracker.Views;

public sealed partial class TodosDashboardPage : UserControl, IPageWithViewModel
{
    const string LRM = "\u200E";
    
    public TodosDashboardPage()
    {
        InitializeComponent();
    }

    public Func<object, IChartSeries<SkiaSharpDrawingContext>[]> SeriesGetter => TodoPieSeriesGetter;

    public SolidColorPaint SeriesColorPaint => _seriesColorPaint;

    private SolidColorPaint _seriesColorPaint = new SolidColorPaint()
    {
        SKTypeface = SKTypeface.FromFamilyName("Noto", SKFontStyle.Bold),
        Color = new SKColor(Colors.Red.R, Colors.Red.G, Colors.Red.B)
    };

    public static PieSeries<double>[] TodoPieSeriesGetter(object obj)
    {
        if (obj is not ChartDataPoint chartPoint)
        {
            return null;
        }

        return
        [
            new PieSeries<double>
            {
                Values = new[] { chartPoint.Value },

                Name = chartPoint.Name.ToString(),

                ToolTipLabelFormatter = point =>
                    chartPoint.Name + ": { " + LRM + GetAngleAsPiePercent(point.Visual.SweepAngle) + LRM + " }" +
                    Environment.NewLine +
                    TimeConverterService.Default.GetStringFromTimeSpan(TimeSpan.FromMinutes(point.Model)),

                Fill = new SolidColorPaint(Extensions.StringToColor(chartPoint.Name.ToString()).AsSKColor()),

            }
        ];

        string GetAngleAsPiePercent(double angle)
        {
            var result = angle / 360;
            return result.ToString("P2");
        }
    }

    public object PageViewModel => DataContext;

    public Task SetViewModel(object viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModel(viewModel), DispatcherPriority.Send);
        }

        if (viewModel is not TodosDashboardViewModel _TodosDashboardViewModel)
        {
            return Task.CompletedTask;
        }

        DataContext = _TodosDashboardViewModel;
        return Task.CompletedTask;
    }
}