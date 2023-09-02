namespace DailyTracker.Base.Application.Services;

public interface INotificationSerivce
{
    public void Initialize(object appNotification);
    void Show(Result result);
    void Show(string good_operation);
    void Show(string title, Exception ex);
    void Show(string title, string content, MessageType type, int duration = 2000);
}