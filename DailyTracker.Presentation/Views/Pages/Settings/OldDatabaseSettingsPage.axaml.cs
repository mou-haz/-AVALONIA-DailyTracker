
using DailyTracker.Application.Settings.ViewModels.DatabaseRelatedSettingsViewModels;

namespace DailyTracker.Views;

public sealed partial class OldDatabaseSettingsPage : UserControl, IPageWithViewModel<DatabaseSettingsViewModel>
{
    public OldDatabaseSettingsPage()
    {
        InitializeComponent();
    }

    public DatabaseSettingsViewModel PageViewModelImpl => DataContext as DatabaseSettingsViewModel;

    public Task SetViewModelImpl(DatabaseSettingsViewModel viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModelImpl(viewModel), DispatcherPriority.Send);
        }

        DataContext = viewModel;

        return Task.CompletedTask;
    }
}