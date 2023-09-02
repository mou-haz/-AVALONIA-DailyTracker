namespace DailyTracker.Base.Application.Messages;

public sealed class SettignsRequestMessage<T> : RequestMessage<T>
{
    public string SettingName { get; init; }
    public SettignsRequestMessage(string _settingsName) => SettingName = _settingsName;
}
