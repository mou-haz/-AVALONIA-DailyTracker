using DailyTracker.MVVM.Notes.ViewModels.Home;
using DispatcherPriority = Avalonia.Threading.DispatcherPriority;

namespace DailyTracker.Views;

public sealed partial class NotePage : ResponsiveUserControl, IPageWithViewModel<NoteViewModel>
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

    public VisualElement TitleElement => field ??=
        DefaultLiveChart.GetTitleVisual("Notepoints Datetime / Values");

    public Axis[] YAxis => field ??=
    [
        DefaultLiveChart.GetDoubleAxis(LocalizationManager.Instance["Value"].ToString())
    ];

    public Axis[] XAxis => field ??=
    [
        DefaultLiveChart.GetDatetimeAxis(LocalizationManager.Instance["DatetimeRange"].ToString(),
            TimeSpan.FromDays(30.4375), dateTime => dateTime.ToString("MMM - yy"))
    ];

    protected override void RespondImpl(bool isMini, Size newSize)
    {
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

            contentGrid.ColumnDefinitions = [];
            contentGrid.RowDefinitions = RowDefinitions.Parse("2*,7,3*");

            contentScroller.HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled;
            contentScroller.VerticalScrollBarVisibility = ScrollBarVisibility.Disabled;

            Grid.SetRow(chartRegion, 2);
            chartRegion.MinHeight = 0;

            Grid.SetRow(quickSearchRegion, 0);
            quickSearchRegion.MinHeight = 0;
        }
    }
}