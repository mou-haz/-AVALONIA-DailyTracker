using DailyTracker.Application.Todos.ViewModels.TodoListViewModel;

namespace DailyTracker.Views;

public sealed partial class TodoListView : Page, IPageWithViewModel<TodoGridListViewModel>
{
    public TodoListView()
    {
        InitializeComponent();
    }

    #region ViewModel
    public TodoGridListViewModel ViewModel
    {
        get => (TodoGridListViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(nameof(ViewModel), typeof(TodoGridListViewModel), typeof(TodoListView), new PropertyMetadata(null));
    #endregion

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        //this.RegisterElementForConnectedAnimation(GridListSection.ListItemKey, listSection);
    }

    public Task SetViewModelImpl(TodoGridListViewModel viewModel)
    {
        if (!DispatcherQueue.HasThreadAccess)
        {
            return DispatcherQueue.EnqueueAsync(() => SetViewModelImpl(viewModel), DispatcherQueuePriority.High);
        }

        ViewModel = viewModel;

        return Task.CompletedTask;
    }

    public TodoGridListViewModel PageViewModelImpl => ViewModel;
}
