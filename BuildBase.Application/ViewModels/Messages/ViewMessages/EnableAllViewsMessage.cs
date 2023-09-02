namespace DailyTracker.Base.Application.Messages;

public sealed class EnableAllViewsMessage : ViewMessageBase
{
    public EnableAllViewsMessage(object sender, string message) 
        : base(sender, message)
    {
    }
}
