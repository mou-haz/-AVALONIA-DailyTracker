using DailyTracker.MVVM.Finances.ViewModels.Home;
using DispatcherPriority = Avalonia.Threading.DispatcherPriority;

namespace DailyTracker.Views;

public sealed partial class FinancePage : ResponsiveUserControl, IPageWithViewModel<FinanceViewModel>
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

    public VisualElement TitleElement => field ??=
        DefaultLiveChart.GetTitleVisual(LocalizationManager.Instance["FinancesPerMonth"].ToString());

    public Axis[] YAxis
    {
        get
        {
            if (field is not null)
            {
                return field;
            }

            Axis newValue = DefaultLiveChart.GetDoubleAxis(LocalizationManager.Instance["Sum"].ToString(), value =>
                Labelers.FormatCurrency(Math.Round(value, 2), ",", ".", NumberFormatInfo.CurrentInfo.CurrencySymbol));

            newValue.LabelsAlignment = Align.Start;
            newValue.MinStep = 2_000;
            newValue.NamePadding = new(5, 0);

            field = [newValue];
            return field;
        }
    }

    public Axis[] XAxis => field ??=
    [
        DefaultLiveChart.GetDatetimeAxis(LocalizationManager.Instance["DatetimeRange"].ToString(),
            TimeSpan.FromDays(30.4375), 
            dateTime => dateTime.ToString("   MMM yy   "))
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