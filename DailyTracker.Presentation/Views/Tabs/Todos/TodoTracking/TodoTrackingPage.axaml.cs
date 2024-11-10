using DailyTracker.Application.Todos.ViewModels.SchedulerViewModel;
using DailyTracker.Application.Todos.ViewModels.TrackingViewModel;

namespace DailyTracker.Views;

public sealed partial class TodoTrackingPage : UserControl, IPageWithViewModel<TrackingViewModel>
{
    public TodoTrackingPage()
    {
        InitializeComponent();
    }

    public TrackingViewModel PageViewModelImpl => DataContext as TrackingViewModel;

    public Task SetViewModelImpl(TrackingViewModel viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModelImpl(viewModel), DispatcherPriority.Send);
        }

        DataContext = viewModel;
        return Task.CompletedTask;
    }

    public static FuncValueConverter<bool, GridLength> AddingQuickToColumnWidth = new(addingQuick =>
        addingQuick ? GridLength.Star : new GridLength(0));
}