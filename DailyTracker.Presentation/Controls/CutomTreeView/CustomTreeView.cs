using Avalonia.Controls.Presenters;
using Avalonia.Controls.Primitives;

namespace DailyTracker.Controls;

public sealed class CustomTreeView : TreeView
{
    protected override Type StyleKeyOverride => typeof(TreeView);

    private ItemsPresenter _listView;
    //public new event SelectionChangedEventHandler SelectionChanged;

    #region CustomSelectedItems

    // Selected items doesn't trigger on update, this a dependancy property wrapper to overcome this
    // Alternativly, you can assign a command to selection changed command and do whatever u want
    public IList<object> CustomSelectedItems
    {
        get => GetValue(CustomSelectedItemsProperty);
        set => SetValue(CustomSelectedItemsProperty, value);
    }

    public static readonly StyledProperty<IList<object>> CustomSelectedItemsProperty =
        AvaloniaProperty.Register<CustomTreeView, IList<object>>(
            nameof(CustomSelectedItems));

    #endregion

    #region LoadAsyncCommand

    public ICommand LoadAsyncCommand
    {
        get => (ICommand)GetValue(LoadAsyncCommandProperty);
        set => SetValue(LoadAsyncCommandProperty, value);
    }

    public static readonly StyledProperty<ICommand> LoadAsyncCommandProperty =
        AvaloniaProperty.Register<CustomTreeView, ICommand>(
            nameof(CustomSelectedItems));

    #endregion

    #region NodeTappedCommand

    public ICommand NodeTappedCommand
    {
        get => GetValue(NodeTappedCommandProperty);
        set => SetValue(NodeTappedCommandProperty, value);
    }

    public static readonly StyledProperty<ICommand> NodeTappedCommandProperty =
        AvaloniaProperty.Register<CustomTreeView, ICommand>(
            nameof(CustomSelectedItems));

    #endregion

    #region PopulationMode

    public LoadType PopulationMode
    {
        get => GetValue(PopulationModeProperty);
        set => SetValue(PopulationModeProperty, value);
    }

    public static readonly StyledProperty<LoadType> PopulationModeProperty =
        AvaloniaProperty.Register<CustomTreeView, LoadType>(
            nameof(CustomSelectedItems));

    #endregion

    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        //_listView = e.NameScope.Find("PART_ItemsPresenter") as ItemsPresenter;
    }
}