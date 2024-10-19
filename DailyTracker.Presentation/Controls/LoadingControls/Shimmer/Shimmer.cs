using Avalonia.Controls.Templates;
using Avalonia.Layout;

namespace DailyTracker.Controls;

public sealed class Shimmer : LoadingControlBase
{
    #region Orientation
    public Orientation Orientation
    {
        get => GetValue(OrientationProperty);
        set => SetValue(OrientationProperty, value);
    }

    public static readonly StyledProperty<Orientation> OrientationProperty = AvaloniaProperty.Register<Shimmer, Orientation>(
        nameof(Orientation),
        Orientation.Vertical);
    #endregion

    #region Color
    public Color? Color
    {
        get => GetValue(ColorProperty);
        set => SetValue(ColorProperty, value);
    }

    public static readonly StyledProperty<Color?> ColorProperty = AvaloniaProperty.Register<Shimmer, Color?>(
        nameof(Color),
        Colors.Gray);
    #endregion

    #region Duration
    public TimeSpan Duration
    {
        get => GetValue(DurationProperty);
        set => SetValue(DurationProperty, value);
    }

    public static readonly StyledProperty<TimeSpan> DurationProperty = AvaloniaProperty.Register<Shimmer, TimeSpan>(
        nameof(Duration),
        TimeSpan.FromSeconds(1));
    #endregion

    #region Count
    public int Count
    {
        get => GetValue(CountProperty);
        set => SetValue(CountProperty, value);
    }

    public static readonly StyledProperty<int> CountProperty = AvaloniaProperty.Register<Shimmer, int>(
        nameof(Count),
        1);
    #endregion

    #region ItemTemplate
    public IDataTemplate ItemTemplate
    {
        get => GetValue(ItemTemplateProperty);
        set => SetValue(ItemTemplateProperty, value);
    }

    public static readonly StyledProperty<IDataTemplate> ItemTemplateProperty = AvaloniaProperty.Register<Shimmer, IDataTemplate>(
        nameof(ItemTemplate));
    #endregion
}