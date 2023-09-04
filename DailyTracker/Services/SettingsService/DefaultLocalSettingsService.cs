//using System.Configuration;
//using DailyTracker.Application.Helpers;

//namespace DailyTracker.Application.Services;

//internal sealed class DefaultLocalSettingsService : ILocalSettingsService
//{
//    string ILocalSettingsService.AppName => AppName;
//    public static string AppName => LocalizationManager.Instance[nameof(AppName)].ToString();

//    public T ReadSetting<T>(string key, T _default)
//    {
//        var _property = Settings.Settings.Default.PropertyValues.OfType<SettingsPropertyValue>().FirstOrDefault(_ => _.Name == key);

//        if (_property is not null)
//        {
//            return Json.ToObject<T>(_property.SerializedValue?.ToString());
//        }

//        SaveSetting(key, _default);
//        return _default;
//    }

//    public async Task<T> ReadSettingAsync<T>(string key, T _default)
//    {
//        var _property = Settings.Settings.Default.PropertyValues.OfType<SettingsPropertyValue>().FirstOrDefault(_ => _.Name == key);

//        if (_property is not null)
//        {
//            return await Json.ToObjectAsync<T>(_property.SerializedValue?.ToString()).ConfigureAwait(false);
//        }

//        await SaveSettingAsync(key, _default).ConfigureAwait(false);
//        return _default;
//    }

//    public void SaveSetting<T>(string key, T value)
//    {
//        var _toStore = Json.Stringify(value);
//        var _property = Settings.Settings.Default.PropertyValues[key];

//        if (_property is null)
//        {
//            Settings.Settings.Default.PropertyValues.Add(
//                new SettingsPropertyValue(
//                    new SettingsProperty(key)));
            
//            _property = Settings.Settings.Default.PropertyValues[key];
//        }

//        _property.SerializedValue = _toStore;

//        Settings.Settings.Default.Save();
//    }

//    public async Task SaveSettingAsync<T>(string key, T value)
//    {
//        var _toStore = await Json.StringifyAsync(value).ConfigureAwait(false);
//        var _property = Settings.Settings.Default.PropertyValues[key];

//        if (_property is null)
//        {
//            Settings.Settings.Default.PropertyValues.Add(
//                new SettingsPropertyValue(
//                    new SettingsProperty(key)));

//            _property = Settings.Settings.Default.PropertyValues[key];
//        }

//        _property.SerializedValue = _toStore;

//        Settings.Settings.Default.Save();
//    }
//}
