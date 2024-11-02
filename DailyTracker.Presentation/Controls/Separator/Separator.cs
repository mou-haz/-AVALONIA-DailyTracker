using Avalonia.Layout;

namespace DailyTracker.Controls;

public sealed class Separator : TemplatedControl
{
    public Orientation Orientation
    {
        get => GetValue(OrientationProperty);
        set => SetValue(OrientationProperty, value);
    }

    public static readonly StyledProperty<Orientation> OrientationProperty =
        StackPanel.OrientationProperty.AddOwner<Separator>();
}