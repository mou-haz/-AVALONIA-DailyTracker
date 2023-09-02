namespace DailyTracker.Base.Application.Messages;

public sealed class DisableThisViewMessage : ViewMessageBase
{
    public DisableThisViewMessage(object sender,string message) 
        : base(sender,message)
    {
    }
}
