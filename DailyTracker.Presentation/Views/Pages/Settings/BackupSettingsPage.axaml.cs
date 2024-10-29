
using DailyTracker.Application.Settings.ViewModels.DatabaseRelatedSettingsViewModels;

namespace DailyTracker.Views;

public sealed partial class BackupSettingsPage : UserControl, IPageWithViewModel<BackupSettingsViewModel>
{
    public BackupSettingsPage()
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
