namespace DailyTracker.Styles;

public sealed class ExpandCollapseTreeViewAccelerator : Behavior<TreeView>
{
    protected override void OnAttached()
    {
        base.OnAttached();
        AssociatedObject.KeyDown += OnKeyboardAccelerator;
    }

    protected override void OnDetaching()
    {
        base.OnDetaching();
        AssociatedObject.KeyDown -= OnKeyboardAccelerator;
    }

    private void OnKeyboardAccelerator(object? sender, KeyEventArgs args)
    {
        switch (args)
        {
            case { Key: Key.E, KeyModifiers: KeyModifiers.Control }:
                AssociatedObject.ExpandAll();
                args.Handled = true;
                break;
            case { Key: Key.C, KeyModifiers: KeyModifiers.Control }:
                AssociatedObject.CollapseAll();
                args.Handled = true;
                break;
        }
    }
}
