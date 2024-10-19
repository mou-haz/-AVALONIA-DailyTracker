
using DailyTracker.Application.Settings.ViewModels.DatabaseRelatedSettingsViewModels;

namespace DailyTracker.Views;

public sealed partial class BackupSettingsPage : UserControl, IPageWithViewModel
{
    public BackupSettingsPage()
    {
        InitializeComponent();
        DataContext = Ioc.Default.GetService<BackupSettingsViewModel>();
    }

    public object PageViewModel => DataContext;
}
