using DailyTracker.Application.Process.ViewModel.ProcessListViewModel;

namespace DailyTracker.Views;

public sealed partial class ProcessDataGridListView : Page, IPageWithViewModel<ProcessDataGridListViewModel>
{
    public ProcessDataGridListView()
    {
        InitializeComponent();
    }

    #region ViewModel
    public ProcessDataGridListViewModel ViewModel
    {
        get => (ProcessDataGridListViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(nameof(ViewModel), typeof(ProcessDataGridListViewModel), typeof(ProcessDataGridListView), new PropertyMetadata(null));
    #endregion

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        this.RegisterElementForConnectedAnimation("animationKeyContentGrid", listSection);
    }

    public Task SetViewModelImpl(ProcessDataGridListViewModel viewModel)
    {
        if (!DispatcherQueue.HasThreadAccess)
        {
            return DispatcherQueue.EnqueueAsync(() => SetViewModelImpl(viewModel), DispatcherQueuePriority.High);
        }

        ViewModel = viewModel;
        return Task.CompletedTask;
    }

    public ProcessDataGridListViewModel PageViewModelImpl => ViewModel;
}
