using DailyTracker.MVVM.Settings.ViewModels.Database;
using DispatcherPriority = Avalonia.Threading.DispatcherPriority;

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