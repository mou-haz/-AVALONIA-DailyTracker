using DailyTracker.Application.Common.Services.LocalizationService;

namespace DailyTracker.Application.Services;

public class LocalizationService : ILocalizationService
{
    public ValueTask SetToLocality(Localities newLocality)
    {
        LocalizationManager.Instance.SetCulture(new(newLocality.Value));
        return ValueTask.CompletedTask;
    }
}
