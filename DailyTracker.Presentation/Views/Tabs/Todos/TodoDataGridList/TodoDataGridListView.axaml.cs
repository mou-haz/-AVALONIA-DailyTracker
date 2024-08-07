using DailyTracker.Application.Todos.ViewModels.TodoListViewModel;

namespace DailyTracker.Views;

public sealed partial class TodoDataGridListView : Page, IPageWithViewModel<TodoDataGridListViewModel>
{
    public TodoDataGridListView()
    {
        InitializeComponent();
    }

    #region ViewModel
    public TodoDataGridListViewModel ViewModel
    {
        get => (TodoDataGridListViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(nameof(ViewModel), typeof(TodoDataGridListViewModel), typeof(TodoDataGridListView), new PropertyMetadata(null));
    #endregion

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        this.RegisterElementForConnectedAnimation("animationKeyContentGrid", listSection);
    }

    public Task SetViewModelImpl(TodoDataGridListViewModel viewModel)
    {
        if (!DispatcherQueue.HasThreadAccess)
        {
            return DispatcherQueue.EnqueueAsync(() => SetViewModelImpl(viewModel), DispatcherQueuePriority.High);
        }

        ViewModel = viewModel;
        return Task.CompletedTask;
    }

    public TodoDataGridListViewModel PageViewModelImpl => ViewModel;
}
