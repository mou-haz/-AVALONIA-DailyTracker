using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Media;

namespace SimpleShimmer;

public class ShimmerExtensionsNew
{
    static ShimmerExtensionsNew()
    {
        IsActiveProperty.Changed.AddClassHandler<Control>(OnIsActiveChanged);
        ColorProperty.Changed.AddClassHandler<Control>(OnColorChanged);
        DurationProperty.Changed.AddClassHandler<Control>(OnDurationChanged);
    }

    #region IsActive

    public static readonly StyledProperty<bool> IsActiveProperty =
        AvaloniaProperty.RegisterAttached<ShimmerExtensionsNew, Control, bool>(
            "IsActive",
            defaultBindingMode: BindingMode.OneWay);

    public static bool GetIsActive(Control element) => element.GetValue(IsActiveProperty);

    public static void SetIsActive(Control element, bool value) => element.SetValue(IsActiveProperty, value);

    private static void OnIsActiveChanged(Control element, AvaloniaPropertyChangedEventArgs args)
    {
        if (args.NewValue is not bool _isActive)
        {
            return;
        }

        var helper = GetShimmeringHelper(element);
        helper.IsActive = _isActive;
    }

    #endregion

    #region Color

    public static readonly StyledProperty<Color?> ColorProperty =
        AvaloniaProperty.RegisterAttached<ShimmerExtensionsNew, Control, Color?>(
            "Color",
            defaultBindingMode: BindingMode.OneWay);

    public static Color? GetColor(Control element) => element.GetValue(ColorProperty);

    public static void SetColor(Control element, Color? value) => element.SetValue(ColorProperty, value);

    private static void OnColorChanged(Control element, AvaloniaPropertyChangedEventArgs args)
    {
        var helper = GetShimmeringHelper(element);
        helper.Color = args.NewValue as Color?;
    }

    #endregion

    #region Duration

    public static readonly StyledProperty<TimeSpan> DurationProperty =
        AvaloniaProperty.RegisterAttached<ShimmerExtensionsNew, Control, TimeSpan>(
            "Duration",
            TimeSpan.FromSeconds(1),
            defaultBindingMode: BindingMode.OneWay);

    public static TimeSpan? GetDuration(Control element) => element.GetValue(DurationProperty);

    public static void SetDuration(Control element, TimeSpan value) => element.SetValue(DurationProperty, value);

    private static void OnDurationChanged(Control element, AvaloniaPropertyChangedEventArgs args)
    {
        if (args.NewValue is not TimeSpan _newDuration)
        {
            return;
        }

        var helper = GetShimmeringHelper(element);
        helper.Duration = _newDuration;
    }

    #endregion

    #region ShimmeringHelper

    private static readonly StyledProperty<ShimmeringHelper?> ShimmeringHelperProperty =
        AvaloniaProperty.RegisterAttached<ShimmerExtensionsNew, Control, ShimmeringHelper?>(
            "ShimmeringHelper");

    private static ShimmeringHelper GetShimmeringHelper(Control element)
    {
        var _currentValue = element.GetValue(ShimmeringHelperProperty);

        if (_currentValue is not null)
        {
            return _currentValue;
        }

        _currentValue = new ShimmeringHelper(element);
        SetShimmeringHelper(element, _currentValue);

        return _currentValue;
    }

    private static void SetShimmeringHelper(Control element, ShimmeringHelper value)
    {
        element.SetValue(ShimmeringHelperProperty, value);
    }

    #endregion
}