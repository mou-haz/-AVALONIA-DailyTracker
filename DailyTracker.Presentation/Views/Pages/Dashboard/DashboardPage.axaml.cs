using DailyTracker.Application.Dashboard;
using Action = System.Action;

namespace DailyTracker.Views;

public sealed partial class DashboardPage : UserControl, IPageWithViewModel<DashboardViewModel>
{
    public DashboardPage()
    {
        InitializeComponent();
    }

    public DashboardViewModel PageViewModelImpl => DataContext as DashboardViewModel;

    public Task SetViewModelImpl(DashboardViewModel viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModelImpl(viewModel), DispatcherPriority.Send);
        }

        DataContext = viewModel;
        return Task.CompletedTask;
    }

    private bool isMini;

    private void OnGridSizeChanged(object? sender, SizeChangedEventArgs e)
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

        todoDashboard.IsMini = isMini;
        financeDashboard.IsMini = isMini;

        if (isMini)
        {
            Classes.Add("IsMini");
            mainGrid.ColumnDefinitions = [];
            mainGrid.RowDefinitions = RowDefinitions.Parse("7*,10,7*,10,3*");

            Grid.SetRow(financeDashboard, 2);
            Grid.SetRow(newThisMonthSection, 4);
            ScrollViewer.SetVerticalScrollBarVisibility(mainGrid, ScrollBarVisibility.Visible);
        }
        else
        {
            Classes.Remove("IsMini");
            mainGrid.ColumnDefinitions = ColumnDefinitions.Parse("*,10,*");
            mainGrid.RowDefinitions = RowDefinitions.Parse("7*,10,3*");

            Grid.SetRow(financeDashboard, 0);
            Grid.SetRow(newThisMonthSection, 2);
            ScrollViewer.SetVerticalScrollBarVisibility(mainGrid, ScrollBarVisibility.Disabled);
        }
    }
}