using DailyTracker.Application.Settings.ViewModels.LoginSettings;

namespace DailyTracker.Views;

public sealed partial class LoginSettingsPage : UserControl,IPageWithViewModel
{
    public LoginSettingsPage()
    {
        InitializeComponent();
        DataContext = Ioc.Default.GetService<LoginSettingsViewModel>();
    }

    public object PageViewModel => DataContext;
}
