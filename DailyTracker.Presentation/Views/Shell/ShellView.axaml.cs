using Avalonia.Interactivity;

namespace DailyTracker.Views;

public sealed partial class ShellView : UserControl, IPageWithViewModel
{
    public ShellView()
    {
        InitializeComponent();
        
        var _context = Ioc.Default.GetService<ShellViewModel>();

        _context.InitializeNavigationService(rootFrame);
        var _dialogSerivce = Ioc.Default.GetService<IDialogService>();
        _dialogSerivce.Initialize(TopLevel.GetTopLevel(this));

        DataContext = _context;
    }

    private void OnUnlockClick(object sender, RoutedEventArgs e)
    {
        //var context = Ioc.Default.GetService<IDispatcherService>();
        //await ApplicationViewSwitcher.SwitchAsync(context.MainViewID);
    }

    public object PageViewModel => DataContext;
}
