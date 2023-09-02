using DailyTracker.Application.ApplicationOperations;
using DailyTracker.Application.Services;

namespace DailyTracker.Application.ViewModels;
public sealed partial class LoginViewModel : ViewModelBase, INavigatedTo
{
    public LoginViewModel(
        ICommonServices commonServices, INavigationService navigationService, ILoginService loginService)
        : base(commonServices)
    {
        _loginService = loginService;
        _navigationService = navigationService;
    }

    private readonly ILoginService _loginService;
    private readonly INavigationService _navigationService;

    private ShellArgs NavigationArgs { get; set; }

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(LoginWithPasswordCommand))]
    private string _password;

    [ObservableProperty]
    private LoginStates loginState = LoginStates.Idle;

    private async Task UpdateLoginstate(LoginStates _newState)
    {
        await DispatcherService.InvokeAsync(() => LoginState = _newState).ConfigureAwait(false);
    }

    [RelayCommand(IncludeCancelCommand = true, CanExecute = nameof(CanLogInWithPassword))]
    private async Task LoginWithPassword(CancellationToken cancellationToken = default)
    {
        await DecorateTask(
            HandleLoginCascade(
                _loginService.SignInWithPasswordAsync(Password, cancellationToken),
                cancellationToken),
            Resources.LoggingIn,
            LoginWithPasswordCancelCommand).ConfigureAwait(false);
    }

    private bool CanLogInWithPassword()
    {
        return !string.IsNullOrWhiteSpace(Password);
    }

    [RelayCommand(CanExecute = nameof(CanLoginWithWindowsHello),IncludeCancelCommand =true)]
    public async Task LoginWithWindowHello(CancellationToken cancellationToken = default)
    {
        await DecorateTask(
            HandleLoginCascade(
                _loginService.SignInWithWindowsHelloAsync(),
                cancellationToken),
            Resources.LoggingIn,
            LoginWithWindowHelloCancelCommand).ConfigureAwait(false);
    }

    private bool CanLoginWithWindowsHello()
    {
        return _mediator.Send(new GetSettingsQuery<bool>(nameof(ILocalSettingsService.UseWindowsHelloForLogin), false)).Result
            /*&& _loginService.IsWindowsHelloEnabled()*/;
    }

    private async Task HandleLoginCascade(Task<Result<bool>> LoginTask, CancellationToken cancellationToken)
    {
        await UpdateLoginstate(LoginStates.Authenticating).ConfigureAwait(false);

        var result = await LoginTask.ConfigureAwait(false);

        if (result.Value)
        {
            await ExecuteSuccesfulLogin().ConfigureAwait(false);
        }
        else
        {
            await ExecuteFailedLogin().ConfigureAwait(false);
        }
    }

    private async Task ExecuteSuccesfulLogin()
    {
        await UpdateLoginstate(LoginStates.Success).ConfigureAwait(false);
        Messenger.Send(new AppInitializedMessage(true));
        await EnterApplication().ConfigureAwait(false);
    }

    private async Task ExecuteFailedLogin()
    {
        await UpdateLoginstate(LoginStates.Failed).ConfigureAwait(false);
    }

    private async Task EnterApplication()
    {
        await DispatcherService.InvokeAsync(() => _navigationService.Navigate<MainShellViewModel>(NavigationArgs)).ConfigureAwait(false);
    }

    public Task OnNavigatedTo(object parameter)
    {
        NavigationArgs = parameter as ShellArgs;
        return Task.CompletedTask;
    }
}
