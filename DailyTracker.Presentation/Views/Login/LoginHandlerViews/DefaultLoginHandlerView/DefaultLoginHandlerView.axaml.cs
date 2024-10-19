using DailyTracker.Application.Login;
using DailyTracker.Base.Application.Services.LoginService.LoginArguments;

namespace DailyTracker.Views;

public sealed partial class DefaultLoginHandlerView : UserControl
{
    public DefaultLoginHandlerView()
    {
        InitializeComponent();
    }

    public Task TryLogin(CancellationToken cancellationToken = default)
    {
        var LoginCommand = (DataContext as LoginViewModel).LoginCommand;
        switch (LoginCommand)
        {
            case null:
                return Task.CompletedTask;
            case AsyncRelayCommand<ILoginArgument> asyncLoginCommand:
                return asyncLoginCommand.ExecuteAsync(new DefaultLoginArgument(passWord.Text));
            default:
                LoginCommand.Execute(new DefaultLoginArgument(passWord.Text));
                return Task.CompletedTask;
        }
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