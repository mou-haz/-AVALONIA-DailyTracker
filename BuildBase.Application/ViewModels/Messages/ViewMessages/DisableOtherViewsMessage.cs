namespace DailyTracker.Base.Application.Messages;

public sealed class DisableOtherViewsMessage : ViewMessageBase
{
    public DisableOtherViewsMessage(object sender,string message) 
        : base(sender,message)
    {
    }
}
