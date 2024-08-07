using DailyTracker.Application.Process.ViewModel.ProcessDetailsViewModel;

namespace DailyTracker.Views;

public sealed partial class ProcessView : Page, IPageWithViewModel<ProcessDetailsViewModel>
{
    public ProcessView()
    {
        InitializeComponent();
    }

    #region ViewModel
    public ProcessDetailsViewModel ViewModel
    {
        get => (ProcessDetailsViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(nameof(ViewModel), typeof(ProcessDetailsViewModel), typeof(ProcessView), new PropertyMetadata(null));
    #endregion

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        this.RegisterElementForConnectedAnimation("animationListContentGrid", detailsSection);
    }

    public Task SetViewModelImpl(ProcessDetailsViewModel viewModel)
    {
        if (!DispatcherQueue.HasThreadAccess)
        {
            return DispatcherQueue.EnqueueAsync(() => SetViewModelImpl(viewModel), DispatcherQueuePriority.High);
        }

        ViewModel = viewModel;
        return Task.CompletedTask;
    }

    public ProcessDetailsViewModel PageViewModelImpl =>ViewModel;
}
