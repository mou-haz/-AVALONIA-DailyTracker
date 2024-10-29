using DailyTracker.Base.Application.Services.DispatcherService;
using Action = System.Action;
using DispatcherPriority = DailyTracker.Base.Application.Services.DispatcherService.DispatcherPriority;

namespace DailyTracker.Presentation.Utilities.Decoys;

public sealed class MockDispatcherService : IDispatcherService
{
    public bool HasThreadAccess => Dispatcher.UIThread.CheckAccess();

    public void Initialize(object Dispatcher)
    {
    }

    private static Avalonia.Threading.DispatcherPriority GetPriority(DispatcherPriority priority) => priority switch
    {
        DispatcherPriority.Low => Avalonia.Threading.DispatcherPriority.Background,
        DispatcherPriority.Normal => Avalonia.Threading.DispatcherPriority.Normal,
        DispatcherPriority.High => Avalonia.Threading.DispatcherPriority.Send,
        _ => Avalonia.Threading.DispatcherPriority.Background
    };

    public async Task<T> InvokeAsync<T>(Func<T> function,DispatcherPriority priority = DispatcherPriority.Normal)
    {
        return await Dispatcher.UIThread.InvokeAsync(function, GetPriority(priority));
    }

    public Task InvokeAsync(Func<Task> function,DispatcherPriority priority = DispatcherPriority.Normal)
    {
        return Dispatcher.UIThread.InvokeAsync(function, GetPriority(priority));
    }

    public Task<T> InvokeAsync<T>(Func<Task<T>> function,DispatcherPriority priority = DispatcherPriority.Normal)
    {
        return Dispatcher.UIThread.InvokeAsync(function, GetPriority(priority));
    }

    public Task InvokeAsync(Func<Task>[] function,DispatcherPriority priority = DispatcherPriority.Normal)
    {
        return Task.WhenAll(function.Select(_ => InvokeAsync(_)));
    }

    public async Task InvokeAsync(Action action, DispatcherPriority priority = DispatcherPriority.Normal)
    {
        await Dispatcher.UIThread.InvokeAsync(action, GetPriority(priority));
    }

    public async ValueTask<T> InvokeAsync<T>(Func<ValueTask<T>> function, DispatcherPriority priority = DispatcherPriority.Normal)
    {
        return await Dispatcher.UIThread.InvokeAsync(() => function().AsTask(), GetPriority(priority));
    }

    public Task InvokeAsync(IEnumerable<Func<Task>> function, DispatcherPriority priority = DispatcherPriority.Normal) => throw new NotImplementedException();
}