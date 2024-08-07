using DailyTracker.Base.Application.ViewModels.ChartViewModelBase;

namespace DailyTracker.Presentation.Views;

public sealed partial class ChartFlyoutPage : Page, IPageWithViewModel<ChartFlyoutViewModelBase>
{
    public ChartFlyoutPage()
    {
        InitializeComponent();
    }

    #region ViewModel
    public ChartFlyoutViewModelBase ViewModel
    {
        get => (ChartFlyoutViewModelBase)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(nameof(ViewModel), typeof(ChartFlyoutViewModelBase), typeof(ChartFlyoutPage), new PropertyMetadata(null));
    #endregion

    public ChartFlyoutViewModelBase PageViewModelImpl => ViewModel;
    //TODO: using OxyPlot ??
    public Task SetViewModelImpl(ChartFlyoutViewModelBase viewModel)
    {
        if (!DispatcherQueue.HasThreadAccess)
        {
            return DispatcherQueue.EnqueueAsync(() => SetViewModelImpl(viewModel), DispatcherQueuePriority.High);
        }

        ViewModel = viewModel;
        return Task.CompletedTask;
    }

    //private async void Start(object sender, RoutedEventArgs e)
    //{
    //    var StopWatch = Stopwatch.StartNew();

    //    await ViewModel.LoadResultCommand.TryExecuteAsync();

    //    startOne.Text = "Elapsed_1: " + StopWatch.ElapsedMilliseconds + " ms";
    //}

    //private async void Start_2(object sender, RoutedEventArgs e)
    //{
    //    var StopWatch = Stopwatch.StartNew();

    //    await ViewModel.LoadResult_2Command.TryExecuteAsync();

    //    startTwo.Text = "Elapsed_2: " + StopWatch.ElapsedMilliseconds + " ms";
    //}
}
