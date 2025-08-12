using DailyTracker.Base.Application.Charting.ChartingView.Point;
using DailyTracker.Base.Application.Charting.ChartingView.Series;
using DailyTracker.MVVM.Dashboard;
using LiveChartsCore.SkiaSharpView.VisualElements;
using DispatcherPriority = Avalonia.Threading.DispatcherPriority;

namespace DailyTracker.Views;

public sealed partial class DashboardPage : UserControl, IPageWithViewModel<DashboardViewModel>
{
    public DashboardPage()
    {
        InitializeComponent();
    }

    public DashboardViewModel PageViewModelImpl => DataContext as DashboardViewModel;

    public Task SetViewModelImpl(DashboardViewModel viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModelImpl(viewModel), DispatcherPriority.Send);
        }

        DataContext = viewModel;
        return Task.CompletedTask;
    }

    private bool isMini;

    private void OnGridSizeChanged(object? sender, SizeChangedEventArgs e)
    {
        /*if (!e.WidthChanged)
        {
            return;
        }

        var newMini = e.NewSize.Width < 1_000;
        if (newMini == isMini)
        {
            return;
        }

        isMini = newMini;

        todoDashboard.IsMini = isMini;
        financeDashboard.IsMini = isMini;

        if (isMini)
        {
            Classes.Add("IsMini");
            mainGrid.ColumnDefinitions = [];
            mainGrid.RowDefinitions = RowDefinitions.Parse("7*,10,7*,10,3*");

            scroller.VerticalScrollBarVisibility = ScrollBarVisibility.Auto;

            Grid.SetRow(financeDashboard, 2);
            Grid.SetRow(newThisMonthSection, 4);
        }
        else
        {
            Classes.Remove("IsMini");
            mainGrid.ColumnDefinitions = ColumnDefinitions.Parse("*,10,*");
            mainGrid.RowDefinitions = RowDefinitions.Parse("7*,10,3*");

            scroller.VerticalScrollBarVisibility = ScrollBarVisibility.Disabled;

            Grid.SetRow(financeDashboard, 0);
            Grid.SetRow(newThisMonthSection, 2);
        }*/
    }

    public Func<object, ISeries[]> TodoSeriesGetter => series => series is ChartLineSeries chart
        ? DefaultLiveChart.GetDefaultLineSeries(chart, (point, index) =>
        {
            var strName = point.Name is DateTime dateTime
                ? dateTime.ToString("dd MM yy")
                : point?.Name?.ToString() ?? string.Empty;

            var categoryIndex = todoXAxesLabelsList.IndexOf(strName);

            if (categoryIndex >= 0)
            {
                return new Coordinate(categoryIndex, point.Value);
            }

            categoryIndex = todoXAxesLabelsList.Count;
            todoXAxesLabelsList.Add(strName);

            return new Coordinate(categoryIndex, point.Value);
        })
        : null;

    public Func<object, ISeries[]> FinanceSeriesGetter => FinanceColumnSeriesGetter;

    public static ColumnSeries<ChartDataPoint>[] FinanceColumnSeriesGetter(object obj)
    {
        if (obj is not ChartLineSeries chartSeries)
        {
            return null;
        }

        var fillColor = Base.Domain.Common.Extensions.Extensions.StringToColor(chartSeries.DisplayName);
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

                    var categoryIndex = financeXAxesLabelsList.IndexOf(strName);

                    if (categoryIndex >= 0)
                    {
                        return new Coordinate(categoryIndex, point.Value);
                    }

                    categoryIndex = financeXAxesLabelsList.Count;
                    financeXAxesLabelsList.Add(strName);

                    return new Coordinate(categoryIndex, point.Value);
                },

                Fill = fillPaint,

                DataLabelsFormatter = point => point.Model.Name + ": " + point.Model.ValueString,
            }
        ];
    }
    
    public VisualElement TodoSeriesTitleElement => todoSeriesTitleElement;

    public VisualElement todoSeriesTitleElement = new LabelVisual()
    {
        Text = LocalizationManager.Instance["DurationByCategoryLabel"].ToString(),
        Paint = new SolidColorPaint()
        {
            SKTypeface = SKTypeface.FromFamilyName("Noto", SKTypefaceStyle.Bold),
            Color = SKColors.White,
        }
    };

    public VisualElement FinanceSeriesTitleElement => financeSeriesTitleElement;

    public VisualElement financeSeriesTitleElement = new LabelVisual()
    {
        Text = LocalizationManager.Instance["FinancesPerMonth"].ToString(),
        Paint = new SolidColorPaint()
        {
            SKTypeface = SKTypeface.FromFamilyName("Noto", SKTypefaceStyle.Bold),
            Color = SKColors.White,
        }
    };

    public Axis[] TodoYAxis 
    {
        get
        {
            if (todoYAxes is not null)
            {
                return todoYAxes;
            }

            var monthSpan = TimeSpan.FromDays(3.5);

            Axis newValue = DefaultLiveChart.GetDoubleAxis(LocalizationManager.Instance["Duration"].ToString(),
                value => TimeConverterService.Instance.GetStringFromTimeSpan(TimeSpan.FromMinutes(value)));

            newValue.LabelsAlignment = Align.Start;
            newValue.MinStep = monthSpan.TotalMinutes;
            //newValue.UnitWidth = TimeSpan.TicksPerDay;
            newValue.NamePadding = new(5, 0);

            todoYAxes = [newValue];
            return todoYAxes;
        }
    }

    private Axis[] todoYAxes;

    public Axis[] FinanceYAxis => financeYAxes;

    private Axis[] financeYAxes =
    [
        new Axis
        {
            Labeler = value =>
                Labelers.FormatCurrency(Math.Round(value, 2), ",", ".", NumberFormatInfo.CurrentInfo.CurrencySymbol),
            LabelsPaint = new SolidColorPaint(SKColors.Wheat, 8)
            {
                SKTypeface = SKTypeface.FromFamilyName("Noto", SKFontStyleWeight.Bold, SKFontStyleWidth.Normal,
                    SKFontStyleSlant.Upright)
            },
            Name = LocalizationManager.Instance["Sum"].ToString(),
            CrosshairLabelsBackground = SKColors.DarkOrange.AsLvcColor(),
            CrosshairLabelsPaint = new SolidColorPaint(SKColors.DarkRed, 1),
            CrosshairPaint = new SolidColorPaint(SKColors.DarkOrange, 1),
            CrosshairSnapEnabled = true,
        }
    ];

    private static readonly IList<string> financeXAxesLabelsList = new List<string>();
    public Axis[] FinanceXAxis => financeXAxes;

    private Axis[] financeXAxes =
    [
        new Axis
        {
            Labeler = index => index >= financeXAxesLabelsList.Count || index < 0
                ? string.Empty
                : financeXAxesLabelsList[(int)index],
            LabelsPaint = new SolidColorPaint(SKColors.Wheat, 8)
            {
                SKTypeface = SKTypeface.FromFamilyName("Noto", SKFontStyleWeight.Bold, SKFontStyleWidth.Normal,
                    SKFontStyleSlant.Upright)
            },
            Name = LocalizationManager.Instance["DatetimeRange"].ToString(),
            LabelsAlignment = Align.Middle,
            Position = AxisPosition.Start,
            Padding = new Padding(5, 0),
        }
    ];

    private static readonly IList<string> todoXAxesLabelsList = new List<string>();
    public Axis[] TodoXAxis => todoXAxes;

    private Axis[] todoXAxes =
    [
        new Axis
        {
            Labeler = index => index >= todoXAxesLabelsList.Count || index < 0 ? string.Empty : todoXAxesLabelsList[(int)index],
            LabelsPaint = new SolidColorPaint(SKColors.Wheat, 8)
            {
                SKTypeface = SKTypeface.FromFamilyName("Noto", SKFontStyleWeight.Bold, SKFontStyleWidth.Normal,
                    SKFontStyleSlant.Upright)
            },
            Name = LocalizationManager.Instance["DatetimeRange"].ToString(),
            LabelsAlignment = Align.Middle,
            Position = AxisPosition.Start,
            Padding = new Padding(5, 0),
        }
    ];
}