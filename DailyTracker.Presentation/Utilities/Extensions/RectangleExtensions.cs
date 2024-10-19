using Avalonia.Controls.Shapes;

namespace DailyTracker;

public static class RectangleExtensions
{
    public static readonly StyledProperty<double> CurrentProgressProperty =
        AvaloniaProperty.RegisterAttached<Rectangle, double>(
            "CurrentProgress",
            typeof(RectangleExtensions));

    public static double GetCurrentProgress(Rectangle shape) => shape.GetValue(CurrentProgressProperty);

    public static void SetCurrentProgress(Rectangle shape, double value)
    {
        shape.SetValue(CurrentProgressProperty, value);
        OnProgressUpdated(shape);
    }

    public static readonly StyledProperty<double> MaxProgressProperty =
        AvaloniaProperty.RegisterAttached<Rectangle, double>(
            "MaxProgress",
            typeof(RectangleExtensions));

    public static double GetMaxProgress(Rectangle shape) => shape.GetValue(MaxProgressProperty);

    public static void SetMaxProgress(Rectangle shape, double value)
    {
        shape.SetValue(MaxProgressProperty, value);
        OnProgressUpdated(shape);
    }

    private static void OnProgressUpdated(Rectangle rectangle)
    {
        var normalizedProgress = GetCurrentProgress(rectangle) / GetMaxProgress(rectangle);
        SetNormalizedProgress(rectangle, normalizedProgress);
    }

    public static readonly StyledProperty<double> NormalizedProgressProperty =
        AvaloniaProperty.RegisterAttached<Rectangle, double>(
            "NormalizedProgress",
            typeof(RectangleExtensions));

    public static double GetNormalizedProgress(Rectangle shape) => shape.GetValue(NormalizedProgressProperty);

    public static void SetNormalizedProgress(Rectangle shape, double value)
    {
        shape.SetValue(NormalizedProgressProperty, value);
        OnNormalizedProgressUpdated(shape, value);
    }

    private static void OnNormalizedProgressUpdated(Rectangle rectangle, double normalizedProgress)
    {
        if (normalizedProgress is double.NaN or double.PositiveInfinity)
        {
            return;
        }

        var w = rectangle.Bounds.Width;
        var h = rectangle.Bounds.Height;
        var t = rectangle.StrokeThickness;

        var perimeter = 2 * w + 2 * h - 4 * t;
        var dashesCount = perimeter / t;

        rectangle.StrokeDashArray = [normalizedProgress * dashesCount, (1 - normalizedProgress) * dashesCount];
    }
}