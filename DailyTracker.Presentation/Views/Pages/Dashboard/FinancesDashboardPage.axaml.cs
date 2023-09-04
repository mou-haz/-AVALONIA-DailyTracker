namespace DailyTracker.Views;

public sealed partial class FinancesDashboardPage : UserControl, IPageWithViewModel
{
    public FinancesDashboardPage()
    {
        InitializeComponent();
        DataContext = Ioc.Default.GetService<FinancesDashboardViewModel>();
    }

    public object PageViewModel => DataContext;
}