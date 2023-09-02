using System.Runtime.CompilerServices;

namespace DailyTracker.Application.Services;

public interface ILocalSettingsService
{
    Task<T> ReadSettingAsync<T>(string key, T _default);
    T ReadSetting<T>(string key, T _default);

    Task SaveSettingAsync<T>(string key, T value);
    void SaveSetting<T>(string key, T value);

    string AppName { get; }

#if DEBUG
    public const string SqliteDbName = "DailyTrackerAppDb.db";
#else
    public const string SqliteDbName = "DailyTrackerAppDb";
#endif

    private void UpdateLocalSettingsProperty(object newValue, [CallerMemberName] string propertyName = null)
    {
        SaveSetting(propertyName, newValue);
    }

    private T GetLocalSettingsProperty<T>([CallerMemberName] string propertyName = null, T defaultValue = default)
    {
        return ReadSetting(propertyName, defaultValue);
    }

    DataProviderType DataProviderType
    {
        get => GetLocalSettingsProperty(defaultValue:DataProviderType.SQLite);
        set => UpdateLocalSettingsProperty(value);
    }

    string SQLConnectionString
    {
        get => GetLocalSettingsProperty(defaultValue:"");
        set => UpdateLocalSettingsProperty(value);
    }

    string WindowsHelloPublicKeyHint
    {
        get => GetLocalSettingsProperty(defaultValue:"");
        set => UpdateLocalSettingsProperty(value);
    }


    string SerialNumber
    {
        get => GetLocalSettingsProperty(defaultValue:"");
        set => UpdateLocalSettingsProperty(value);
    }

    string UserName
    {
        get => GetLocalSettingsProperty(defaultValue:"");
        set => UpdateLocalSettingsProperty(value);
    }

    bool Initiated
    {
        get => GetLocalSettingsProperty(defaultValue:false);
        set => UpdateLocalSettingsProperty(value);
    }

    int BackupInterval
    {
        get => GetLocalSettingsProperty(defaultValue:15);
        set => UpdateLocalSettingsProperty(value);
    }

    string BackupPath
    {
        get => GetLocalSettingsProperty(defaultValue:"");
        set => UpdateLocalSettingsProperty(value);
    }

    int NotificationRefreshMins
    {
        get => GetLocalSettingsProperty(defaultValue:10);
        set => UpdateLocalSettingsProperty(value);
    }

    int RecentCount
    {
        get => GetLocalSettingsProperty(defaultValue:10);
        set => UpdateLocalSettingsProperty(value);
    }

    bool RegularBackup
    {
        get => GetLocalSettingsProperty(defaultValue:false);
        set => UpdateLocalSettingsProperty(value);
    }

    bool UseWindowsHelloForLogin
    {
        get => GetLocalSettingsProperty(defaultValue:false);
        set => UpdateLocalSettingsProperty(value);
    }

    Localities Locality
    {
        get => GetLocalSettingsProperty(defaultValue:Localities.EnglishLocality);
        set => UpdateLocalSettingsProperty(value);
    }
}