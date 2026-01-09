using DailyTracker.MVVM.Wallet.ViewModels.Home;
using DispatcherPriority = Avalonia.Threading.DispatcherPriority;

namespace DailyTracker.Views;

public sealed partial class WalletPage : UserControl, IPageWithViewModel<WalletViewModel>
{
    public WalletPage()
    {
        InitializeComponent();

        //TOOD: using behaviors doesn't work, they seem to be unloaded when page unload and only load after event is actually fired
        var weakLoadedListener = new WeakEventListener<WalletPage, object, RoutedEventArgs>(this)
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

    public WalletViewModel? PageViewModelImpl => DataContext as WalletViewModel;

    public Task SetViewModelImpl(WalletViewModel viewModel)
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
        DefaultLiveChart.GetTitleVisual(LocalizationManager.Instance["DurationPerMonthForWalletsGroups"].ToString());

    public Axis[] YAxis
    {
        get
        {
            if (field is not null)
            {
                return field;
            }

            var monthSpan = TimeSpan.FromDays(3.5);

            Axis newValue = DefaultLiveChart.GetDoubleAxis(LocalizationManager.Instance["Value"].ToString(),
                value => value.ToString("0.###"));

            newValue.LabelsAlignment = Align.Start;
            newValue.MinStep = monthSpan.TotalMinutes;
            //newValue.UnitWidth = TimeSpan.TicksPerDay;
            newValue.NamePadding = new(5, 0);

            field = [newValue];
            return field;
        }
    }

    public Axis[] XAxis
    {
        get
        {
            if (field is not null)
            {
                return field;
            }

            Axis newValue = DefaultLiveChart.GetDatetimeAxis(
                LocalizationManager.Instance["DatetimeRange"].ToString(),
                dateTime => dateTime.ToString("MMM - yy"));

            newValue.NamePadding = new(0, 5);

            field = [newValue];
            return field;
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

            Grid.SetRow(quickSearchRegion, 0);
            quickSearchRegion.MinHeight = 0;
        }
    }
}