namespace DailyTracker.Base.Application.Messages;

public sealed class EnableOtherViewsMessage : ViewMessageBase
{
    public EnableOtherViewsMessage(object sender,string message) 
        : base(sender,message)
    {
    }
}
