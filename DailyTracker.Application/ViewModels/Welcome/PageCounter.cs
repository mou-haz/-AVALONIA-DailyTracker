namespace DailyTracker.Application.ViewModels;

public sealed partial class PageCounter : ObservableObject
{
    private readonly int maxPagesCount;
    public Action OnCommandInvokedAction { get; set; }

    public PageCounter(int MaxPagesCount)
    {
        maxPagesCount = MaxPagesCount;
    }

    [ObservableProperty]
    private int _currentPage = 0;

    [RelayCommand(CanExecute = nameof(CanGoNext))]
    private void NextPage()
    {
        CurrentPage = (CurrentPage + 1) % maxPagesCount;
        NotifyChanges();
    }

    private bool CanGoNext()
    {
        return CurrentPage < maxPagesCount - 1;
    }

    [RelayCommand(CanExecute = nameof(CanGoPrevious))]
    private void PreviousPage()
    {
        CurrentPage = (CurrentPage - 1) % maxPagesCount;
        NotifyChanges();
    }

    private void NotifyChanges()
    {
        NextPageCommand.NotifyCanExecuteChanged();
        PreviousPageCommand.NotifyCanExecuteChanged();
        OnCommandInvokedAction();
    }

    private bool CanGoPrevious()
    {
        return CurrentPage > 0;
    }
}
