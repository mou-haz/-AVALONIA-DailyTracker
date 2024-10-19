namespace DailyTracker.Controls;

public partial class BaseShimmerInfo : AvaloniaObject
{
    public static readonly StyledProperty<Color> ColorProperty = AvaloniaProperty.Register<BaseShimmerInfo, Color>(
        nameof(Color));

    public Color Color
    {
        get => GetValue(ColorProperty);
        set => SetValue(ColorProperty, value);
    }

    public static readonly StyledProperty<TimeSpan> DurationProperty =
        AvaloniaProperty.Register<BaseShimmerInfo, TimeSpan>(
            nameof(Duration));

    public TimeSpan Duration
    {
        get => GetValue(DurationProperty);
        set => SetValue(DurationProperty, value);
    }

    public static readonly StyledProperty<bool> IsActiveProperty = AvaloniaProperty.Register<BaseShimmerInfo, bool>(
        nameof(IsActive));

    public bool IsActive
    {
        get => GetValue(IsActiveProperty);
        set => SetValue(IsActiveProperty, value);
    }
}