using DailyTracker.Application.Shortcut.ViewModels.HomeViewModel;

namespace DailyTracker.Views;

public sealed partial class ShortcutPage : UserControl, IPageWithViewModel<ShortcutViewModel>
{
    public ShortcutPage()
    {
        InitializeComponent();
    }

    public ShortcutViewModel PageViewModelImpl => DataContext as ShortcutViewModel;

    public Task SetViewModelImpl(ShortcutViewModel viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModelImpl(viewModel), DispatcherPriority.Send);
        }

        DataContext = viewModel;
        return Task.CompletedTask;
    }
}