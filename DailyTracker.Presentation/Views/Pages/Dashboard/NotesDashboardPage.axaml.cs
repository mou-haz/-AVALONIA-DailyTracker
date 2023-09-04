namespace DailyTracker.Views;

public sealed partial class NotesDashboardPage : UserControl, IPageWithViewModel
{
    public NotesDashboardPage()
    {
        this.InitializeComponent();
        DataContext = Ioc.Default.GetService<NotesDashboardViewModel>();
    }

    public object PageViewModel => DataContext;
}