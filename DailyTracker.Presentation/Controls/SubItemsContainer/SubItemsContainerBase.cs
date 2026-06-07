using DailyTracker.Base.Domain.Common.Collections.Observable;
using DailyTracker.SharedUI;

namespace DailyTracker.Controls;

public partial class SubItemsContainerBase
{
    public ContainHelper ContainHelper { get; } = new();

    public ConditionContentManager EditButtonContentHelper { get; } = new()
    {
        Condition = true,
        TrueContent = char.ConvertFromUtf32(0xE785),
        FalseContent = char.ConvertFromUtf32(0xE72E),
    };

    public static readonly StyledProperty<string?> TitleProperty =
        AvaloniaProperty.Register<SubItemsContainerBase, string?>(nameof(Title));

    public string? Title
    {
        get => GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public static readonly StyledProperty<ICommand?> AddCommandProperty =
        AvaloniaProperty.Register<SubItemsContainerBase, ICommand?>(nameof(AddCommand));

    public ICommand? AddCommand
    {
        get => GetValue(AddCommandProperty);
        set => SetValue(AddCommandProperty, value);
    }

    public static readonly StyledProperty<ICommand?> DeleteCommandProperty =
        AvaloniaProperty.Register<SubItemsContainerBase, ICommand?>(nameof(DeleteCommand));

    public ICommand? DeleteCommand
    {
        get => GetValue(DeleteCommandProperty);
        set => SetValue(DeleteCommandProperty, value);
    }

    public static readonly StyledProperty<ICommand?> ClearCommandProperty =
        AvaloniaProperty.Register<SubItemsContainerBase, ICommand?>(nameof(ClearCommand));

    public ICommand? ClearCommand
    {
        get => GetValue(ClearCommandProperty);
        set => SetValue(ClearCommandProperty, value);
    }

    public static readonly StyledProperty<ICommand?> SelectionChangedCommandProperty =
        AvaloniaProperty.Register<SubItemsContainerBase, ICommand?>(nameof(SelectionChangedCommand));

    public ICommand? SelectionChangedCommand
    {
        get => GetValue(SelectionChangedCommandProperty);
        set => SetValue(SelectionChangedCommandProperty, value);
    }

    public static readonly StyledProperty<IDataTemplate?> ItemTemplateProperty =
        AvaloniaProperty.Register<SubItemsContainerBase, IDataTemplate?>(nameof(ItemTemplate));

    public IDataTemplate? ItemTemplate
    {
        get => GetValue(ItemTemplateProperty);
        set => SetValue(ItemTemplateProperty, value);
    }

    public static readonly StyledProperty<IEnumerable<IHaveDisplayName>?> SortOptionsProperty =
        AvaloniaProperty.Register<SubItemsContainerBase, IEnumerable<IHaveDisplayName>?>(nameof(SortOptions));

    public IEnumerable<IHaveDisplayName>? SortOptions
    {
        get => GetValue(SortOptionsProperty);
        set => SetValue(SortOptionsProperty, value);
    }

    public static readonly StyledProperty<IObservableRangedCollection?> SubItemsProperty =
        AvaloniaProperty.Register<SubItemsContainerBase, IObservableRangedCollection?>(nameof(SubItems));

    public IObservableRangedCollection? SubItems
    {
        get => GetValue(SubItemsProperty);
        set => SetValue(SubItemsProperty, value);
    }

    public static readonly StyledProperty<SubItemsContainerStateHolder?> StateHelperProperty =
        AvaloniaProperty.Register<SubItemsContainerBase, SubItemsContainerStateHolder?>(nameof(StateHelper));

    public SubItemsContainerStateHolder? StateHelper
    {
        get => GetValue(StateHelperProperty);
        set => SetValue(StateHelperProperty, value);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property == StateHelperProperty &&
            change.NewValue is SubItemsContainerStateHolder stateHolder)
        {
            UpdateStateHolder(stateHolder);
        }
    }

    protected virtual void UpdateStateHolder(SubItemsContainerStateHolder stateHolder)
    {
        stateHolder.ContainHelper = ContainHelper;
        stateHolder.EditHelper = EditButtonContentHelper;
    }
}