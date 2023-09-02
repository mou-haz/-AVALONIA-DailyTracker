using DailyTracker.Application.Services;

namespace DailyTracker.Application.ApplicationOperations;
internal sealed class GetSettingsQueryHandler<T> : IQueryHandler<GetSettingsQuery<T>, T>
{
    private readonly ILocalSettingsService _localSettingsService;

    public GetSettingsQueryHandler(ILocalSettingsService localSettingsService)
    {
        _localSettingsService = localSettingsService;
    }

    public async Task<T> Handle(GetSettingsQuery<T> request, CancellationToken cancellationToken)
    {
        return await _localSettingsService.ReadSettingAsync(request.SettingPropertyName,request.DefaultValue)
            .ConfigureAwait(false);
    }
}
