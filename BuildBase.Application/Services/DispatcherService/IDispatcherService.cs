namespace DailyTracker.Base.Application.Services;

public interface IDispatcherService
{
    Task InvokeAsync(Action action, object _param = null);
    Task<T> InvokeAsync<T>(Func<T> function, object _param = null);
    Task InvokeAsync(Func<Task> function, object _param = null);
    Task<T> InvokeAsync<T>(Func<Task<T>> function, object _param = null);
    Task InvokeAsync(Func<Task>[] function, object _param = null);
}