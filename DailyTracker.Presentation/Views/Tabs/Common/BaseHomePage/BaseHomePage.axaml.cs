using DailyTracker.MVVM.Base.ViewModels.Home;
using DispatcherPriority = Avalonia.Threading.DispatcherPriority;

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