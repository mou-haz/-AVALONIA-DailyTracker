// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Avalonia;

namespace DailyTracker.Controls;
public partial class SettingsCard
{
    /// <summary>
    /// The backing <see cref="AvaloniaProperty"/> for the <see cref="Header"/> property.
    /// </summary>
    public static readonly StyledProperty<object> HeaderProperty = AvaloniaProperty.Register<SettingsCard, object>(
        nameof(Header),
        null);

    /// <summary>
    /// The backing <see cref="AvaloniaProperty"/> for the <see cref="Description"/> property.
    /// </summary>
    public static readonly StyledProperty<object> DescriptionProperty = AvaloniaProperty.Register<SettingsCard, object>(
        nameof(Description),
        null);

    /// <summary>
    /// The backing <see cref="AvaloniaProperty"/> for the <see cref="HeaderIcon"/> property.
    /// </summary>
    public static readonly StyledProperty<object> HeaderIconProperty = AvaloniaProperty.Register<SettingsCard, object>(
        nameof(HeaderIcon),
        null);

    /// <summary>
    /// The backing <see cref="AvaloniaProperty"/> for the <see cref="ActionIcon"/> property.
    /// </summary>
    public static readonly StyledProperty<object> ActionIconProperty = AvaloniaProperty.Register<SettingsCard, object>(
        nameof(ActionIcon),
        "\ue974");

    /// <summary>
    /// The backing <see cref="AvaloniaProperty"/> for the <see cref="ActionIconToolTip"/> property.
    /// </summary>
    public static readonly StyledProperty<string> ActionIconToolTipProperty = AvaloniaProperty.Register<SettingsCard, string>(
        nameof(ActionIconToolTip),
        "More");

    /// <summary>
    /// The backing <see cref="AvaloniaProperty"/> for the <see cref="IsClickEnabled"/> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsClickEnabledProperty = AvaloniaProperty.Register<SettingsCard, bool>(
        nameof(IsClickEnabled),
        false);

    /// <summary>
    /// The backing <see cref="AvaloniaProperty"/> for the <see cref="ContentAlignment"/> property.
    /// </summary>
    public static readonly StyledProperty<ContentAlignment> ContentAlignmentProperty = AvaloniaProperty.Register<SettingsCard, ContentAlignment>(
        nameof(ContentAlignment),
        ContentAlignment.Right);

    /// <summary>
    /// The backing <see cref="DependencyProperty"/> for the <see cref="IsActionIconVisible"/> property.
    /// </summary>
    public static readonly StyledProperty<bool> IsActionIconVisibleProperty = AvaloniaProperty.Register<SettingsCard, bool>(
        nameof(IsActionIconVisible));

    /// <summary>
    /// Gets or sets the Header.
    /// </summary>
    public object Header
    {
        get => GetValue(HeaderProperty);
        set => SetValue(HeaderProperty, value);
    }

    /// <summary>
    /// Gets or sets the description.
    /// </summary>
#pragma warning disable CS0109 // Member does not hide an inherited member; new keyword is not required
    public new object Description
#pragma warning restore CS0109 // Member does not hide an inherited member; new keyword is not required
    {
        get => GetValue(DescriptionProperty);
        set => SetValue(DescriptionProperty, value);
    }

    /// <summary>
    /// Gets or sets the icon on the left.
    /// </summary>
    public object HeaderIcon
    {
        get => GetValue(HeaderIconProperty);
        set => SetValue(HeaderIconProperty, value);
    }

    /// <summary>
    /// Gets or sets the icon that is shown when IsClickEnabled is set to true.
    /// </summary>
    public object ActionIcon
    {
        get => (object)GetValue(ActionIconProperty);
        set => SetValue(ActionIconProperty, value);
    }

    /// <summary>
    /// Gets or sets the tooltip of the ActionIcon.
    /// </summary>
    public string ActionIconToolTip
    {
        get => GetValue(ActionIconToolTipProperty);
        set => SetValue(ActionIconToolTipProperty, value);
    }

    /// <summary>
    /// Gets or sets if the card can be clicked.
    /// </summary>
    public bool IsClickEnabled
    {
        get => GetValue(IsClickEnabledProperty);
        set => SetValue(IsClickEnabledProperty, value);
    }

    /// <summary>
    /// Gets or sets the alignment of the Content
    /// </summary>
    public ContentAlignment ContentAlignment
    {
        get => GetValue(ContentAlignmentProperty);
        set => SetValue(ContentAlignmentProperty, value);
    }

    public bool IsActionIconVisible
    {
        get => (bool)GetValue(IsActionIconVisibleProperty);
        set => SetValue(IsActionIconVisibleProperty, value);
    }
}

public enum ContentAlignment
{
    /// <summary>
    /// The Content is aligned to the right. Default state.
    /// </summary>
    Right,
    /// <summary>
    /// The Content is left-aligned while the Header, HeaderIcon and Description are collapsed. This is commonly used for Content types such as CheckBoxes, RadioButtons and custom layouts.
    /// </summary>
    Left,
    /// <summary>
    /// The Content is vertically aligned.
    /// </summary>
    Vertical
}
