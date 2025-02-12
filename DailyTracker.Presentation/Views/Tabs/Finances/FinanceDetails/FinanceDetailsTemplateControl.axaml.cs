namespace DailyTracker.Views;

public sealed partial class FinanceDetailsTemplateControl : BaseCustomDetails
{
    public FinanceDetailsTemplateControl()
    {
        InitializeComponent();
        
        detailsGrid.AddWeakSelectionChangedListener(treeDataGrid =>
        {
            deleteButton.CommandParameter = treeDataGrid.RowSelection?.SelectedItems?.AsList();
        });
    }

    protected override void UpdateToMiniLayout()
    {
        mainGrid.ColumnDefinitions = ColumnDefinitions.Parse("*");

        scroller.HorizontalScrollBarVisibility = ScrollBarVisibility.Auto;
        scroller.VerticalScrollBarVisibility = ScrollBarVisibility.Auto;

        Grid.SetRowSpan(informationPanel, 1);

        Grid.SetColumn(datesAndProductsPanel, 0);
        Grid.SetRow(datesAndProductsPanel, 2);
        Grid.SetRowSpan(datesAndProductsPanel, 1);
    }

    protected override void UpdateToNormalLayout()
    {
        mainGrid.ColumnDefinitions = ColumnDefinitions.Parse("*,10,*");

        scroller.HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled;
        scroller.VerticalScrollBarVisibility = ScrollBarVisibility.Disabled;

        Grid.SetRowSpan(informationPanel, 3);

        Grid.SetColumn(datesAndProductsPanel, 2);
        Grid.SetRow(datesAndProductsPanel, 0);
        Grid.SetRowSpan(datesAndProductsPanel, 3);
    }
}