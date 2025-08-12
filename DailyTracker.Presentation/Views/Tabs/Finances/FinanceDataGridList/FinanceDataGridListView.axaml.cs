using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using DailyTracker.MVVM.Finances.ViewModels.List;
using DailyTracker.MVVM.Wallet.Models;
using DispatcherPriority = Avalonia.Threading.DispatcherPriority;

namespace DailyTracker.Views;

public sealed partial class FinanceDataGridListView : UserControl, IPageWithViewModel<FinanceDataGridListViewModel>
{
    public FinanceDataGridListView()
    {
        InitializeComponent();
    }

    public Task SetViewModelImpl(FinanceDataGridListViewModel viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModelImpl(viewModel), DispatcherPriority.Send);
        }

        DataContext = viewModel;
        return Task.CompletedTask;
    }

    public FinanceDataGridListViewModel PageViewModelImpl => DataContext as FinanceDataGridListViewModel;
    
    public static FuncMultiValueConverter<object, string> GetWalletName => new(
        args =>
        {
            var argArray = args.AsArray();
            if (argArray.Length < 2 || argArray[0] is not Dictionary<long, WalletModel> suggestedWallets ||
                argArray[1] is not long walletId)
            {
                return string.Empty;
            }

            ref var wallet = ref CollectionsMarshal.GetValueRefOrNullRef(suggestedWallets, walletId);

            return Unsafe.IsNullRef(ref wallet) ? string.Empty : wallet.Name;
        });

    public static readonly FuncMultiValueConverter<object, string> DoubleValueConverter = new(
        state =>
        {
            var paramArray = state.AsArray();

            if (paramArray.Length < 2 || paramArray[0] is not bool isLoading ||
                paramArray[1] is not double value)
            {
                return string.Empty;
            }

            return isLoading
                ? Application.Localization.Resources.Loading
                : value.ToString("#.##");
        });
}
