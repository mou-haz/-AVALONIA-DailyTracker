namespace DailyTracker.Application.ViewModels;

public sealed partial class NotificationGridListViewModel : GenericListViewModel<NotificationModel, NotificationEntity>
{
    public override string ViewName { get; protected set; } = Resources.Notifications;
    public NotificationGridListViewModel(
        ICommonServices commonServices)
        : base(commonServices) { }

    [RelayCommand(CanExecute = nameof(CanMarkSelection))]
    private async Task OnMarkSelectionDone(IList<object> SelectedItems, CancellationToken cancellationToken = default)
    {
        var Selected = SelectedItems.Cast<NotificationModel>();

        await DecorateTask(
            ExecuteMarkingNotificationsAsDone(Selected, cancellationToken),
            $"إنهاء {Selected.Count()} إشعار").ConfigureAwait(false);
    }

    private async Task ExecuteMarkingNotificationsAsDone(IEnumerable<NotificationModel> SelectedNotifications, CancellationToken cancellationToken)
    {
        var titleSummary = string.Join('\n', SelectedNotifications.Select(model => model.Title));

        var confirmMarkingNotifications = await _dialogService
            .ShowAsync(
            Resources.UpdateConfirm,
                string.Format(Resources.ConfirmMarkNotificationDoneMsg, titleSummary),
                Resources.ConfirmPosResponse,
                Resources.ConfirmNegResponse)
            .ConfigureAwait(false);

        if (!confirmMarkingNotifications.Value)
        {
            throw new OperationCanceledException(Resources.CancelledByUser);
        }

        var Ids = SelectedNotifications.Select(_ => _.Id);
        await _mediator.Send(new MarkNotificationAsDoneCommand(Ids), cancellationToken)
            .ConfigureAwait(false);
    }

    private bool CanMarkSelection(IList<object> _selectedItems)
    {
        return !_selectedItems.IsNullOrEmptyAs<NotificationModel>();
    }
}