namespace DailyTracker.Application.Services.Navigation;

public interface INavigatedTo<T>
    where T : notnull
{
    Task OnNavigatedTo(T parameter);
}

public interface INavigatedTo : INavigatedTo<object>
{
}