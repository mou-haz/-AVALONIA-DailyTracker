using DailyTracker.Application.Common.Services.TimeConverterService;
using DailyTracker.Application.Todos.ViewModels.HomeViewModel;
using DailyTracker.Base.Application.Extensions;
using LiveChartsCore.Drawing;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.VisualElements;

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