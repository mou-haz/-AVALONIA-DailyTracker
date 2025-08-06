
using DailyTracker.Application.Settings.ViewModels.DatabaseRelatedSettingsViewModels;

namespace DailyTracker.Views;

public sealed partial class OldBackupSettingsPage : UserControl, IPageWithViewModel<BackupSettingsViewModel>
{
    public OldBackupSettingsPage()
    {
        InitializeComponent();
    }

    public BackupSettingsViewModel PageViewModelImpl => DataContext as BackupSettingsViewModel;
    public Task SetViewModelImpl(BackupSettingsViewModel viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModelImpl(viewModel), DispatcherPriority.Send);
        }

        DataContext = viewModel;

        return Task.CompletedTask;
    }
}
