using DailyTracker.Application.Notes.ViewModels;

namespace DailyTracker.Views;

public sealed partial class NotePage : Page, IPageWithViewModel<NoteViewModel>
{
    public NotePage()
    {
        InitializeComponent();
    }

    public Task SetViewModelImpl(NoteViewModel viewModel)
    {
        if (!DispatcherQueue.HasThreadAccess)
        {
            return DispatcherQueue.EnqueueAsync(() => SetViewModelImpl(viewModel), DispatcherQueuePriority.High);
        }

        ViewModel = viewModel;
        return Task.CompletedTask;
    }

    public NoteViewModel PageViewModelImpl => ViewModel;

    #region ViewModel
    public NoteViewModel ViewModel
    {
        get => (NoteViewModel)GetValue(ViewModelProperty);
        set => SetValue(ViewModelProperty, value);
    }

    public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(nameof(ViewModel), typeof(NoteViewModel), typeof(NotePage), new PropertyMetadata(null));
    #endregion
}
