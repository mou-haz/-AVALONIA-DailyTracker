namespace DailyTracker.Presentation.Utilities;

public class BoolValueHolder : AvaloniaObject
{
    public static readonly AvaloniaProperty<bool> ValueProperty = AvaloniaProperty.Register<BoolValueHolder, bool>(
        nameof(Value));

    public bool Value
    {
        get => (bool)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }
}