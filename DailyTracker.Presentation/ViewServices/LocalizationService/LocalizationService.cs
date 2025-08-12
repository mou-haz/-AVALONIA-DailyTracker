using DailyTracker.Application.Services.Localization;
using DailyTracker.Base.Application.Services.SettingService;

namespace DailyTracker.Application.Services;

public class LocalizationService : ILocalizationService
{
    public ValueTask SetToLocality(Localities newLocality)
    {
        LocalizationManager.Instance.SetCulture(new(newLocality.Value));
        return ValueTask.CompletedTask;
    }
}
