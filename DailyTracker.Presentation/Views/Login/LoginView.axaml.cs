using DailyTracker.Base.Application.Services.Login.LoginArguments;
using DailyTracker.MVVM.Login;
using DispatcherPriority = Avalonia.Threading.DispatcherPriority;

namespace DailyTracker.Views;

public sealed partial class LoginView : UserControl, IPageWithViewModel<LoginViewModel>
{
    public LoginView()
    {
        InitializeComponent();
    }

    public LoginViewModel PageViewModelImpl => DataContext as LoginViewModel;

    public Task SetViewModelImpl(LoginViewModel viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModelImpl(viewModel), DispatcherPriority.Send);
        }

        DataContext = viewModel;
        return Task.CompletedTask;
    }

    public Task TryLogin(CancellationToken cancellationToken = default)
    {
        var LoginCommand = (DataContext as LoginViewModel).LoginCommand;
        if (LoginCommand is AsyncRelayCommand<ILoginArgument> asyncLoginCommand)
        {
            return asyncLoginCommand.ExecuteAsync(new DefaultLoginArgument(passWord.Text));
        }

        return Task.Run(() => LoginCommand.Execute(new DefaultLoginArgument(passWord.Text)), cancellationToken);
    }

    private async void OnKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter)
        {
            return;
        }

        await TryLogin().ConfigureAwait(false);
    }

    public static FuncValueConverter<LoginStates, bool> IsFailedLoginStateConverter = new(
        state => state is LoginStates.Failed);
}