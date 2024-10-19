using Avalonia.Controls.Models.TreeDataGrid;
using DailyTracker.Application.Applogs;
using DailyTracker.Application.Applogs.ApplogModel;
using DailyTracker.Domain.Entities.ApplogEntity;

namespace DailyTracker.Views;

public sealed partial class ApplogDataGridList : UserControl
{
    public ApplogDataGridList()
    {
        InitializeComponent();
    }

    protected override void OnDataContextChanged(EventArgs e)
    {
        listGrid.PropertyChanged += (sender, args) =>
        {
            if (args.Property.Name != nameof(listGrid.Source))
            {
                return;
            }

            listGrid.RowSelection.PropertyChanged += (sender, args) =>
            {
                if (args.PropertyName != nameof(listGrid.RowSelection.SelectedItem))
                {
                    return;
                }

                (DataContext as AppLogsViewModel).SelectedItem = listGrid.RowSelection!.SelectedItem;
            };
        };
    }
}