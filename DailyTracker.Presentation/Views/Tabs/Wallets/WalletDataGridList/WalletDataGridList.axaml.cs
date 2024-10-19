using Avalonia.Controls.Selection;
using DailyTracker.Application.Common.CommonViewModels.ListViewModels;
using DailyTracker.Base.Application.Extensions;

namespace DailyTracker.Views;

public sealed partial class WalletDataGridList : UserControl
{
    public WalletDataGridList()
    {
        this.InitializeComponent();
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

    private WeakEventListener<WalletDataGridList, object, TreeSelectionModelSelectionChangedEventArgs>? _weakListGridSelectionChangedEventListener;

    private WeakEventListener<WalletDataGridList, object, TreeSelectionModelSelectionChangedEventArgs>
        WeakListGridSelectionChangedEventListener => _weakListGridSelectionChangedEventListener ??= new(this)
    {
        OnEventAction = (instance, _, _) =>
        {
            instance.dataGridListSection.SelectedItems = instance.listGrid.RowSelection.SelectedItems.AsList();
            (instance.DataContext as ListViewModelBase).SelectedItem = instance.listGrid.RowSelection.SelectedItem;
            (instance.DataContext as ListViewModelBase)?.SelectionChangedCommand.TryExecute();
        }
    };

}