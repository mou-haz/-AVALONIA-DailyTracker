namespace DailyTracker.Base.Application.Services;

public interface IViewCreator
{
    Task<int> CreateNewViewAsync<TViewModel>(object parameter = null);
    Task<int> CreateNewViewAsync(Type viewModelType, object parameter = null);
}
