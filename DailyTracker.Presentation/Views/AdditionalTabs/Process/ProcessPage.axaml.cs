using DailyTracker.Application.Process.ViewModel;

namespace DailyTracker.Views;

public sealed partial class ProcessPage : Page, IPageWithViewModel<ProcessViewModel>
{
    public ProcessPage()
    {
        InitializeComponent();
    }

    public object PageViewModel => ViewModel;

    #region ViewModel
    public ProcessViewModel ViewModel
    {
        get => (ProcessViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(nameof(ViewModel), typeof(ProcessViewModel), typeof(ProcessPage), new PropertyMetadata(null));
    #endregion

    public Task SetViewModelImpl(ProcessViewModel viewModel)
    {
        if (!DispatcherQueue.HasThreadAccess)
        {
            return DispatcherQueue.EnqueueAsync(() => SetViewModelImpl(viewModel), DispatcherQueuePriority.High);
        }

        ViewModel = viewModel;
        return Task.CompletedTask;
    }

    public ProcessViewModel PageViewModelImpl =>ViewModel;

}
