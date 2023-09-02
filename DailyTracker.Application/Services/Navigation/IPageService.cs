namespace DailyTracker.Application.Services.Navigation;

public interface IPageService
{
    Type GetPageType(string key);
    Type GetPageType(Type viewModelType);
    Type GetPageType<TViewModel>();
    Type GetViewModelType(Type pageType);
    Type GetViewModelType(string Key);
}