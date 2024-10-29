
using DailyTracker.Application.Settings.ViewModels.DatabaseRelatedSettingsViewModels;
using DailyTracker.Application.Settings.ViewModels.HomeViewModel;

namespace DailyTracker.Views;

public sealed partial class DatabaseSettingsPage : UserControl, IPageWithViewModel<DatabaseSettingsViewModel>
{
    public DatabaseSettingsPage()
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