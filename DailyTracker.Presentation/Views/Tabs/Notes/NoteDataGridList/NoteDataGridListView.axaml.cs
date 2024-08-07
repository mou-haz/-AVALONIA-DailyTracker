using DailyTracker.Application.Notes.ViewModels.NoteListViewModel;

namespace DailyTracker.Views;

public sealed partial class NoteDataGridListView : Page, IPageWithViewModel<NoteDataGridListViewModel>
{
    public NoteDataGridListView()
    {
        InitializeComponent();
    }

    #region ViewModel
    public NoteDataGridListViewModel ViewModel
    {
        get => (NoteDataGridListViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(nameof(ViewModel), typeof(NoteDataGridListViewModel), typeof(NoteDataGridListView), new PropertyMetadata(null));
    #endregion

    protected override void OnNavigatedTo(NavigationEventArgs e)
    {
        this.RegisterElementForConnectedAnimation("animationKeyContentGrid", listSection);
    }

    public NoteDataGridListViewModel PageViewModelImpl => ViewModel;

    public Task SetViewModelImpl(NoteDataGridListViewModel viewModel)
    {
        if (!DispatcherQueue.HasThreadAccess)
        {
            return DispatcherQueue.EnqueueAsync(() => SetViewModelImpl(viewModel), DispatcherQueuePriority.High);
        }

        ViewModel = viewModel;
        return Task.CompletedTask;
    }
}
