using DailyTracker.MVVM.Base.Operation;
using DailyTracker.MVVM.Base.SummaryItems;

namespace DailyTracker.Controls;

public sealed class NotificationTreeControl : TemplatedControl
{
    public IDataTemplate? ItemTemplate
    {
        get => GetValue(ItemTemplateProperty);
        set => SetValue(ItemTemplateProperty, value);
    }

    public static readonly StyledProperty<IDataTemplate?> ItemTemplateProperty =
        ItemsControl.ItemTemplateProperty.AddOwner<NotificationTreeControl>(
            new StyledPropertyMetadata<IDataTemplate?>(null));

    public SelectionMode SelectionMode
    {
        get => GetValue(SelectionModeProperty);
        set => SetValue(SelectionModeProperty, value);
    }

    public static readonly StyledProperty<SelectionMode> SelectionModeProperty =
        TreeView.SelectionModeProperty.AddOwner<NotificationTreeControl>(
            new StyledPropertyMetadata<SelectionMode>(SelectionMode.Multiple));

    public ISummaryItem Root
    {
        get => GetValue(RootProperty);
        set => SetValue(RootProperty, value);
    }

    public static readonly StyledProperty<ISummaryItem> RootProperty =
        AvaloniaProperty.Register<NotificationTreeControl, ISummaryItem>(
            nameof(Root));

    public IObservableOperation RefreshOperation
    {
        get => GetValue(RefreshOperationProperty);
        set => SetValue(RefreshOperationProperty, value);
    }

    public static readonly StyledProperty<IObservableOperation> RefreshOperationProperty =
        AvaloniaProperty.Register<NotificationTreeControl, IObservableOperation>(
            nameof(RefreshOperation));

    public ICommand HeaderCommand
    {
        get => GetValue(HeaderCommandProperty);
        set => SetValue(HeaderCommandProperty, value);
    }

    public static readonly StyledProperty<ICommand> HeaderCommandProperty =
        AvaloniaProperty.Register<NotificationTreeControl, ICommand>(
            nameof(HeaderCommand));

    public ICommand SelectionChangedCommand
    {
        get => GetValue(SelectionChangedCommandProperty);
        set => SetValue(SelectionChangedCommandProperty, value);
    }

    public static readonly StyledProperty<ICommand> SelectionChangedCommandProperty =
        AvaloniaProperty.Register<NotificationTreeControl, ICommand>(
            nameof(SelectionChangedCommand));


    public int PredictedCount
    {
        get => GetValue(PredictedCountProperty);
        set => SetValue(PredictedCountProperty, value);
    }

    public static readonly StyledProperty<int> PredictedCountProperty =
        AvaloniaProperty.Register<NotificationTreeControl, int>(
            nameof(PredictedCount), 5);

    public bool IsExpandedAtStart
    {
        get => GetValue(IsExpandedAtStartProperty);
        set => SetValue(IsExpandedAtStartProperty, value);
    }

    public static readonly StyledProperty<bool> IsExpandedAtStartProperty =
        AvaloniaProperty.Register<NotificationTreeControl, bool>(
            nameof(IsExpandedAtStart));

    public IList<object> SelectedItems
    {
        get => GetValue(SelectedItemsProperty);
        set => SetValue(SelectedItemsProperty, value);
    }

    public static readonly StyledProperty<IList<object>> SelectedItemsProperty =
        AvaloniaProperty.Register<NotificationTreeControl, IList<object>>(
            nameof(SelectedItems));

    public object SelectedItem
    {
        get => GetValue(SelectedItemProperty);
        set => SetValue(SelectedItemProperty, value);
    }

    public static readonly StyledProperty<object> SelectedItemProperty =
        AvaloniaProperty.Register<NotificationTreeControl, object>(
            nameof(SelectedItem));
}