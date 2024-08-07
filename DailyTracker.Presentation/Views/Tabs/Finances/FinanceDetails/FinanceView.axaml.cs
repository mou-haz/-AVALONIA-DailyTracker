using DailyTracker.Application.Finances.ViewModels.FinanceDetailsViewModel;

namespace DailyTracker.Views;

public sealed partial class FinanceView : Page, IPageWithViewModel<FinanceDetailsViewModel>
{
    public FinanceView()
    {
        InitializeComponent();
    }

    #region ViewModel
    public FinanceDetailsViewModel ViewModel
    {
        get => (FinanceDetailsViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(nameof(ViewModel), typeof(FinanceDetailsViewModel), typeof(FinanceView), new PropertyMetadata(null));
    #endregion

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        this.RegisterElementForConnectedAnimation("animationListContentGrid", animationContentSection);
    }

    public Task SetViewModelImpl(FinanceDetailsViewModel viewModel)
    {
        if (!DispatcherQueue.HasThreadAccess)
        {
            return DispatcherQueue.EnqueueAsync(() => SetViewModelImpl(viewModel), DispatcherQueuePriority.High);
        }

        ViewModel = viewModel;
        return Task.CompletedTask;
    }

    public FinanceDetailsViewModel PageViewModelImpl => ViewModel;
}
