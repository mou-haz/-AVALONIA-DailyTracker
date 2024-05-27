using Avalonia.Input;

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
        if (args.Key == Key.E && args.KeyModifiers == KeyModifiers.Control)
        {
            AssociatedObject.ExpandAll();
            args.Handled = true;
        }
        else if (args.Key == Key.C && args.KeyModifiers == KeyModifiers.Control)
        {
            AssociatedObject.CollapseAll();
            args.Handled = true;
        }
    }
}
