using DailyTracker.MVVM.Notes.ViewModels.List;
using DispatcherPriority = Avalonia.Threading.DispatcherPriority;

namespace DailyTracker.Views;

public sealed partial class NoteDataGridListView : UserControl, IPageWithViewModel<NoteDataGridListViewModel>
{
    public NoteDataGridListView()
    {
        InitializeComponent();
    }

    public Task SetViewModelImpl(NoteDataGridListViewModel viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModelImpl(viewModel), DispatcherPriority.Send);
        }

        DataContext = viewModel;
        return Task.CompletedTask;
    }

    public NoteDataGridListViewModel PageViewModelImpl => DataContext as NoteDataGridListViewModel;
}
