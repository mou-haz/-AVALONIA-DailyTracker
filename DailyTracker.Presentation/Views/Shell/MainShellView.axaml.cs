namespace DailyTracker.Views;

public sealed partial class MainShellView : UserControl, IPageWithViewModel
{
    public MainShellView()
    {
        InitializeComponent();

        var _context = Ioc.Default.GetService<MainShellViewModel>();
        _context.InitializeNavigationService(rootFrame);

        DataContext = _context;
    }

    public object PageViewModel => DataContext;
}