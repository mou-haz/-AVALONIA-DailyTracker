using DailyTracker.Application.Common.Services.TimeConverterService;
using DailyTracker.Application.Todos.ViewModels.HomeViewModel;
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

public sealed partial class TodoPage : UserControl, IPageWithViewModel<TodoViewModel>
{
    public TodoPage()
    {
        InitializeComponent();

        //TOOD: using behaviors doesn't work, they seem to be unloaded when page unload and only load after event is actually fired
        var weakLoadedListener = new WeakEventListener<TodoPage, object, RoutedEventArgs>(this)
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

    public TodoViewModel? PageViewModelImpl => DataContext as TodoViewModel;

    public Task SetViewModelImpl(TodoViewModel viewModel)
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
        DefaultLiveChart.GetTitleVisual(LocalizationManager.Instance["DurationPerMonthForTodosGroups"].ToString());

    private Axis[]? _yAxes;

    public Axis[] YAxis
    {
        get
        {
            if (_yAxes is not null)
            {
                return _yAxes;
            }

            var monthSpan = TimeSpan.FromDays(7);

            Axis newValue = DefaultLiveChart.GetDoubleAxis(LocalizationManager.Instance["Duration"].ToString(),
                value => TimeConverterService.Default.GetStringFromTimeSpan(TimeSpan.FromMinutes(value)));

            newValue.LabelsAlignment = Align.Start;
            newValue.UnitWidth = monthSpan.TotalMinutes;
            newValue.NamePadding = new(5, 0);
            
            _yAxes = [newValue];
            return _yAxes;
        }
    }
    
    private Axis[]? _xAxes;

    public Axis[] XAxis
    {
        get
        {
            if (_xAxes is not null)
            {
                return _xAxes;
            }

            Axis newValue = DefaultLiveChart.GetDatetimeAxis(
                LocalizationManager.Instance["DatetimeRange"].ToString(), 
                dateTime => dateTime.ToString("MMM - yy"));

            newValue.NamePadding = new(0, 5);
            
            _xAxes = [newValue];
            return _xAxes;
        }
    }

}