namespace DailyTracker.Base.Application.Services;

public sealed class ViewCreator : IViewCreator
{
    private readonly INavigationService _navigationService;
    public ViewCreator(INavigationService navigationService) => _navigationService = navigationService;

    public async Task<int> CreateNewViewAsync<TViewModel>(object parameter = null)
    {
        return await _navigationService.CreateNewViewAsync<TViewModel>(parameter);
    }

    public async Task<int> CreateNewViewAsync(Type viewModelType, object parameter = null)
    {
        return await _navigationService.CreateNewViewAsync(viewModelType, parameter);
    }
}