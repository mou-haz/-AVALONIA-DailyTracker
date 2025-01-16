using DailyTracker.Application.Common.Helpers;
using DailyTracker.Application.Common.Services.Activation;
using DailyTracker.Base.Domain.Helpers.ResultRecords;

namespace DailyTracker.Application.Services;

internal sealed class RestartService : IApplicationLifeTimeService
{
    public ValueTask<Result> ExitAsync(object arg = null)
    {
        try
        {
            Environment.Exit(0);
            return ValueTask.FromResult(Result.Ok());
        }
        catch (Exception ex)
        {
            return ValueTask.FromResult<Result>(ex);
        }
    }

    public async ValueTask<Result> RestartAsync(object restartArg)
    {
        var _arguments = await Json.StringifyAsync(restartArg).ConfigureAwait(false);

        var appPath = Assembly.GetExecutingAssembly().Location;
        // App.Current.Rest(appPath, _arguments);
        //
        // Environment.Exit(0);

        return Result.Error($"RestartFailed : {"" /*_result.ToString()*/}");
    }
}