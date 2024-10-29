using DailyTracker.Application.Login;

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
            //await ViewModel.LoginCommand.ExecuteAsync(new DefaultLoginArgument("0000")).ConfigureAwait(false);
        };
#endif
    }

    public object PageViewModel => DataContext;
}