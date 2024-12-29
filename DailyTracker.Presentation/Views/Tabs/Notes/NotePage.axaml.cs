using DailyTracker.Application.Notes.ViewModels.HomeViewModel;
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
