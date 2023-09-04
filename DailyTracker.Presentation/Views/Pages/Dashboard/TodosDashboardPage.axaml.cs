namespace DailyTracker.Views;

public sealed partial class TodosDashboardPage : UserControl, IPageWithViewModel
{
    public TodosDashboardPage()
    {
        InitializeComponent();
        DataContext = Ioc.Default.GetService<TodosDashboardViewModel>();
    }

    public object PageViewModel => DataContext;
}