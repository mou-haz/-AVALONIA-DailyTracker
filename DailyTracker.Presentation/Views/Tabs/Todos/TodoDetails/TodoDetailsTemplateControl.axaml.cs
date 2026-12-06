namespace DailyTracker.Views;

public sealed partial class TodoDetailsTemplateControl : BaseCustomDetails
{
    #region CheckpointsGridState

    public static readonly StyledProperty<SubItemsContainerWithExpanderStateHolder> CheckpointsGridStateProperty =
        AvaloniaProperty.Register<TodoDetailsTemplateControl, SubItemsContainerWithExpanderStateHolder>(
            nameof(CheckpointsGridState));

    public SubItemsContainerWithExpanderStateHolder CheckpointsGridState
    {
        get => GetValue(CheckpointsGridStateProperty);
        set => SetValue(CheckpointsGridStateProperty, value);
    }

    #endregion

    public TodoDetailsTemplateControl()
    {
        InitializeComponent();
    }

    protected override void UpdateToMiniLayout()
    {
        mainGrid.ColumnDefinitions = ColumnDefinitions.Parse("*");

        scroller.HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled;
        scroller.VerticalScrollBarVisibility = ScrollBarVisibility.Auto;

        Grid.SetRowSpan(informationPanel, 1);

        Grid.SetColumn(datesAndCheckpointsPanel, 0);
        Grid.SetRow(datesAndCheckpointsPanel, 2);
        Grid.SetRowSpan(datesAndCheckpointsPanel, 1);

        CheckpointsContainer.MaxHeight = 300;
    }

    protected override void UpdateToNormalLayout()
    {
        mainGrid.ColumnDefinitions = ColumnDefinitions.Parse("*,10,*");

        scroller.HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled;
        scroller.VerticalScrollBarVisibility = ScrollBarVisibility.Disabled;

        Grid.SetRowSpan(informationPanel, 3);

        Grid.SetColumn(datesAndCheckpointsPanel, 2);
        Grid.SetRow(datesAndCheckpointsPanel, 0);
        Grid.SetRowSpan(datesAndCheckpointsPanel, 3);

        CheckpointsContainer.MaxHeight = double.PositiveInfinity;
    }
}