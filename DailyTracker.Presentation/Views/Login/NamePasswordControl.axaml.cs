using DailyTracker.Application.Login;

namespace DailyTracker.Views;

public sealed partial class NamePasswordControl : UserControl
{
    public NamePasswordControl()
    {
        InitializeComponent();
    }

    #region LoginState
    public LoginStates LoginState
    {
        get => GetValue(LoginStateProperty);
        set => SetValue(LoginStateProperty, value);
    }

    public static readonly StyledProperty<LoginStates> LoginStateProperty = AvaloniaProperty.Register<NamePasswordControl,LoginStates>(nameof(LoginState),LoginStates.Idle);

    #endregion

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

    public static FuncValueConverter<LoginStates, bool> IsFailedLoginStateConverter = new(
        state => state is LoginStates.Failed);

}
