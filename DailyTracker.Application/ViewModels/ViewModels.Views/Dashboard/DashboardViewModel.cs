namespace DailyTracker.Application.ViewModels;

public enum DashboardTabs
{
    Todos,
    Finances,
    Notes
}

public sealed partial class DashboardViewModel : ObservableObject , INavigatedTo
{
    private readonly INavigationInstance _navigationManager;
    public DashboardViewModel(INavigationInstance navigationInstance) => _navigationManager = navigationInstance;

    [ObservableProperty]
    private int selectedTab = -1;

    async partial void OnSelectedTabChanged(int value)
    {
#if false
        switch (value)
        {
            case 0:
                await _navigationManager.Navigate<TodosDashboardViewModel>().ConfigureAwait(false);
                break;
            case 1:
                await _navigationManager.Navigate<FinancesDashboardViewModel>().ConfigureAwait(false);
                break;
            case 2:
                await _navigationManager.Navigate<NotesDashboardViewModel>().ConfigureAwait(false);
                break;
        }
#endif
    }

    [RelayCommand]
    private void OnGoNext()
    {
        HandleTabChangeNavigation(1);
    }

    [RelayCommand]
    private void OnGoBack()
    {
        HandleTabChangeNavigation(-1);
    }

    private void HandleTabChangeNavigation(int tabSkip = 1)
    {
        SelectedTab = (SelectedTab + tabSkip) % 3;
    }

    public void InitializeNavigation(object frame)
    {
        _navigationManager.Initialize(frame);
    }

    public Task OnNavigatedTo(object parameter)
    {
        HandleTabChangeNavigation(0 - SelectedTab);
        return Task.CompletedTask;
    }
}
