using DailyTracker.Application.Finances.ViewModels.HomeViewModel;
using DailyTracker.Base.Application.Extensions;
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

public sealed partial class FinancePage : UserControl, IPageWithViewModel<FinanceViewModel>
{
    public FinancePage()
    {
        InitializeComponent();
        
        var weakLoadedListener = new WeakEventListener<FinancePage, object, RoutedEventArgs>(this)
        {
            OnEventAction = async (instance, sender, args) =>
            {
                if (instance.PageViewModelImpl is null)
                {
                    return;
                }
                
                await instance.PageViewModelImpl.ViewIsRequestedCommand.TryExecuteAsync().ConfigureAwait(false);
            },

            OnDetachAction = (listener) => Loaded -= listener.OnEvent
        };

        Loaded += weakLoadedListener.OnEvent;
    }

    public FinanceViewModel PageViewModelImpl => DataContext as FinanceViewModel;

    public Task SetViewModelImpl(FinanceViewModel viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModelImpl(viewModel), DispatcherPriority.Send);
        }

        DataContext = viewModel;
        return Task.CompletedTask;
    }
    
    private VisualElement<SkiaSharpDrawingContext>? titleElement;
    public VisualElement<SkiaSharpDrawingContext> TitleElement => titleElement ??=
        DefaultLiveChart.GetTitleVisual(LocalizationManager.Instance["FinancesPerMonth"].ToString());

    private Axis[]? _yAxes;
    public Axis[] YAxis => _yAxes ??=
    [
        DefaultLiveChart.GetDoubleAxis(LocalizationManager.Instance["Sum"].ToString(), value =>
            Labelers.FormatCurrency(Math.Round(value, 2), ",", ".", NumberFormatInfo.CurrentInfo.CurrencySymbol))
    ];

    private Axis[]? _xAxes;
    public Axis[] XAxis => _xAxes ??=
    [
        DefaultLiveChart.GetDatetimeAxis(LocalizationManager.Instance["DatetimeRange"].ToString(),
            TimeSpan.FromDays(30.4375), dateTime => dateTime.ToString("MMM - yy"))
    ];
}