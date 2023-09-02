namespace DailyTracker.Application.ApplicationOperations;
internal sealed record GetSettingsQuery<T>(string SettingPropertyName,T DefaultValue = default) : QueryBase<T>;