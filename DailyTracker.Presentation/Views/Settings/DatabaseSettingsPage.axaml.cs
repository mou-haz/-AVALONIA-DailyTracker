
using DailyTracker.Application.Settings.ViewModels.DatabaseRelatedSettingsViewModels;

namespace DailyTracker.Views;

public sealed partial class DatabaseSettingsPage : UserControl, IPageWithViewModel
{
    public DatabaseSettingsPage()
    {
        InitializeComponent();
        DataContext = Ioc.Default.GetService<DatabaseSettingsViewModel>();
    }

    public object PageViewModel => DataContext;
}
