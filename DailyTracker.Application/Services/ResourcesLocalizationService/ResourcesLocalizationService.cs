using System.Runtime.CompilerServices;

namespace DailyTracker.Application.Services;
public static class ResourcesLocalizationService
{
    static ResourcesLocalizationService()
    {
    }

    public static string PropertyRequiredError => LoadLocalizedResource();

    public static string LoadLocalizedResource([CallerMemberName] string resourceName = null) =>
        Resources.ResourceManager.GetString(resourceName);
}
