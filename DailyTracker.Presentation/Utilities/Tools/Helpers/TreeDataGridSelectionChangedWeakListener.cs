using Avalonia.Controls.Selection;
using DailyTracker.Base.Domain.Common.EventListener;

namespace DailyTracker;

public static class TreeDataGridSelectionChangedWeakListener
{
    public static void AddWeakSelectionChangedListener(this TreeDataGrid dataGrid,
        Action<TreeDataGrid> onSelectionChanged)
    {
        var weakGridListener = new WeakEventListener<TreeDataGrid, object?, AvaloniaPropertyChangedEventArgs>(
            dataGrid)
        {
            OnEventAction = (instance, _, args) =>
            {
                if (args.Property.Name is not nameof(TreeDataGrid.Source) || instance.RowSelection is null)
                {
                    return;
                }

                var weakRowSelectionListener = new WeakEventListener<TreeDataGrid, object?, PropertyChangedEventArgs>(
                    dataGrid)
                {
                    OnEventAction = (treeDataGrid, _, rowSelectionChangedArgs) =>
                    {
                        if (rowSelectionChangedArgs.PropertyName is not nameof(ITreeDataGridRowSelectionModel.SelectedItem))
                        {
                            return;
                        }

                        onSelectionChanged(treeDataGrid);
                    },

                    OnDetachAction = listener =>
                    {
                        if (dataGrid.RowSelection is { })
                        {
                            dataGrid.RowSelection.PropertyChanged -= listener.OnEvent;
                        }
                    },
                };

                instance.RowSelection.PropertyChanged += weakRowSelectionListener.OnEvent;
            },

            OnDetachAction = listener => dataGrid.PropertyChanged -= listener.OnEvent,
        };

        dataGrid.PropertyChanged += weakGridListener.OnEvent;
    }
}