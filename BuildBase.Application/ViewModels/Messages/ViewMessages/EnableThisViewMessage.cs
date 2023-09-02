namespace DailyTracker.Base.Application.Messages;

public sealed class EnableThisViewMessage : ViewMessageBase
{
    public EnableThisViewMessage(object sender,string message) 
        : base(sender,message)
    {
    }
}
