using Avalonia.Media.Transformation;
using Visual = Avalonia.Visual;

namespace DailyTracker.Presentation.Utilities.Behaviours;

public sealed class UpdateTransformBehavior : Behavior<Visual>
{
    private IDisposable? listener1;
    private IDisposable? listener2;

    protected override void OnAttached()
    {
        base.OnAttached();
        listener1 = this.GetPropertyChangedObservable(TransformFormatProperty).Subscribe(OnPropertyChanged);
        listener2 = this.GetPropertyChangedObservable(ValueProperty).Subscribe(OnPropertyChanged);
    }

    protected override void OnDetaching()
    {
        listener1?.Dispose();
        listener2?.Dispose();

        base.OnDetaching();
    }

    #region TransformFormat
    public static readonly StyledProperty<string> TransformFormatProperty =
        AvaloniaProperty.Register<UpdateTransformBehavior, string>(
            nameof(TransformFormat));

    public string TransformFormat
    {
        get => GetValue(TransformFormatProperty);
        set => SetValue(TransformFormatProperty, value);
    }
    #endregion
    
    #region Value
    public static readonly StyledProperty<object?> ValueProperty =
        AvaloniaProperty.Register<UpdateTransformBehavior, object?>(
            nameof(Value));

    public object? Value
    {
        get => GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }
    #endregion

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        if (!IsEnabled || AssociatedObject is null)
        {
            return;
        }

        AssociatedObject.RenderTransform = TransformOperations.Parse(TransformFormat.Replace("#", Value?.ToString()));
        base.OnPropertyChanged(change);
    }
}