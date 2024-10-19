using DailyTracker.Styles;

namespace DailyTracker;

public static class ShimmerExtensions
{
    #region IsActive

    public static readonly StyledProperty<bool> IsActiveProperty = AvaloniaProperty.RegisterAttached<Control, bool>(
        "IsActive",
        typeof(ShimmerExtensions));

    public static bool GetIsActive(Control element) => element.GetValue(IsActiveProperty);

    public static void SetIsActive(Control element, bool value)
    {
        element.SetValue(IsActiveProperty, value);
        OnIsActiveChanged(element, value);
    }

    private static void OnIsActiveChanged(Control element, bool _isActive)
    {
        var helper = GetShimmeringHelper(element);
        helper.IsActive = _isActive;
    }

    #endregion

    #region Color

    public static readonly StyledProperty<Color?> ColorProperty = AvaloniaProperty.RegisterAttached<Control, Color?>(
        "Color",
        typeof(ShimmerExtensions));

    public static Color? GetColor(Control element) => element.GetValue(ColorProperty);

    public static void SetColor(Control element, Color? value)
    {
        element.SetValue(ColorProperty, value);
        OnColorChanged(element, value);
    }

    private static void OnColorChanged(Control element, Color? value)
    {
        var helper = GetShimmeringHelper(element);
        helper.Color = value;
    }

    #endregion

    #region Duration

    public static readonly StyledProperty<TimeSpan> DurationProperty =
        AvaloniaProperty.RegisterAttached<Control, TimeSpan>(
            "Color",
            typeof(ShimmerExtensions),
            TimeSpan.FromSeconds(1));

    public static TimeSpan? GetDuration(Control element) => element.GetValue(DurationProperty);

    public static void SetDuration(Control element, TimeSpan value)
    {
        element.SetValue(DurationProperty, value);
        OnDurationChanged(element, value);
    }

    private static void OnDurationChanged(Control element, TimeSpan _newDuration)
    {
        var helper = GetShimmeringHelper(element);
        helper.Duration = _newDuration;
    }

    #endregion

    #region ShimmeringHelper

    public static readonly StyledProperty<ShimmeringHelper?> ShimmeringHelperProperty =
        AvaloniaProperty.RegisterAttached<Control, ShimmeringHelper?>(
            "ShimmeringHelper",
            typeof(ShimmerExtensions));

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