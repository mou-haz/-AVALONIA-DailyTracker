using DailyTracker.Application.Settings.ViewModels.HomeViewModel;

namespace DailyTracker.Views;

public sealed partial class SettingsPage : UserControl, IPageWithViewModel<SettingsViewModel>
{
    public SettingsPage()
    {
        InitializeComponent();
    }

    public SettingsViewModel PageViewModelImpl => DataContext as SettingsViewModel;

    public Task SetViewModelImpl(SettingsViewModel viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModelImpl(viewModel), DispatcherPriority.Send);
        }

        viewModel.OnInitialiazeNavigation(rootFrame);
        DataContext = viewModel;

        return Task.CompletedTask;
    }
}
