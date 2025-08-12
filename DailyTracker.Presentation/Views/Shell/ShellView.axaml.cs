using DailyTracker.Base.Application.Services.Dialog;
using DailyTracker.MVVM.Base.ViewModels.Base.Shell;
using DispatcherPriority = Avalonia.Threading.DispatcherPriority;

namespace DailyTracker.Views;

public sealed partial class ShellView : UserControl, IPageWithViewModel<ShellViewModel>
{
    public ShellView()
    {
        InitializeComponent();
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

        viewModel.InitializeNavigationService(rootFrame);
        InitializeDialog();

        DataContext = viewModel;

        return Task.CompletedTask;
    }

    public ShellViewModel? PageViewModelImpl => DataContext as ShellViewModel;

    private void InitializeDialog()
    {
        var _dialogSerivce = Ioc.Default.GetService<IDialogService>();
        _dialogSerivce.Initialize(() => TopLevel.GetTopLevel(this));
    }
}