using System.Windows.Input;

namespace DailyTracker.Base.Application.ViewModels;

public abstract partial class ViewModelBase
{
    public async Task<T> DecorateTask<T>(Task<T> taskToExecute, string taskName, ICommand cancellationCommand = null, T defaultResult = default)
    {
        var _stopWatch = Stopwatch.StartNew();
        try
        {
            await StartOperationWithStatus($"جاري {taskName} ...", cancellationCommand: cancellationCommand).ConfigureAwait(false);

            var _result = await taskToExecute.ConfigureAwait(false);

            await EndOperationWithStatus($"{taskName} تم بنجاح!", _stopWatch.Elapsed, MessageType.Good).ConfigureAwait(false);
            return _result;
        }
        catch (OperationCanceledException)
        {
            await EndOperationWithStatus($"تم إلغاء {taskName} بواسطة المستخدم", _stopWatch.Elapsed, MessageType.Warning).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            await EndOperationWithStatus($"فشل {taskName}! راجع السجلات", _stopWatch.Elapsed, MessageType.Error).ConfigureAwait(false);
            await LogError(GetType().Name, taskName, ex).ConfigureAwait(false);
        }
        return defaultResult;
    }

    public async Task DecorateTask(Task taskToExecute, string taskName, ICommand cancellationCommand = null)
    {
        await DecorateTask(taskToExecute.ContinueWith(_ => Task.FromResult<object>(null)), taskName, cancellationCommand, null)
            .ConfigureAwait(false);
    }

    public async Task DecorateTask(Func<Task> taskToExecute, string taskName, ICommand cancellationCommand = null)
    {
        await DecorateTask(taskToExecute(), taskName, cancellationCommand)
            .ConfigureAwait(false);
    }

    //STATUS MESSAGES FROM INVENTORY MICROSOFT PROJECT
    public async Task StartOperationWithStatus(string message, MessageType messageType = MessageType.Information, ICommand cancellationCommand = null)
    {
        StatusMessage($"‫ {DateTime.Now:t} ‬ :: {message}", messageType);

        await StartLoading(message, 0, cancellationCommand).ConfigureAwait(false);

        await DispatcherService.InvokeAsync(() =>
        {
            IsEnabled = false;
        }).ConfigureAwait(false);
    }

    public async Task EndOperationWithStatus(string message, TimeSpan Elapsed, MessageType messageType = MessageType.Information)
    {
        StatusMessage($"\u202B {DateTime.Now:t} :: \u202C {message} ({Elapsed.TotalSeconds:#0.000} {Resources.Seconds})", messageType);
        //StatusMessage($"\u202B {DateTime.Now.AddMinutes(2):t} :: \u202C {message} ({_stopwatch.Elapsed.TotalSeconds:#0.000} {Resources.Seconds}) \u202B:: {DateTime.Now:t}\u202C", messageType);

        await DispatcherService.InvokeAsync(() =>
        {
            IsEnabled = true;

        }).ConfigureAwait(false);

        await EndLoading().ConfigureAwait(false);
    }

    public void StatusReady()
    {
        Messenger.Send(new StateReportMessage(new MessageStruct(Resources.Ready)));
    }

    public void StatusMessage(string message, MessageType messageType = MessageType.Information)
    {
        Messenger.Send(new StateReportMessage(new MessageStruct(message, Type: messageType)));
    }

    public void StatusError(string message)
    {
        Messenger.Send(new StateReportMessage(new(message, "", MessageType.Error)));
    }
}