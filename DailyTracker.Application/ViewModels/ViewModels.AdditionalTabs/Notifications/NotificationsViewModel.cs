namespace DailyTracker.Application.ViewModels;

public sealed partial class NotificationViewModel : GenericModelHomeViewModel<NotificationModel, NotificationEntity>
{
    public override string ViewName => Resources.Notifications;
    public override IconSource Icon => new(new Uri(@$"{AppDomain.CurrentDomain.BaseDirectory}\Assets\AuxTabs_icons\notification_icons\notification.png"));

    public NotificationViewModel(ICommonServices commonServices)
        : base(commonServices)
    { 
    }

    public override IEnumerable<NavigationItem> NavigationItems
    {
        get
        {
            yield return new NavigationItem(typeof(NotificationDataGridListViewModel), "قائمة الإشعارات") { IconSource = new(0xEA37) };
            yield return new NavigationItem(typeof(NotificationDetailsViewModel),"إضافة إشعار جديد") { IconSource = new(0xE71D) };
        }
    }
}
