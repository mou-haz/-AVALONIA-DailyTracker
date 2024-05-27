using DailyTracker.Application.Settings.ViewModels;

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
