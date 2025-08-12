using DailyTracker.MVVM.Settings.ViewModels.General;
using DispatcherPriority = Avalonia.Threading.DispatcherPriority;

namespace DailyTracker.Views;

public sealed partial class GeneralSettingsPage : UserControl, IPageWithViewModel<GeneralSettingsViewModel>
{
    public GeneralSettingsPage()
    {
        InitializeComponent();
    }
    
    public GeneralSettingsViewModel PageViewModelImpl => DataContext as GeneralSettingsViewModel;
    public Task SetViewModelImpl(GeneralSettingsViewModel viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModelImpl(viewModel), DispatcherPriority.Send);
        }

        DataContext = viewModel;

        return Task.CompletedTask;
    }
}
