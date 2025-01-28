using Avalonia.Data;
using Avalonia.Markup.Xaml.Templates;
using Avalonia.Media.Transformation;

namespace DailyTracker;

public static class TransformExtensions
{
    static TransformExtensions()
    {
        TransformFormatProperty.Changed.AddClassHandler<Visual>(HandleVisualRepeatedItems);
        ValueProperty.Changed.AddClassHandler<Visual>(HandleVisualRepeatedItems);
    }

    #region TransformFormat

    public static readonly StyledProperty<string> TransformFormatProperty =
        AvaloniaProperty.RegisterAttached<Visual, string>(
            "TransformFormat",
            typeof(TransformExtensions),
            defaultBindingMode: BindingMode.OneWay);

    public static string GetTransformFormat(Visual Visual) => Visual.GetValue(TransformFormatProperty);

    public static void SetTransformFormat(Visual Visual, string value) =>
        Visual.SetValue(TransformFormatProperty, value);

    #endregion

    #region Value

    public static readonly StyledProperty<object?> ValueProperty =
        AvaloniaProperty.RegisterAttached<Visual, object?>(
            "Value",
            typeof(TransformExtensions),
            defaultBindingMode: BindingMode.OneWay);

    public static object? GetValue(Visual Visual) => Visual.GetValue(ValueProperty);
    public static void SetValue(Visual Visual, DataTemplate value) => Visual.SetValue(ValueProperty, value);

    #endregion

    private static void HandleVisualRepeatedItems(Visual Visual, AvaloniaPropertyChangedEventArgs args)
    {
        var value = GetValue(Visual);

        if (value is null)
        {
            return;
        }
        
        var transformFormat = GetTransformFormat(Visual);

        if (string.IsNullOrWhiteSpace(transformFormat))
        {
            return;
        }
        
        Visual.RenderTransform = TransformOperations.Parse(transformFormat.Replace("#", value?.ToString()));
    }
}