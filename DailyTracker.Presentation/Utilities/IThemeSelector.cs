// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Avalonia.Styling;

namespace DailyTracker.Controls;

public interface IThemeSelector
{
    ControlTheme SelectControlTheme(object item, AvaloniaObject container);
}
