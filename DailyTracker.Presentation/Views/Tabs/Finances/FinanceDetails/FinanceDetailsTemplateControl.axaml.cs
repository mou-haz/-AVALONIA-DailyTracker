using DailyTracker.MVVM.Finances.Models.Product;

namespace DailyTracker.Views;

public sealed partial class FinanceDetailsTemplateControl : BaseCustomDetails
{
    #region ProductsGridState

    public static readonly StyledProperty<SubItemsContainerWithExpanderStateHolder> ProductsGridStateProperty =
        AvaloniaProperty.Register<FinanceDetailsTemplateControl, SubItemsContainerWithExpanderStateHolder>(
            nameof(ProductsGridState));

    public SubItemsContainerWithExpanderStateHolder ProductsGridState
    {
        get => GetValue(ProductsGridStateProperty);
        set => SetValue(ProductsGridStateProperty, value);
    }

    #endregion

    public FinanceDetailsTemplateControl()
    {
        InitializeComponent();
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

        ProductsContainer.MaxHeight = 300;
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
        
        ProductsContainer.MaxHeight = double.PositiveInfinity;
    }
    
    private Expander? _currentExpanded;

    private void OnProductItemExpanding(object sender, CancelRoutedEventArgs args)
    {
        if (_currentExpanded == sender)
        {
            return;
        }

        _currentExpanded?.IsExpanded = false;
        _currentExpanded = sender as Expander;
    }

    private void OnProductItemCollapsed(object sender, RoutedEventArgs args)
    {
        if ((sender as Expander)?.DataContext is ProductModel model)
        {
            model.ValidateAllProperties();
        }
    }

}