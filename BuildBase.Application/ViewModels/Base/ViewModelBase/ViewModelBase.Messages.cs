namespace DailyTracker.Base.Application.ViewModels;

public abstract partial class ViewModelBase
{
    public void EnableThisView(string message = null)
    {
        message = message ?? Resources.Ready;
        Messenger.Send(new EnableThisViewMessage(this, message));
    }
    public void DisableThisView(string message)
    {
        Messenger.Send(new DisableThisViewMessage(this, message));
    }

    public void EnableOtherViews(string message = null)
    {
        message = message ?? Resources.Ready;
        Messenger.Send(new EnableOtherViewsMessage(this, message));
    }

    public void DisableOtherViews(string message)
    {
        Messenger.Send(new DisableOtherViewsMessage(this, message));

    }

    public void EnableAllViews(string message = null)
    {
        message = message ?? Resources.Ready;
        Messenger.Send(new EnableAllViewsMessage(this, message));

    }

    public void DisableAllViews(string message)
    {
        Messenger.Send(new DisableAllViewsMessage(this, message));
    }
}
