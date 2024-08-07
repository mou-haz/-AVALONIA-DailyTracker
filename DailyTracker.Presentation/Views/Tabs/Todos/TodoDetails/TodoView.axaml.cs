using DailyTracker.Application.Todos.ViewModels.TodoDetailsViewModel;

namespace DailyTracker.Views;

public sealed partial class TodoView : Page, IPageWithViewModel<TodoDetailsViewModel>
{
    public TodoView()
    {
        InitializeComponent();
    }

    #region ViewModel
    public TodoDetailsViewModel ViewModel
    {
        get => (TodoDetailsViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(nameof(ViewModel), typeof(TodoDetailsViewModel), typeof(TodoView), new PropertyMetadata(null));
    #endregion

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        this.RegisterElementForConnectedAnimation("animationListContentGrid", detailsSection);
    }

    public TodoDetailsViewModel PageViewModelImpl => ViewModel;

    public Task SetViewModelImpl(TodoDetailsViewModel viewModel)
    {
        if (!DispatcherQueue.HasThreadAccess)
        {
            return DispatcherQueue.EnqueueAsync(() => SetViewModelImpl(viewModel), DispatcherQueuePriority.High);
        }

        ViewModel = viewModel;
        return Task.CompletedTask;
    }
}
