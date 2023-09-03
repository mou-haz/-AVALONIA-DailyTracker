using Avalonia.Threading;
using DailyTracker.Base.Application.Services;

namespace DailyTracker.Infrastructure.Services;

public sealed class DispatcherService : IDispatcherService
{
    public async Task InvokeAsync(Action function, object _param = null)
    {
        if (function == null)
        {
            return;
        }

        await Dispatcher.UIThread.InvokeAsync(function, GetPriority(_param));
    }

    private static DispatcherPriority GetPriority(object _param)
    {
        return _param is DispatcherPriority dispatcherPriority
                    ? dispatcherPriority
                    : DispatcherPriority.Background;
    }

    public async Task<T> InvokeAsync<T>(Func<T> function, object _param = null)
    {
        return await Dispatcher.UIThread.InvokeAsync(function, GetPriority(_param));
    }

    public async Task InvokeAsync(Func<Task> function, object _param = null)
    {
        await Dispatcher.UIThread.InvokeAsync(function, GetPriority(_param)).ConfigureAwait(false);
    }

    public async Task<T> InvokeAsync<T>(Func<Task<T>> function, object _param = null)
    {
        return await Dispatcher.UIThread.InvokeAsync(function, GetPriority(_param)).ConfigureAwait(false);
    }

    public async Task InvokeAsync(Func<Task>[] function, object _param = null)
    {
        await Task.WhenAll(function.Select(_ => InvokeAsync(_))).ConfigureAwait(false);
    }
}