using Avalonia.Interactivity;

namespace DailyTracker.Styles;
public sealed class ComboboxAffirmSelection : Behavior<ComboBox>
{
    private object _tempSelectedItem = null;

    protected override void OnAttached()
    {
        base.OnAttached();

        AssociatedObject.Loaded += OnLoaded;
        AssociatedObject.Unloaded += OnUnloaded;
    }

    private void OnUnloaded(object sender, RoutedEventArgs e)
    {
        _tempSelectedItem = AssociatedObject.SelectedItem;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        if (NeedsValueAffirmation())
        {
            AssociatedObject.SelectedValue = AssociatedObject.SelectedValue;
        }

        AssociatedObject.SelectedItem = AssociatedObject.SelectedItem;

        if (DoesnotNeedTempItem())
        {
            return;
        }

        AssociatedObject.SelectedItem = _tempSelectedItem;
        _tempSelectedItem = null;
    }

    private bool NeedsValueAffirmation() => AssociatedObject.SelectedItem is null && AssociatedObject.SelectedValue is not null;

    private bool DoesnotNeedTempItem()
    {
        return _tempSelectedItem is null
            || !AssociatedObject.Items.Contains(_tempSelectedItem)
            || (AssociatedObject.SelectedItem is not null && AssociatedObject.SelectedItem != default);
    }

    protected override void OnDetaching()
    {
        base.OnDetaching();

        AssociatedObject.Loaded -= OnLoaded;
        AssociatedObject.Unloaded -= OnUnloaded;
    }
}
