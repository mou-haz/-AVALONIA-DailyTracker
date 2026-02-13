using FluentAvalonia.UI.Controls;

namespace DailyTracker;

public static class NVIExtensions
{
    static NVIExtensions()
    {
        PositionAfterTemplatingProperty.Changed.AddClassHandler<NavigationViewItem>(OnPositionAfterTemplatingChanged);
    }

    private static void OnPositionAfterTemplatingChanged(NavigationViewItem element, AvaloniaPropertyChangedEventArgs args)
    {
        if (args.NewValue is true)
        {
            element.TemplateApplied += OnTemplateApplied;
        }
        else
        {
            element.TemplateApplied -= OnTemplateApplied;
        }
    }

    private static void OnTemplateApplied(object? sender, TemplateAppliedEventArgs e)
    {
        if (sender is not NavigationViewItem item)
        {
            return;
        }
        
        var methodInfo = typeof(NavigationViewItem).GetMethod("OnNavigationViewItemBasePositionChanged", 
            BindingFlags.NonPublic | BindingFlags.Instance);
        methodInfo.Invoke(item, null);
    }

    public static readonly StyledProperty<bool> PositionAfterTemplatingProperty =
        AvaloniaProperty.RegisterAttached<NavigationViewItem, bool>(
            "PositionAfterTemplating",
            typeof(ControlExtensions));

    public static bool GetPositionAfterTemplating(NavigationViewItem item) =>
        item.GetValue(PositionAfterTemplatingProperty);

    public static void SetPositionAfterTemplating(NavigationViewItem item, bool value) =>
        item.SetValue(PositionAfterTemplatingProperty, value);
}