using CommunityToolkit.Mvvm.ComponentModel;
using DailyTracker.MVVM.Base.BaseModels;
using DailyTracker.SharedUI;

namespace DailyTracker.Controls;

public partial class SubItemsContainerStateHolder : ObservableObject
{
    [ObservableProperty] public partial ContainHelper ContainHelper { get; set; }
    [ObservableProperty] public partial ConditionContentManager EditHelper { get; set; }
    [ObservableProperty] public partial IValueChangedMonitor? ValueChangedMonitor { get; set; }
}

public sealed partial class SubItemsContainerWithExpanderStateHolder : SubItemsContainerStateHolder
{
    [ObservableProperty] public partial AvaloniaOnlyOneExpandingChecker ExpanderChecker { get; set; }
}

public sealed partial class AvaloniaOnlyOneExpandingChecker : ObservableObject
{
    [ObservableProperty] public partial Expander? CurrentExpanded { get; private set; }
    [ObservableProperty] public partial object? Context { get; private set; }

    public void UpdateContext(object? sender, object? context) => Context = context;

    public void OnExpanding(object? sender, CancelRoutedEventArgs _)
    {
        if (sender is not Expander expander)
        {
            return;
        }

        CurrentExpanded = expander;
        if (expander?.DataContext is not { } context ||
            ReferenceEquals(CurrentExpanded?.DataContext, context))
        {
            return;
        }

        Context = CurrentExpanded?.DataContext;
    }

    public void OnCollapsed(object? sender, RoutedEventArgs _)
    {
        if (sender is not Expander expander)
        {
            return;
        }

        if (expander?.DataContext is BaseModel model)
        {
            model.ValidateAllProperties();
        }
    }
}