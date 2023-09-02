using DailyTracker.Base.Application.Services;

namespace DailyTracker.Base.Application.Messages;

public class ViewMessageBase
{
    private object _sender;
    public object Sender
    {
        get => _sender;
        set => _sender = value;
    }

    private string _message;
    private ICommonServices commonServices;

    public string Message
    {
        get=> _message;
        set => _message = value;
    }
    public ViewMessageBase(object sender, string message)
    {
        Sender = sender;
        Message = message;
    }

    public ViewMessageBase(ICommonServices commonServices)
    {
        this.commonServices = commonServices;
    }
}
