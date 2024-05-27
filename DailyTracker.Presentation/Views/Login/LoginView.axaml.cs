using DailyTracker.Application.Login;
using DailyTracker.Base.Application.Services.LoginService.LoginArguments;

namespace DailyTracker.Views;

public sealed partial class LoginView : UserControl, IPageWithViewModel
{
    public LoginView()
    {
        InitializeComponent();
        DataContext = Ioc.Default.GetRequiredService<LoginViewModel>();
#if DEBUG
        Loaded += async (sender, arg) =>
        {
            //await ViewModel.LoginWithWindowHelloCommand.TryExecuteAsync(null).ConfigureAwait(false);
            await ViewModel.LoginCommand.ExecuteAsync(new DefaultLoginArgument("")).ConfigureAwait(false);

        };
#endif
    }
    
    private LoginViewModel ViewModel => DataContext as LoginViewModel;

    protected async override void OnKeyDown(KeyEventArgs e)
    {
        if (e.Key == Key.Enter)
        {
            await ViewModel.LoginCommand.ExecuteAsync(new DefaultLoginArgument(passwordView.Password)).ConfigureAwait(false);
        }
        else
        {
            // warning releasing this can result in problem from threads switching in login method
            base.OnKeyDown(e);
        }
    }

    public object PageViewModel => DataContext;
}
