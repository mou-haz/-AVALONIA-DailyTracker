using DailyTracker.Base.Application.Services.Dialog;
using DailyTracker.Base.Application.Services.Dialog.DialogMessages;
using DailyTracker.MVVM.Welcome;
using DispatcherPriority = Avalonia.Threading.DispatcherPriority;

namespace DailyTracker.Views;

public sealed partial class MinimalWelcome : UserControl, IPageWithViewModel<MinimalSettingsViewModel>
{
    public MinimalWelcome()
    {
        InitializeComponent();
    }

    public MinimalSettingsViewModel PageViewModelImpl => DataContext as MinimalSettingsViewModel;

    public Task SetViewModelImpl(MinimalSettingsViewModel viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModelImpl(viewModel), DispatcherPriority.Send);
        }

        DataContext = viewModel;
        return Task.CompletedTask;
    }
}