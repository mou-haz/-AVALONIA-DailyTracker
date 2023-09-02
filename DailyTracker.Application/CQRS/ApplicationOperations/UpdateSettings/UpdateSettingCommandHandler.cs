using DailyTracker.Application.Services;

namespace DailyTracker.Application.ApplicationOperations;

internal sealed class UpdateSettingCommandHandler<T> : ICommandHandler<UpdateSettingCommand<T>>
{
    private readonly ILocalSettingsService _localSettingsService;

    public UpdateSettingCommandHandler(ILocalSettingsService localSettingsService)
    {
        _localSettingsService = localSettingsService;
    }

    public async Task Handle(UpdateSettingCommand<T> request, CancellationToken cancellationToken)
    {
        await _localSettingsService.SaveSettingAsync(request.PropertyName,request.Value)
            .ConfigureAwait(false);
    }
}