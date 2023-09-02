namespace DailyTracker.Application.Services;
public interface ILocalizationService
{
    public Task SetToLocality(Localities newLocality);
}
