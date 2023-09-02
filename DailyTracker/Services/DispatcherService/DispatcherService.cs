using Avalonia.Threading;
using DailyTracker.Base.Application.Services;

namespace DailyTracker.Infrastructure.Services;

public sealed class DispatcherService : IDispatcherService
{
    public Task InvokeAsync(Action function, object _param = null)
    {
        if (function == null)
        {
            return Task.CompletedTask;
        }

        Dispatcher.UIThread.Post(function,DispatcherPriority.Background);
        return Task.CompletedTask;
    }

    public async Task<T> InvokeAsync<T>(Func<T> function, object _param = null)
    {
        return await Dispatcher.UIThread.InvokeAsync(function, DispatcherPriority.Background);
    }

    public async Task InvokeAsync(Func<Task> function, object _param = null)
    {
        await Dispatcher.UIThread.InvokeAsync(function, DispatcherPriority.Background).ConfigureAwait(false);
    }

    public async Task<T> InvokeAsync<T>(Func<Task<T>> function, object _param = null)
    {
        return await Dispatcher.UIThread.InvokeAsync(function, DispatcherPriority.Background).ConfigureAwait(false);
    }

    public async Task InvokeAsync(Func<Task>[] function, object _param = null)
    {
        await Task.WhenAll(function.Select(_ => InvokeAsync(_))).ConfigureAwait(false);
    }
}