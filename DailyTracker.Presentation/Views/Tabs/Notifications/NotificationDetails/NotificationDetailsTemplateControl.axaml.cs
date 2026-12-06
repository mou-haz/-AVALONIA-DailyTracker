namespace DailyTracker.Views;

public sealed partial class NotificationDetailsTemplateControl : BaseCustomDetails
{
    public NotificationDetailsTemplateControl()
    {
        InitializeComponent();
    }

    protected override void UpdateToMiniLayout()
    {
        mainGrid.ColumnDefinitions = ColumnDefinitions.Parse("*");

        scroller.HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled;
        scroller.VerticalScrollBarVisibility = ScrollBarVisibility.Auto;

        Grid.SetColumn(settingsPanel, 0);
        Grid.SetRow(settingsPanel, 2);
        Grid.SetRowSpan(settingsPanel, 1);
    }

    protected override void UpdateToNormalLayout()
    {
        mainGrid.ColumnDefinitions = ColumnDefinitions.Parse("*,10,*");

        scroller.HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled;
        scroller.VerticalScrollBarVisibility = ScrollBarVisibility.Disabled;

        Grid.SetColumn(settingsPanel, 2);
        Grid.SetRow(settingsPanel, 0);
        Grid.SetRowSpan(settingsPanel, 3);
    }
}