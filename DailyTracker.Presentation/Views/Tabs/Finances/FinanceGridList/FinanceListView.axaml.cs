using DailyTracker.Application.Finances.ViewModels.FinanceListViewModel;

namespace DailyTracker.Views;

public sealed partial class FinanceListView : Page, IPageWithViewModel<FinanceGridListViewModel>
{
    public FinanceListView()
    {
        InitializeComponent();
    }

    #region ViewModel
    public FinanceGridListViewModel ViewModel
    {
        get => (FinanceGridListViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(nameof(ViewModel), typeof(FinanceGridListViewModel), typeof(FinanceListView), new PropertyMetadata(null));
    #endregion

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        this.RegisterElementForConnectedAnimation("animationKeyContentGrid", listSection);
    }

    public Task SetViewModelImpl(FinanceGridListViewModel viewModel)
    {
        if (!DispatcherQueue.HasThreadAccess)
        {
            return DispatcherQueue.EnqueueAsync(() => SetViewModelImpl(viewModel), DispatcherQueuePriority.High);
        }

        ViewModel = viewModel;
        return Task.CompletedTask;
    }

    public FinanceGridListViewModel PageViewModelImpl => ViewModel;
}
