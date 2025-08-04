// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Avalonia.Styling;
using LiveChartsCore.Themes;

namespace DailyTracker.Controls;

/// <summary>
/// <see cref="ThemeSelector"/> used by <see cref="SettingsExpander"/> to choose the proper <see cref="SettingsCard"/> container Theme (clickable or not).
/// </summary>
public sealed class SettingsExpanderItemThemeSelector : IThemeSelector
{
    /// <summary>
    /// Gets or sets the default <see cref="Theme"/>.
    /// </summary>
    public ControlTheme DefaultTheme
    {
        get; set;
    }

    /// <summary>
    /// Gets or sets the <see cref="Theme"/> when clickable.
    /// </summary>
    public ControlTheme ClickableTheme
    {
        get; set;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="SettingsExpanderItemThemeSelector"/> class.
    /// </summary>
#pragma warning disable CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
    public SettingsExpanderItemThemeSelector()
#pragma warning restore CS8618 // Non-nullable field must contain a non-null value when exiting constructor. Consider declaring as nullable.
    {
    }

    /// <inheritdoc/>
    public ControlTheme SelectControlTheme(object item, AvaloniaObject container)
    {
        if (container is SettingsCard card && card.IsClickEnabled)
        {
            return ClickableTheme;
        }
        else
        {
            return DefaultTheme;
        }
    }
}