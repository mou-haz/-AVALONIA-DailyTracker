using Avalonia.Animation;

namespace DailyTracker;

public class StartAnimationAction : Avalonia.Xaml.Interactivity.Action
{
    public static readonly StyledProperty<Animation?> AnimationProperty =
        AvaloniaProperty.Register<StartAnimationAction, Animation?>(nameof(Animation));

    public Animation? Animation
    {
        get => GetValue(AnimationProperty);
        set => SetValue(AnimationProperty, value);
    }
    
    public static readonly StyledProperty<Animatable?> AnimatableProperty =
        AvaloniaProperty.Register<StartAnimationAction, Animatable?>(nameof(Animatable));

    public Animatable? Animatable
    {
        get => GetValue(AnimatableProperty);
        set => SetValue(AnimatableProperty, value);
    }

    public override object Execute(object? sender, object? parameter)
    {
        if (!IsEnabled)
        {
            return false;
        }

        if (Animation is null || Animatable is null)
        {
            return false;
        }
        
        Animation?.RunAsync(Animatable);
        return true;
    }
}
