using DailyTracker.Application.Common.CommonViewModels.GenericModelHomeViewModels;

namespace DailyTracker.Views;

public partial class BaseHomePage : UserControl
{
    public BaseHomePage()
    {
        InitializeComponent();
    }
}

public partial class BaseHomePage<T> : BaseHomePage, IPageWithViewModel<T> where T : GenericModelHomeViewModel
{
    public T PageViewModelImpl => DataContext as T;

    public Task SetViewModelImpl(T viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModelImpl(viewModel), DispatcherPriority.Send);
        }

        DataContext = viewModel;
        return Task.CompletedTask;
    }
}