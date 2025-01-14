using DailyTracker.Application.Finances.ViewModels.HomeViewModel;
using DailyTracker.Base.Application.Extensions;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.VisualElements;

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