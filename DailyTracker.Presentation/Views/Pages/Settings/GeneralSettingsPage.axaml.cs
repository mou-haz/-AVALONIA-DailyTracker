using DailyTracker.Application.Settings.ViewModels.GeneralSettings;

namespace DailyTracker.Views;

public sealed partial class GeneralSettingsPage : UserControl, IPageWithViewModel
{
    public GeneralSettingsPage()
    {
        InitializeComponent();
        DataContext = Ioc.Default.GetService<GeneralSettingsViewModel>();
    }

    public object PageViewModel => DataContext;
}
