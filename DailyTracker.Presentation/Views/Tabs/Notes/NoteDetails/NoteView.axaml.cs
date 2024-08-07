using DailyTracker.Application.Notes.ViewModels;

namespace DailyTracker.Views;

public sealed partial class NoteView : Page, IPageWithViewModel<NoteDetailsViewModel>
{
    public NoteView()
    {
        this.InitializeComponent();
    }

    #region ViewModel
    public NoteDetailsViewModel ViewModel
    {
        get => (NoteDetailsViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(nameof(ViewModel), typeof(NoteDetailsViewModel), typeof(NoteView), new PropertyMetadata(null));
    #endregion

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        //await ViewModel.LoadAsync(e.Parameter as GenericDetailsLoadArgs).ConfigureAwait(false);
        this.RegisterElementForConnectedAnimation("animationListContentGrid", detailsSection);
    }

    public Task SetViewModelImpl(NoteDetailsViewModel viewModel)
    {
        if (!DispatcherQueue.HasThreadAccess)
        {
            return DispatcherQueue.EnqueueAsync(() => SetViewModelImpl(viewModel), DispatcherQueuePriority.High);
        }

        ViewModel = viewModel;
        return Task.CompletedTask;
    }

    public NoteDetailsViewModel PageViewModelImpl => ViewModel;
}