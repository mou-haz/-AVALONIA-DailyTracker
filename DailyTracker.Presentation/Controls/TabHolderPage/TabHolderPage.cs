/*using Avalonia.Controls.Primitives;
using DailyTracker.Application.Common.CommonViewModels.TabHolderViewModel;

namespace DailyTracker.Controls;

public sealed class TabHolderPage : TemplatedControl, IPageWithViewModel<TabHolderBaseViewModel>
{
    public TabHolderBaseViewModel PageViewModelImpl => DataContext as TabHolderBaseViewModel;

    public Task SetViewModelImpl(TabHolderBaseViewModel viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModelImpl(viewModel), DispatcherPriority.Send);
        }

        DataContext = viewModel;

        return Task.CompletedTask;
    }
}*/