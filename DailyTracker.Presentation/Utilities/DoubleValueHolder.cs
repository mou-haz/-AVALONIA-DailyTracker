namespace DailyTracker.Presentation.Utilities;

public class DoubleValueHolder : AvaloniaObject
{
    public static readonly AvaloniaProperty<double> XProperty = AvaloniaProperty.Register<DoubleValueHolder, double>(
        nameof(X));

    public double X
    {
        get => (double)GetValue(XProperty);
        set => SetValue(XProperty, value);
    }

    public static readonly AvaloniaProperty<double> YProperty = AvaloniaProperty.Register<DoubleValueHolder, double>(
        nameof(Y));

    public double Y
    {
        get => (double)GetValue(YProperty);
        set => SetValue(YProperty, value);
    }

    public static readonly AvaloniaProperty<double> ZProperty = AvaloniaProperty.Register<DoubleValueHolder, double>(
        nameof(Z));

    public double Z
    {
        get => (double)GetValue(ZProperty);
        set => SetValue(ZProperty, value);
    }
}