using DailyTracker.Application.Shortcut.ViewModels.ListViewModels;

namespace DailyTracker.Views;

public sealed partial class ShortcutDataGridListView : UserControl, IPageWithViewModel<ShortcutDataGridListViewModel>
{
    public ShortcutDataGridListView()
    {
        InitializeComponent();
    }

    public Task SetViewModelImpl(ShortcutDataGridListViewModel viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModelImpl(viewModel), DispatcherPriority.Send);
        }

        DataContext = viewModel;
        return Task.CompletedTask;
    }

    public ShortcutDataGridListViewModel PageViewModelImpl => DataContext as ShortcutDataGridListViewModel;
}
