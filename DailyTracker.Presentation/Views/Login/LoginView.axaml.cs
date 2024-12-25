using DailyTracker.Application.Login;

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
}