using DailyTracker.Application.Services;

namespace DailyTracker.Application.ApplicationOperations;

internal sealed class UpdateSettingsCommandHandler : ICommandHandler<UpdateSettingsCommand>
{
    private readonly ILocalSettingsService _localSettingsService;

    public UpdateSettingsCommandHandler(ILocalSettingsService localSettingsService)
    {
        _localSettingsService = localSettingsService;
    }

    public async Task Handle(UpdateSettingsCommand request, CancellationToken cancellationToken)
    {
        foreach (var propValuePair in request.PropertyNameValuePair)
        {
            await _localSettingsService.SaveSettingAsync(propValuePair.Item1, propValuePair.Item2)
                .ConfigureAwait(false);
        }
    }
}
