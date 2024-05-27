using DailyTracker.Application.Applogs;

namespace DailyTracker.Views;

public sealed partial class ApplogDataGridList : UserControl
{
    public ApplogDataGridList()
    {
        InitializeComponent();

        listGrid.SelectionChanging += (sender, args) => { };
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        HandleContextChanged(change);
    }

    private void HandleContextChanged(AvaloniaPropertyChangedEventArgs change)
    {
        if (change.Property != DataContextProperty || DataContext is null)
        {
            return;
        }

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