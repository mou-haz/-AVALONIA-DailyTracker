using DailyTracker.Application.Settings.ViewModels.HomeViewModel;

namespace DailyTracker.Views;

public sealed partial class SettingsPage : UserControl,IPageWithViewModel
{
    public SettingsPage()
    {
        InitializeComponent();

        var ViewModel = Ioc.Default.GetService<SettingsViewModel>();
        ViewModel.OnInitialiazeNavigation(rootFrame);
        DataContext = ViewModel;
    }

    public object PageViewModel => DataContext;
}
