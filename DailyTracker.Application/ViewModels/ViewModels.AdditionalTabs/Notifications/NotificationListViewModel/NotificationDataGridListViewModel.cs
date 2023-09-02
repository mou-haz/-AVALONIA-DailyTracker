namespace DailyTracker.Application.ViewModels;

public sealed partial class NotificationDataGridListViewModel : GenericDataGridViewModel<NotificationModel, NotificationEntity>
{
    public override string ViewName { get; protected set; } = Resources.Notifications;

    public NotificationDataGridListViewModel(ICommonServices commonServices, IInfiniteAsyncSourceAdapter<NotificationModel, NotificationEntity> adapter)
       : base(commonServices, adapter)
    {
    }
}