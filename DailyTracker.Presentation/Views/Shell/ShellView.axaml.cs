using Avalonia.Interactivity;
using Avalonia.Threading;
using DailyTracker.Application.ViewHolders.Shell;

namespace DailyTracker.Views;

public sealed partial class ShellView : UserControl, IPageWithViewModel<ShellViewModel>
{
    public ShellView()
    {
        InitializeComponent();
        
        // var _context = Ioc.Default.GetService<ShellViewModel>();
        //
        // _context.InitializeNavigationService(rootFrame);
        // var _dialogSerivce = Ioc.Default.GetService<IDialogService>();
        // _dialogSerivce.Initialize(() => TopLevel.GetTopLevel(this));
        //DataContext = _context;
    }

    private void OnUnlockClick(object sender, RoutedEventArgs e)
    {
        //var context = Ioc.Default.GetService<IDispatcherService>();
        //await ApplicationViewSwitcher.SwitchAsync(context.MainViewID);
    }

    public Task SetViewModelImpl(ShellViewModel viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModelImpl(viewModel), DispatcherPriority.Send);
        }

        InitializeNavigation();
        //InitializeDialog();

        DataContext = viewModel;

        return Task.CompletedTask;
    }

    public ShellViewModel PageViewModelImpl => DataContext as ShellViewModel;
    
    private void InitializeNavigation()
    {
        PageViewModelImpl.InitializeNavigationService(rootFrame);
    }

    private void InitializeDialog()
    {
        var _dialogSerivce = Ioc.Default.GetService<IDialogService>();
        _dialogSerivce.Initialize(() => TopLevel.GetTopLevel(this));
    }
}
