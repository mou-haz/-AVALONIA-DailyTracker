namespace DailyTracker.Behaviours;

internal sealed class ControlIsEnabledChangedBehaviours : Behavior<Control>
{
    private bool _tempValue { get; set; } = true;

    protected async override void OnAttached()
    {
        base.OnAttached();

        AssociatedObject.PropertyChanged += OnPropertyChanged;

        if (AssociatedObject is Button _button)
        {
            _button.Loaded += CheckButtonCommandOnLoaded;
        }

        await UpdateEnableAnimation().ConfigureAwait(false);
    }

    private async void OnPropertyChanged(object sender, AvaloniaPropertyChangedEventArgs arg)
    {
        if (arg.Property.Name == nameof(Control.IsEnabled))
        {
            await UpdateEnableAnimation().ConfigureAwait(false);
        }
    }

    private void CheckButtonCommandOnLoaded(object sender, EventArgs e)
    {
        if (sender is Button _button && _button.Command is IRelayCommand _command)
        {
            _command.CanExecuteChanged += OnCanCommandExecuteChanged;
        }

        AssociatedObject.Loaded -= CheckButtonCommandOnLoaded;
    }

    private async void OnCanCommandExecuteChanged(object sender, EventArgs e)
    {
        await UpdateEnableAnimation().ConfigureAwait(false);
    }

    protected override void OnDetaching()
    {
        base.OnDetaching();

        AssociatedObject.PropertyChanged -= OnPropertyChanged;

        if (AssociatedObject is Button _button && _button.Command is IRelayCommand _command)
        {
            _command.CanExecuteChanged -= OnCanCommandExecuteChanged;
        }
    }

    private async Task UpdateEnableAnimation()
    {
        var _newValue = UseEnableAnimation;

        if (_newValue == _tempValue)
        {
            return;
        }

        if (_newValue)
        {
            await StartSaturationAnimation(0.1f, 1).ConfigureAwait(false);
        }
        else
        {
            await StartSaturationAnimation(1, 0.1f).ConfigureAwait(false);
        }

        _tempValue = _newValue;
    }

    private bool UseEnableAnimation => AssociatedObject.IsEnabled && (AssociatedObject is not Button _button || (_button.Command?.CanExecute(_button.CommandParameter) ?? true));

    private async Task StartSaturationAnimation(float from, float to)
    {
        //TODO: saturation animation
        AssociatedObject.Effect = new ImmutableBlurEffect(5);
        // var compositionVisual = ElementComposition.GetElementVisual(AssociatedObject);
        // var Compositor = compositionVisual.Compositor;
        // var _opacityAnimation = Compositor.CreateDoubleKeyFrameAnimation();
        // _opacityAnimation.InsertKeyFrame(0,from);
        // _opacityAnimation.InsertKeyFrame(1, to);
        // _opacityAnimation.Duration = TimeSpan.FromMilliseconds(200);
        //
        // compositionVisual.StartAnimation(nameof(Visual.Opacity), _opacityAnimation);
        //var sprite = await PipelineBuilder.FromBackdrop()
        //            .Saturation(from, out EffectAnimation<float> saturationAnimation)
        //            .AttachAsync(AssociatedObject, AssociatedObject).ConfigureAwait(false);

        //await saturationAnimation(sprite.Brush, to, TimeSpan.FromSeconds(0.25))
        //    .ConfigureAwait(false);
    }
}