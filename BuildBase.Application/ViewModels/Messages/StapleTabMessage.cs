namespace DailyTracker.Base.Application.Messages;

public sealed class TabTitleMessage : ValueChangedMessage<string>
{
    public TabTitleMessage(string title)
        : base(title) { }
}
