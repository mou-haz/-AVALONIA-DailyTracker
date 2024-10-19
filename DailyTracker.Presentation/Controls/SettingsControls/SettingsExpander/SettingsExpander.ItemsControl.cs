using ItemsRepeater = Avalonia.Controls.ItemsRepeater;
using ItemsRepeaterElementPreparedEventArgs = Avalonia.Controls.ItemsRepeaterElementPreparedEventArgs;

namespace DailyTracker.Controls;

//// Implement properties for ItemsControl like behavior.
public partial class SettingsExpander
{
    public IList<object> Items
    {
        get => GetValue(ItemsProperty);
        set => SetValue(ItemsProperty, value);
    }

    public static readonly StyledProperty<IList<object>> ItemsProperty =
        AvaloniaProperty.Register<SettingsExpander, IList<object>>(nameof(Items));

    public object ItemsSource
    {
        get => GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }

    public static readonly StyledProperty<object> ItemsSourceProperty =
        AvaloniaProperty.Register<SettingsExpander, object>(nameof(ItemsSource));

    public object ItemTemplate
    {
        get => GetValue(ItemTemplateProperty);
        set => SetValue(ItemTemplateProperty, value);
    }

    public static readonly StyledProperty<object> ItemTemplateProperty =
        AvaloniaProperty.Register<SettingsExpander, object>(nameof(ItemTemplate));

    public IThemeSelector ItemContainerStyleSelector
    {
        get => GetValue(ItemContainerStyleSelectorProperty);
        set => SetValue(ItemContainerStyleSelectorProperty, value);
    }

    public static readonly StyledProperty<IThemeSelector> ItemContainerStyleSelectorProperty =
        AvaloniaProperty.Register<SettingsExpander, IThemeSelector>(nameof(ItemContainerStyleSelector));

    private void OnItemsConnectedPropertyChanged()
    {
        if (_itemsRepeater is null)
        {
            return;
        }

        var datasource = ItemsSource;
        datasource ??= Items;

        _itemsRepeater.ItemsSource = datasource as IEnumerable;
    }

    private void ItemsRepeater_ElementPrepared(object sender, ItemsRepeaterElementPreparedEventArgs args)
    {
        if (ItemContainerStyleSelector == null ||
            args.Element is not StyledElement element ||
            _itemsRepeater.ItemsSource is not IEnumerable source)
        {
            return;
        }

        if (element.GetValue(ThemeProperty) != AvaloniaProperty.UnsetValue)
        {
            return;
        }

        var _item = source.OfType<object>().ElementAt(args.Index);
        element.Theme = ItemContainerStyleSelector.SelectControlTheme(_item, element);
    }
}