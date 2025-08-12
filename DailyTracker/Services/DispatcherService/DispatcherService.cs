using Avalonia.Threading;
using DailyTracker.Base.Application.Services.Dispatcher;
using DispatcherPriority = DailyTracker.Base.Application.Services.Dispatcher.DispatcherPriority;

namespace DailyTracker.Infrastructure.Services;

public sealed class DispatcherService : IDispatcherService
{
    public bool HasThreadAccess => Dispatcher.UIThread.CheckAccess();

    public void Initialize(object Dispatcher) => throw new NotImplementedException("[DispatcherService] Initialize");

    public async Task<T> InvokeAsync<T>(Func<T> function, DispatcherPriority priority = DispatcherPriority.Normal) =>
        await Dispatcher.UIThread.InvokeAsync(function, GetPriority(priority));

    public Task InvokeAsync(Func<Task> function, DispatcherPriority priority = DispatcherPriority.Normal) =>
        Dispatcher.UIThread.InvokeAsync(function, GetPriority(priority));

    public Task<T> InvokeAsync<T>(Func<Task<T>> function, DispatcherPriority priority = DispatcherPriority.Normal) =>
        Dispatcher.UIThread.InvokeAsync(function, GetPriority(priority));

    public Task InvokeAsync(Func<Task>[] function, DispatcherPriority priority = DispatcherPriority.Normal) =>
        Task.WhenAll(function.Select(_ => InvokeAsync(_)));

    public async Task InvokeAsync(Action action, DispatcherPriority priority = DispatcherPriority.Normal)
    {
        await Dispatcher.UIThread.InvokeAsync(action, GetPriority(priority));
    }

    public async ValueTask<T> InvokeAsync<T>(Func<ValueTask<T>> function,
        DispatcherPriority priority = DispatcherPriority.Normal) =>
        await Dispatcher.UIThread.InvokeAsync(() => function().AsTask(), GetPriority(priority));

    public Task InvokeAsync(IEnumerable<Func<Task>> function,
        DispatcherPriority priority = DispatcherPriority.Normal) =>
        Task.WhenAll(function.Select(taskFunc => InvokeAsync(taskFunc)));

    private static Avalonia.Threading.DispatcherPriority GetPriority(DispatcherPriority priority) => priority switch
    {
        DispatcherPriority.Low => Avalonia.Threading.DispatcherPriority.Background,
        DispatcherPriority.Normal => Avalonia.Threading.DispatcherPriority.Normal,
        DispatcherPriority.High => Avalonia.Threading.DispatcherPriority.Send,
        _ => Avalonia.Threading.DispatcherPriority.Background
    };
}