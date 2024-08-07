using DailyTracker.Application.Todos.ViewModels.TodoSchedulerViewModel;

namespace DailyTracker.Views;

public sealed partial class TodoTimelineSchedulerPage : Page, IPageWithViewModel<TodoSchedulerViewModel>
{
    public TodoTimelineSchedulerPage()
    {
        InitializeComponent();
    }

    #region ViewModel
    public TodoSchedulerViewModel ViewModel
    {
        get => (TodoSchedulerViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(nameof(ViewModel), typeof(TodoSchedulerViewModel), typeof(TodoTimelineSchedulerPage), new PropertyMetadata(null));
    #endregion

    public Task SetViewModelImpl(TodoSchedulerViewModel viewModel)
    {
        if (!DispatcherQueue.HasThreadAccess)
        {
            return DispatcherQueue.EnqueueAsync(() => SetViewModelImpl(viewModel), DispatcherQueuePriority.High);
        }

        ViewModel = viewModel;

        return Task.CompletedTask;
    }

    public TodoSchedulerViewModel PageViewModelImpl => ViewModel;
}