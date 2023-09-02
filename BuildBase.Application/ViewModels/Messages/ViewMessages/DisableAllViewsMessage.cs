namespace DailyTracker.Base.Application.Messages;

public sealed class DisableAllViewsMessage : ViewMessageBase
{
    public DisableAllViewsMessage(object sender, string message)
        : base(sender, message)
    {
    }
}