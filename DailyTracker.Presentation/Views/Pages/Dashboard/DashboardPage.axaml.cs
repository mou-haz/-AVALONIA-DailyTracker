namespace DailyTracker.Views;

public sealed partial class DashboardPage : UserControl, IPageWithViewModel
{
    public DashboardPage()
    {
        InitializeComponent();
        DataContext = Ioc.Default.GetService<DashboardViewModel>();
    }

    public object PageViewModel => DataContext;
}