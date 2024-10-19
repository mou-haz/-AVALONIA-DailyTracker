using DailyTracker.Application.Shortcut.ViewModels.DetailsViewModel;

namespace DailyTracker.Views;

public sealed partial class ShortcutView : UserControl, IPageWithViewModel<ShortcutDetailsViewModel>
{
    public ShortcutView()
    {
        InitializeComponent();
    }

    public ShortcutDetailsViewModel PageViewModelImpl => DataContext as ShortcutDetailsViewModel;

    public Task SetViewModelImpl(ShortcutDetailsViewModel viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModelImpl(viewModel), DispatcherPriority.Send);
        }

        DataContext = viewModel;
        return Task.CompletedTask;
    }
}