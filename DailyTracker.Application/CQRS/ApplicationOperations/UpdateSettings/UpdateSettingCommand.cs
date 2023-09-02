namespace DailyTracker.Application.ApplicationOperations;
internal sealed record UpdateSettingCommand<T>(string PropertyName, T Value) : CommandBase;
