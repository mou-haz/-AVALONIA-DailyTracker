namespace DailyTracker.Application.ViewModels;

public sealed partial class NotificationDetailsViewModel : GenericDetailsViewModel<NotificationModel,NotificationEntity>
{
    public override string ViewName => Resources.Notifications;
    public NotificationDetailsViewModel(ICommonServices commonServices)
        : base(commonServices)
    {
    }

    protected override void OnSelectedValueChanged(object sender, PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(NotificationModel.Frequency):
            case nameof(NotificationModel.Repeat):
                SelectPropertyCommand.TryExecute();
                goto default;
            default:
                base.OnSelectedValueChanged(sender, e);
                break;
        }
    }

    public override Task CancelItemSelection()
    {
        Item.NotificationLastDoneDate = null;
        return base.CancelItemSelection();
    }
}