using DailyTracker.Application.Login;

namespace DailyTracker.Views;

public sealed partial class NamePasswordControl : UserControl
{
    public NamePasswordControl()
    {
        InitializeComponent();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if (change.Property.Name == nameof(LoginState))
        {
            HandleLoginStateChanged((LoginStates)change.NewValue);
        }
    }

    #region LoginState
    public LoginStates LoginState
    {
        get => GetValue(LoginStateProperty);
        set => SetValue(LoginStateProperty, value);
    }

    public static readonly StyledProperty<LoginStates> LoginStateProperty = AvaloniaProperty.Register<NamePasswordControl,LoginStates>(nameof(LoginState),LoginStates.Idle);

    #endregion

    private void HandleLoginStateChanged(LoginStates loginState)
    {
        switch (loginState)
        {
            case LoginStates.Failed:
                ShowFailedPassword();
                break;
            case LoginStates.Idle:
            case LoginStates.Authenticating:
            case LoginStates.Success:
            default:
                HideFailedPassword();
                break;
        }
    }

    public string Password => passWord?.Text;

    #region LoginWithPasswordCommand
    public ICommand LoginWithPasswordCommand
    {
        get => GetValue(LoginWithPasswordCommandProperty);
        set => SetValue(LoginWithPasswordCommandProperty, value);
    }

    public static readonly StyledProperty<ICommand> LoginWithPasswordCommandProperty = AvaloniaProperty.Register<NamePasswordControl,ICommand>(nameof(LoginWithPasswordCommand));
    #endregion

    public void Focus()
    {
        passWord.Focus(NavigationMethod.Unspecified);
    }

    public void ShowFailedPassword()
    {
        failedPassword.IsVisible = true;
    }

    public void HideFailedPassword()
    {
        failedPassword.IsVisible = false;
    }
}
