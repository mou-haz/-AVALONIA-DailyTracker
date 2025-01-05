using System.Collections.Generic;
using System.Threading.Tasks;
using DailyTracker.Application.Common.Helpers;
using DailyTracker.Application.Common.Services.SettingService;
using DailyTracker.Base.Application.Services.SettingService;

namespace DailyTracker.Services;
public sealed class TempLocalSettingsService : ILocalSettingsService
{
    private readonly IDictionary<string, object> _settings;
    public string GetFullPathForFileInPersistanceDataFolder(string fileName) => fileName;

    public string AppName => "App name";

//#if DEBUG
//    private static readonly string _appName = Assembly.GetExecutingAssembly().GetName().Name + "DEBUG";
//#else
//    private static readonly string _appName = Assembly.GetExecutingAssembly().GetName().Name;
//#endif

    public TempLocalSettingsService()
    {
        _settings = new Dictionary<string, object>();
    }

    public async Task<T> ReadSettingAsync<T>(string key, T _default)
    {
        if (_settings != null && _settings.TryGetValue(key, out var obj))
        {
            return await Json.ToObjectAsync<T>(obj.ToString());
        }

        return _default;
    }

    public T ReadSetting<T>(string key, T _default)
    {
        if (_settings != null && _settings.TryGetValue(key, out var obj))
        {
            return Json.ToObject<T>(obj.ToString());
        }

        return _default;
    }

    public async Task SaveSettingAsync<T>(string key, T value)
    {
        _settings[key] = await Json.StringifyAsync(value);
    }

    public void SaveSetting<T>(string key, T value)
    {
        _settings[key] = Json.Stringify(value);
    }
}
