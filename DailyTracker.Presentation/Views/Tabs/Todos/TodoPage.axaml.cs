using Avalonia.Layout;
using DailyTracker.Application.Common.Services.TimeConverterService;
using DailyTracker.Application.Todos.ViewModels.HomeViewModel;
using DailyTracker.Base.Application.Extensions.Commands;
using DailyTracker.Base.Domain.Common.EventListener;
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

    private VisualElement? titleElement;

    public VisualElement TitleElement => titleElement ??=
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

            var monthSpan = TimeSpan.FromDays(3.5);

            Axis newValue = DefaultLiveChart.GetDoubleAxis(LocalizationManager.Instance["Duration"].ToString(),
                value => TimeConverterService.Default.GetStringFromTimeSpan(TimeSpan.FromMinutes(value)));

            newValue.LabelsAlignment = Align.Start;
            newValue.MinStep = monthSpan.TotalMinutes;
            //newValue.UnitWidth = TimeSpan.TicksPerDay;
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

    private bool isMini;

    private void OnRootSizeChanged(object? sender, SizeChangedEventArgs e)
    {
        if (!e.WidthChanged)
        {
            return;
        }

        var newMini = e.NewSize.Width < 1_000;
        if (newMini == isMini)
        {
            return;
        }

        isMini = newMini;

        if (isMini)
        {
            navigationTiles.Orientation = Orientation.Vertical;
            mainGrid.ColumnDefinitions = [];
            mainGrid.RowDefinitions = RowDefinitions.Parse("Auto,7,*");

            Grid.SetColumn(navigationTiles, 0);
            Grid.SetRow(contentScroller, 2);

            contentGrid.ColumnDefinitions = [];
            contentGrid.RowDefinitions = RowDefinitions.Parse("*,5,*,5,*");

            //contentScroller.HorizontalScrollBarVisibility = ScrollBarVisibility.Auto;
            contentScroller.VerticalScrollBarVisibility = ScrollBarVisibility.Auto;
            
            var regionMinHeight = 300;

            Grid.SetRow(chartRegion, 0);
            chartRegion.MinHeight = regionMinHeight;

            Grid.SetRow(auxRegion, 2);
            Grid.SetColumn(auxRegion, 0);
            auxRegion.MinHeight = regionMinHeight;

            Grid.SetRow(quickSearchRegion, 4);
            quickSearchRegion.MinHeight = regionMinHeight;
        }
        else
        {
            navigationTiles.Orientation = Orientation.Horizontal;
            mainGrid.ColumnDefinitions = ColumnDefinitions.Parse("*,Auto");
            mainGrid.RowDefinitions = [];

            Grid.SetColumn(navigationTiles, 1);
            Grid.SetRow(contentScroller, 0);

            contentGrid.ColumnDefinitions = ColumnDefinitions.Parse("*,7,*");
            contentGrid.RowDefinitions = RowDefinitions.Parse("2*,7,3*");

            contentScroller.HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled;
            contentScroller.VerticalScrollBarVisibility = ScrollBarVisibility.Disabled;

            Grid.SetRow(chartRegion, 2);
            chartRegion.MinHeight = 0;

            Grid.SetRow(auxRegion, 0);
            Grid.SetColumn(auxRegion, 2);
            auxRegion.MinHeight = 0;

            Grid.SetRow(quickSearchRegion, 0);
            quickSearchRegion.MinHeight = 0;
        }
    }
}