using Avalonia.Controls.Templates;
using Avalonia.Data;
using Avalonia.Markup.Xaml.Templates;

namespace DailyTracker;

public class PanelExtensions
{
    static PanelExtensions()
    {
        ItemsCountProperty.Changed.AddClassHandler<Panel>(HandlePanelRepeatedItems);
        ItemTemplateProperty.Changed.AddClassHandler<Panel>(HandlePanelRepeatedItems);
        CustomPanelChildrenProperty.Changed.AddClassHandler<Panel>(CustomPanelChildrenChanged);
    }

    #region ItemsCount

    public static readonly StyledProperty<int> ItemsCountProperty =
        AvaloniaProperty.RegisterAttached<PanelExtensions, Panel, int>(
            "ItemsCount",
            defaultBindingMode: BindingMode.OneWay);

    public static int GetItemsCount(Panel panel) => panel.GetValue(ItemsCountProperty);

    public static void SetItemsCount(Panel panel, int value) => panel.SetValue(ItemsCountProperty, value);

    #endregion

    #region ItemTemplate

    public static readonly StyledProperty<IDataTemplate> ItemTemplateProperty =
        AvaloniaProperty.RegisterAttached<PanelExtensions, Panel, IDataTemplate>(
            "ItemTemplate",
            defaultBindingMode: BindingMode.OneWay);

    public static IDataTemplate GetItemTemplate(Panel panel) => panel.GetValue(ItemTemplateProperty);
    public static void SetItemTemplate(Panel panel, DataTemplate value) => panel.SetValue(ItemTemplateProperty, value);

    #endregion

    private static void HandlePanelRepeatedItems(Panel panel, AvaloniaPropertyChangedEventArgs args)
    {
        var itemsCount = GetItemsCount(panel);
        if (itemsCount <= 0)
        {
            return;
        }

        var itemTemplate = GetItemTemplate(panel);
        if (itemTemplate is null)
        {
            return;
        }

        if (itemsCount < panel.Children.Count)
        {
            for (var childIndex = panel.Children.Count - 1; childIndex >= itemsCount; childIndex--)
            {
                panel.Children.RemoveAt(childIndex);
            }
        }
        else if (itemsCount > panel.Children.Count)
        {
            for (var childIndex = panel.Children.Count; childIndex < itemsCount; childIndex++)
            {
                var newChild = itemTemplate.Build(panel.DataContext);
                panel.Children.Add(newChild);
            }
        }
    }

    #region CustomPanelChildren

    public static readonly StyledProperty<IEnumerable<Control>> CustomPanelChildrenProperty =
        AvaloniaProperty.RegisterAttached<PanelExtensions, Panel, IEnumerable<Control>>(
            "CustomPanelChildren",
            defaultBindingMode: BindingMode.OneWay);

    public static IEnumerable<Control> GetCustomPanelChildren(Panel panel) =>
        panel.GetValue(CustomPanelChildrenProperty);

    public static void SetCustomPanelChildren(Panel panel, IEnumerable<Control> value) =>
        panel.SetValue(CustomPanelChildrenProperty, value);

    private static void CustomPanelChildrenChanged(Panel panel, AvaloniaPropertyChangedEventArgs arg)
    {
        if (arg.NewValue is not IEnumerable<Control> newCollection)
        {
            return;
        }
        
        foreach (var child in newCollection.Where(c => c.Parent is null))
        {
            panel.Children.Add(child);
        }
    }

    #endregion
}