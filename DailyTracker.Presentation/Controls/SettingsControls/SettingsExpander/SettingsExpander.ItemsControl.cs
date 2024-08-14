// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using FluentAvalonia.Core;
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

    public static readonly StyledProperty<IList<object>> ItemsProperty = AvaloniaProperty.Register<SettingsExpander, IList<object>>(nameof(Items));

    public object ItemsSource
    {
        get => GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }

    public static readonly StyledProperty<object> ItemsSourceProperty = AvaloniaProperty.Register<SettingsExpander, object>(nameof(ItemsSource));

    public object ItemTemplate
    {
        get => GetValue(ItemTemplateProperty);
        set => SetValue(ItemTemplateProperty, value);
    }

    public static readonly StyledProperty<object> ItemTemplateProperty = AvaloniaProperty.Register<SettingsExpander, object>(nameof(ItemTemplate));

    public IThemeSelector ItemContainerStyleSelector
    {
        get => GetValue(ItemContainerStyleSelectorProperty);
        set => SetValue(ItemContainerStyleSelectorProperty, value);
    }

    public static readonly StyledProperty<IThemeSelector> ItemContainerStyleSelectorProperty = AvaloniaProperty.Register<SettingsExpander, IThemeSelector>(nameof(ItemContainerStyleSelector));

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
        if (ItemContainerStyleSelector != null &&
            args.Element is StyledElement element  &&
            _itemsRepeater.ItemsSource is IEnumerable source)
        {
            if (element.GetValue(ThemeProperty) == AvaloniaProperty.UnsetValue)
            {
                var _item = source.ElementAt(args.Index);
                element.Theme = ItemContainerStyleSelector.SelectControlTheme(_item, element);
            }
        }
    }
}
