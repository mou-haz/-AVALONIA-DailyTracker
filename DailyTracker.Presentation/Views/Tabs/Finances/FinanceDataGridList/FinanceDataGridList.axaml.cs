using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Avalonia.Controls.Models.TreeDataGrid;
using Avalonia.Controls.Selection;
using DailyTracker.Application.Common.CommonViewModels.ListViewModels;
using DailyTracker.Application.Finances.Models.FinanceModels;
using DailyTracker.Application.Wallet.WalletModels;
using DailyTracker.Base.Application.Extensions;

namespace DailyTracker.Views;

public sealed partial class FinanceDataGridList : UserControl
{
    public FinanceDataGridList()
    {
        InitializeComponent();
    }

    protected override void OnDataContextEndUpdate()
    {
        if (DataContext is null)
        {
            return;
        }

        if (listGrid.RowSelection is not null)
        {
            listGrid.RowSelection.SelectionChanged += WeakListGridSelectionChangedEventListener.OnEvent;
        }
    }

    private WeakEventListener<FinanceDataGridList, object, TreeSelectionModelSelectionChangedEventArgs>?
        _weakListGridSelectionChangedEventListener;

    private WeakEventListener<FinanceDataGridList, object, TreeSelectionModelSelectionChangedEventArgs>
        WeakListGridSelectionChangedEventListener => _weakListGridSelectionChangedEventListener ??= new(this)
    {
        OnEventAction = (instance, _, _) =>
        {
            instance.dataGridListSection.SelectedItems = instance.listGrid.RowSelection.SelectedItems.AsList();
            (instance.DataContext as ListViewModelBase).SelectedItem = instance.listGrid.RowSelection.SelectedItem;
            (instance.DataContext as ListViewModelBase)?.SelectionChangedCommand.TryExecute();
        }
    };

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