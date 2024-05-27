/*using System.Threading;
using DailyTracker.Core.Services.ActivationService.ActivationInitializationTasks;

namespace DailyTracker.Application.Services;

public class DialogServiceInitializationTask(IDialogService dialogService) : IActivationInitializationTask
{
    public ValueTask ExecuteAsync(CancellationToken cancellationToken)
    {
        dialogService.Initialize(App.GetTopLevel);
        return ValueTask.CompletedTask;
    }
}*/