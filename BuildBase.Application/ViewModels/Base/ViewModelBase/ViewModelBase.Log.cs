namespace DailyTracker.Base.Application.ViewModels;

public abstract partial class ViewModelBase
{
    public async Task LogInformation(string Source, string Operation, string Message,object _toLog = null)
    {
        await Task.Run(() => _logService.Information("Source: {@Source}  \r\n Operation: {@Operation} \r\n Message: {@Message} \r\n Detailed description: {@ObjectToLog}", new object[] { Source, Operation, Message ,_toLog}))
            .ConfigureAwait(false);
    }

    public async Task LogWarning(string Source, string Operation, string Message, object _toLog = null)
    {
        await Task.Run(() => _logService.Warning("Source: {@Source}  \r\n Operation: {@Operation} \r\n Message: {@Message} \r\n Detailed description: {@ObjectToLog}", new object[] { Source, Operation, Message, _toLog }))
            .ConfigureAwait(false);
    }

    public async Task LogError(string source, string action, Exception exception, object _toLog = null)
    {
        await Task.Run(() => _logService.Error(exception,"Source: {@Source}  \r\n Operation: {@Operation} \r\n Detailed description: {@ObjectToLog}", new object[] { source, action, _toLog }))
            .ConfigureAwait(false);
    }

    public async Task LogResult(string source, string action, Result result)
    {
        switch (result.ResultType)
        {
            case ResultType.Ok:
                await LogInformation(source, action, result.Message, result.Description)
                    .ConfigureAwait(false);
                break;
            case ResultType.Warning:
                await LogWarning(source, action, result.Message, result.Description)
                    .ConfigureAwait(false);
                break;
            case ResultType.Error:
                await LogError(source, action, result.Exception, result.Description)
                    .ConfigureAwait(false);
                break;
        }
    }
}