namespace DailyTracker.Controls;

public partial class LoadingControlBase : ContentControl
{
    /// <summary>
    /// Identifies the <see cref="IsLoading"/> dependency property.
    /// </summary>
    public static readonly StyledProperty<bool?> IsLoadingProperty =
        AvaloniaProperty.Register<LoadingControlBase, bool?>(nameof(IsLoading));

    /// <summary>
    /// Gets or sets a value indicating whether the control is in the loading state.
    /// </summary>
    /// <remarks>Set this to true to show the Loading control, false to hide the control.</remarks>
    public bool? IsLoading
    {
        get => GetValue(IsLoadingProperty);
        set => SetValue(IsLoadingProperty, value);
    }
}