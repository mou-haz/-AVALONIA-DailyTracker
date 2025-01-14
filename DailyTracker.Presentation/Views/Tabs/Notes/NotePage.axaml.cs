using DailyTracker.Application.Notes.ViewModels.HomeViewModel;
using DailyTracker.Base.Application.Extensions;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.VisualElements;

namespace DailyTracker.Views;

public sealed partial class NotePage : UserControl, IPageWithViewModel<NoteViewModel>
{
    public NotePage()
    {
        InitializeComponent();
        
        //TOOD: using behaviors doesn't work, they seem to be unloaded when page unload and only load after event is actually fired
        var weakLoadedListener = new WeakEventListener<NotePage, object, RoutedEventArgs>(this)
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

    public NoteViewModel PageViewModelImpl => DataContext as NoteViewModel;

    public Task SetViewModelImpl(NoteViewModel viewModel)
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
        DefaultLiveChart.GetTitleVisual("Notepoints Datetime / Values");

    private Axis[]? _yAxes;

    public Axis[] YAxis => _yAxes ??=
    [
        DefaultLiveChart.GetDoubleAxis(LocalizationManager.Instance["Value"].ToString())
    ];

    private Axis[]? _xAxes;
    public Axis[] XAxis => _xAxes ??=
    [
        DefaultLiveChart.GetDatetimeAxis(LocalizationManager.Instance["DatetimeRange"].ToString(),
            TimeSpan.FromDays(30.4375), dateTime => dateTime.ToString("MMM - yy"))
    ];
}
