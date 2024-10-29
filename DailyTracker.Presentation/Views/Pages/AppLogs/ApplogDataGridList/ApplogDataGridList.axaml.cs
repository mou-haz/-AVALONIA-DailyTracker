using DailyTracker.Application.Applogs;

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