namespace DailyTracker.Controls;

public class Loading : LoadingControlBase
{
    /// <summary>
    /// Defines the <see cref="TintColor"/> property.
    /// </summary>
    public static readonly StyledProperty<Color> TintColorProperty =
        AvaloniaProperty.Register<Loading, Color>(nameof(TintColor), Colors.Black);

    /// <summary>
    /// Defines the <see cref="TintOpacity"/> property.
    /// </summary>
    public static readonly StyledProperty<double> TintOpacityProperty =
        AvaloniaProperty.Register<Loading, double>(nameof(TintOpacity), 0.4);

    /// <summary>
    /// Defines the <see cref="BlurAmount"/> property.
    /// </summary>
    public static readonly StyledProperty<double> BlurAmountProperty =
        AvaloniaProperty.Register<Loading, double>(nameof(BlurAmount), 4);

    /// <summary>
    /// Gets or Sets the TintColor.
    /// </summary>
    public Color TintColor
    {
        get => GetValue(TintColorProperty);
        set => SetValue(TintColorProperty, value);
    }

    /// <summary>
    /// Gets or Sets the Tint Opacity.
    /// </summary>
    public double TintOpacity
    {
        get => GetValue(TintOpacityProperty);
        set => SetValue(TintOpacityProperty, value);
    }

    /// <summary>
    /// Gets or Sets the Tint Opacity.
    /// </summary>
    public double BlurAmount
    {
        get => GetValue(BlurAmountProperty);
        set => SetValue(BlurAmountProperty, value);
    }
}