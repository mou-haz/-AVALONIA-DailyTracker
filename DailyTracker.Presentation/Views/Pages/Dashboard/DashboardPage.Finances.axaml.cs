using DailyTracker.Application.Dashboard.FinancesDashboard;
using DailyTracker.Base.Application.Utilities.Charting.ChartingView.ChartDataPoint;
using DailyTracker.Base.Application.Utilities.Charting.ChartingView.ChartLineSeries;
using DailyTracker.Presentation.Utilities.Extensions;
using LiveChartsCore;
using LiveChartsCore.Drawing;
using LiveChartsCore.Kernel;
using LiveChartsCore.Kernel.Sketches;
using LiveChartsCore.Measure;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using LiveChartsCore.SkiaSharpView.VisualElements;
using LiveChartsCore.VisualElements;
using SkiaSharp;
using Extensions = DailyTracker.Base.Domain.Common.Extensions.Extensions;

namespace DailyTracker.Views;

public sealed partial class FinancesDashboardPage : UserControl, IPageWithViewModel
{
    public FinancesDashboardPage()
    {
        InitializeComponent();
        //ViewModel ??= Ioc.Default.GetService<FinancesDashboardViewModel>();
    }

    public Func<object, IChartSeries<SkiaSharpDrawingContext>[]> SeriesGetter => FinanceColumnSeriesGetter;

    public SolidColorPaint SeriesColorPaint => _seriesColorPaint; 
    private SolidColorPaint _seriesColorPaint = new SolidColorPaint()
    {
        SKTypeface = SKTypeface.FromFamilyName("Noto", SKFontStyle.Bold),
        Color = new SKColor(Colors.Red.R,Colors.Red.G,Colors.Red.B)
    };

    public static ColumnSeries<ChartDataPoint>[] FinanceColumnSeriesGetter(object obj)
    {
        if (obj is not ChartLineSeries chartSeries)
        {
            return null;
        }
        
        var fillColor = Extensions.StringToColor(chartSeries.DisplayName);
        var fillPaint = new SolidColorPaint(fillColor.AsSKColor());

        return
        [
            new ColumnSeries<ChartDataPoint>
            {
                Stroke = new SolidColorPaint(SKColors.White, 7),

                Values = chartSeries.Points,

                Name = chartSeries.DisplayName,

                Mapping = (point, index) =>
                {
                    var strName = point.Name is DateTime dateTime
                        ? dateTime.ToString("MMM - yy")
                        : point?.Name?.ToString() ?? string.Empty;

                    var categoryIndex = XAxesLabelsList.IndexOf(strName);

                    if (categoryIndex >= 0)
                    {
                        return new Coordinate(categoryIndex, point.Value);
                    }

                    categoryIndex = XAxesLabelsList.Count;
                    XAxesLabelsList.Add(strName);

                    return new Coordinate(categoryIndex, point.Value);
                },

                Fill = fillPaint,

                DataLabelsFormatter = point => point.Model.Name + ": " + point.Model.Value,
            }
        ];
    }

    public VisualElement<SkiaSharpDrawingContext> TitleElement => titleElement;
    public VisualElement<SkiaSharpDrawingContext> titleElement = new LabelVisual()
    {
        Text = LocalizationManager.Instance["DurationByCategoryLabel"].ToString(),
        Paint = new SolidColorPaint()
        {
            SKTypeface = SKTypeface.FromFamilyName("Noto", SKTypefaceStyle.Bold),
            Color = SKColors.White,
        }
    };
    
    public Axis[] FinanceYAxis => YAxes;
    private Axis[] YAxes = 
    [
        new Axis
        {
            Labeler = value => Labelers.FormatCurrency(Math.Round(value,2), ",", ".", NumberFormatInfo.CurrentInfo.CurrencySymbol),
            LabelsPaint = new SolidColorPaint(SKColors.Wheat,8)
            {
                SKTypeface = SKTypeface.FromFamilyName("Noto", SKFontStyleWeight.Bold, SKFontStyleWidth.Normal, SKFontStyleSlant.Upright)
            },
            Name = LocalizationManager.Instance["Sum"].ToString(),
            CrosshairLabelsBackground = SKColors.DarkOrange.AsLvcColor(),
            CrosshairLabelsPaint = new SolidColorPaint(SKColors.DarkRed, 1),
            CrosshairPaint = new SolidColorPaint(SKColors.DarkOrange, 1),
            CrosshairSnapEnabled = true,
        }
    ];

    private static readonly IList<string> XAxesLabelsList = new List<string>();
    public Axis[] FinanceXAxis => XAxes;
    private Axis[] XAxes = 
    [
        new Axis
        {
            Labeler = index => index > XAxesLabelsList.Count || index < 0 ? string.Empty : XAxesLabelsList[(int)index],
            LabelsPaint = new SolidColorPaint(SKColors.Wheat,8)
            {
                SKTypeface = SKTypeface.FromFamilyName("Noto", SKFontStyleWeight.Bold, SKFontStyleWidth.Normal, SKFontStyleSlant.Upright)
            },
            Name = LocalizationManager.Instance["DatetimeRange"].ToString(),
            //CrosshairLabelsBackground = SKColors.DarkOrange.AsLvcColor(),
            LabelsAlignment = Align.Middle,
            //CrosshairLabelsPaint = new SolidColorPaint(SKColors.DarkRed, 1),
            //CrosshairPaint = new SolidColorPaint(SKColors.DarkOrange, 1),
            Position = AxisPosition.Start,
            Padding = new Padding(5,0),
        }
    ];

    public object PageViewModel => DataContext;

    public Task SetViewModel(object viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModel(viewModel), DispatcherPriority.Send);
        }

        if (viewModel is FinancesDashboardViewModel _FinancesDashboardViewModel)
        {
            DataContext = _FinancesDashboardViewModel;
        }

        return Task.CompletedTask;
    }
}