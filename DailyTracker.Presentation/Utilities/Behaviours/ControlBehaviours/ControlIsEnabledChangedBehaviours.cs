namespace DailyTracker.Behaviours;

internal sealed class ControlIsEnabledChangedBehaviours : Behavior<Button>
{
    protected override void OnAttached()
    {
        base.OnAttached();
        AssociatedObject.Loaded += CheckButtonCommandOnLoaded;
    }

    private void CheckButtonCommandOnLoaded(object sender, EventArgs e)
    {
        if (sender is Button { Command: IRelayCommand _command })
        {
            _command.CanExecuteChanged += OnCanCommandExecuteChanged;
        }

        if (AssociatedObject is not null)
        {
            AssociatedObject.Loaded -= CheckButtonCommandOnLoaded;
        }
    }

    private async void OnCanCommandExecuteChanged(object sender, EventArgs e)
    {
        if (AssociatedObject is null)
        {
            return;
        }
        
        AssociatedObject.IsEnabled = AssociatedObject.Command.CanExecute(AssociatedObject.CommandParameter);
    }

    protected override void OnDetaching()
    {
        base.OnDetaching();
        if (AssociatedObject is { Command: IRelayCommand _command })
        {
            _command.CanExecuteChanged -= OnCanCommandExecuteChanged;
        }
    }
}