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

        AssociatedObject.Loaded -= CheckButtonCommandOnLoaded;
    }

    private async void OnCanCommandExecuteChanged(object sender, EventArgs e)
    {
        Button button = sender as Button;
        button.IsEnabled = button.Command.CanExecute(button.CommandParameter);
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