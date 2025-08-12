using DailyTracker.MVVM.Wallet.ViewModels.List;
using DispatcherPriority = Avalonia.Threading.DispatcherPriority;

namespace DailyTracker.Views;

public sealed partial class WalletDataGridListView : UserControl, IPageWithViewModel<WalletDataGridListViewModel>
{
    public WalletDataGridListView()
    {
        InitializeComponent();
    }
   
    public Task SetViewModelImpl(WalletDataGridListViewModel viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModelImpl(viewModel), DispatcherPriority.Send);
        }

        DataContext = viewModel;
        return Task.CompletedTask;
    }

    public WalletDataGridListViewModel PageViewModelImpl => DataContext as WalletDataGridListViewModel;
}

