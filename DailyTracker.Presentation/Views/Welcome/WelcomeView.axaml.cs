using DailyTracker.MVVM.Welcome;
using DispatcherPriority = Avalonia.Threading.DispatcherPriority;

namespace DailyTracker.Views;

public sealed partial class WelcomeView : UserControl, IPageWithViewModel<WelcomeViewModel>
{
    public WelcomeView()
    {
        InitializeComponent();
    }

    public WelcomeViewModel PageViewModelImpl => DataContext as WelcomeViewModel;

    public Task SetViewModelImpl(WelcomeViewModel viewModel)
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