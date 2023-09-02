namespace DailyTracker.Application.Services;

public class LocalizationService : ILocalizationService
{
    public Task SetToLocality(Localities newLocality)
    {
        LocalizationManager.Instance.SetCulture(new(newLocality.Value));
        return Task.CompletedTask;
    }
}
