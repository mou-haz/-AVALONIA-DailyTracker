using Azure;
using DailyTracker.Application.Notes.ViewModels;
using DailyTracker.Application.Notes.ViewModels.DetailsViewModel;
using FluentAvalonia.UI.Navigation;

namespace DailyTracker.Views;

public sealed partial class NoteView : UserControl, IPageWithViewModel<NoteDetailsViewModel>
{
    public NoteView()
    {
        this.InitializeComponent();
    }

    public NoteDetailsViewModel PageViewModelImpl => DataContext as NoteDetailsViewModel;

    public Task SetViewModelImpl(NoteDetailsViewModel viewModel)
    {
        if (!Dispatcher.UIThread.CheckAccess())
        {
            return Dispatcher.UIThread.InvokeAsync(() => SetViewModelImpl(viewModel), DispatcherPriority.Send);
        }

        DataContext = viewModel;
        return Task.CompletedTask;
    }
}