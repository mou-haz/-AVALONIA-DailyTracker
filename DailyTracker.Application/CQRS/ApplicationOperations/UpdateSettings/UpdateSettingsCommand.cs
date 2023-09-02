namespace DailyTracker.Application.ApplicationOperations;

internal sealed record UpdateSettingsCommand(params Tuple<string,object>[] PropertyNameValuePair) : CommandBase;
