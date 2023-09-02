namespace DailyTracker.Base.Application.Services;

public interface INavigationInstance
{
    object Content { get; }

    bool CanGoBack { get; }
    bool CanGoForward { get; }
    bool CanNavigate { get; }

    object GetContentNavigationArgs { get; }
    Type GetContentViewModelType { get; }

    void Initialize(object frame, bool ClearHistory = false);

    Task<bool> Navigate<TViewModel>(object parameter = null);
    Task<bool> Navigate(Type viewModelType, object parameter = null);

    void SetListDataItemForNextConnectedAnimation(object item);

    Task<int> CreateNewViewAsync<TViewModel>(object parameter = null);
    Task<int> CreateNewViewAsync(Type viewModelType, object parameter = null);

    Task GoForward();
    Task GoBack();

    void ClearNavigationHistory();

    INavigationInstance ConfigureNavigatedToPreparationFunction(Func<object,Task> navigatedToPreparationFunction);
}
