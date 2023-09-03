// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Controls.Primitives;

namespace DailyTracker.Controls;

[TemplatePart(Name = PART_ItemsRepeater, Type = typeof(ItemsRepeater))]
[TemplatePart(Name = PART_ExpanderHeader, Type = typeof(ToggleButton))]
public partial class SettingsExpander : ContentControl
{
    private const string PART_ItemsRepeater = "PART_ItemsRepeater";
    private const string PART_ExpanderHeader = "ExpanderHeader";
    private ItemsRepeater? _itemsRepeater;
    /// <summary>
    /// The SettingsExpander is a collapsable control to host multiple SettingsCards.
    /// </summary>
    public SettingsExpander()
    {
        Items = new List<object>();
    }

    /// <inheritdoc />
    protected override void OnApplyTemplate(TemplateAppliedEventArgs e)
    {
        base.OnApplyTemplate(e);
        RegisterAutomation();

        if (_itemsRepeater != null)
        {
            _itemsRepeater.ElementPrepared -= ItemsRepeater_ElementPrepared;
        }

        _itemsRepeater = e.NameScope.Find(PART_ItemsRepeater) as ItemsRepeater;

        if (_itemsRepeater != null)
        {
            _itemsRepeater.ElementPrepared += ItemsRepeater_ElementPrepared;

            // Update it's source based on our current items properties.
            OnItemsConnectedPropertyChanged();
        }
    }

    private void RegisterAutomation()
    {
        if (Header is string headerString && headerString != string.Empty)
        {
            if (!string.IsNullOrEmpty(headerString) && string.IsNullOrEmpty(AutomationProperties.GetName(this)))
            {
                AutomationProperties.SetName(this, headerString);
            }
        }
    }

    /// <summary>
    /// Creates AutomationPeer
    /// </summary>
    /// <returns>An automation peer for <see cref="SettingsExpander"/>.</returns>
    protected override AutomationPeer OnCreateAutomationPeer()
    {
        return new SettingsExpanderAutomationPeer(this);
    }

    private void OnIsExpandedChanged(bool oldValue, bool newValue)
    {
        var peer = ControlAutomationPeer.FromElement(this) as SettingsExpanderAutomationPeer;
        peer?.RaiseExpandedChangedEvent(newValue);

        if (newValue)
        {
            Expanded?.Invoke(this, EventArgs.Empty);
        }
        else
        {
            Collapsed?.Invoke(this, EventArgs.Empty);
        }
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        switch (change.Property)
        {
            case var _ when change.Property == ItemsSourceProperty || change.Property == ItemsProperty:
                OnItemsConnectedPropertyChanged();
                break;
            case var _ when change.Property == IsExpandedProperty:
                OnIsExpandedChanged((bool)change.OldValue, (bool)change.NewValue);
                break;
        }
    }
}
