namespace DailyTracker.Application.ViewModels;

public sealed partial class NotificationFlyoutViewModel
{
    private bool CanMarkSelectionDoneCommand(IList<object> SelectedItems)
    {
        if (SelectedItems.IsNullOrEmpty())
        {
            return false;
        }

        return !SelectedItems.Any(_ => !ItemCanBeMarkedSelected(_));

        bool ItemCanBeMarkedSelected(object item) => RequiredNotificationsNode.Children.Contains(item) ||
            (item == RequiredNotificationsNode && RequiredNotificationsNode.Children?.Count > 0);
    }

    [RelayCommand(CanExecute = nameof(CanMarkSelectionDoneCommand))]
    private async Task OnMarkSelectionDone(IList<object> SelectedItems, CancellationToken cancellationToken = default)
    {
        IEnumerable<object> SelectedObjects = SelectedItems.Where(item => item != RequiredNotificationsNode).ToList();

        await DecorateTask(
            ExecuteMarkingNotificationsAsDone(SelectedObjects, cancellationToken),
            $"إنهاء {SelectedObjects.Count()} إشعار").ConfigureAwait(false);
    }

    private async Task ExecuteMarkingNotificationsAsDone(IEnumerable<object> SelectedObjects, CancellationToken cancellationToken)
    {
        var _selectedTooltipDecoys = SelectedObjects.Cast<TooltipItemDecoy>();
        var titleSummary = string.Join('\n', _selectedTooltipDecoys.Select(model => model.Text));

        var confirmMarkingNotifications = await _dialogService
            .ShowAsync(Resources.UpdateConfirm,
                       string.Format(Resources.ConfirmMarkNotificationDoneMsg, titleSummary),
                       Resources.ConfirmPosResponse,
                       Resources.ConfirmNegResponse)
            .ConfigureAwait(false);

        if (!confirmMarkingNotifications.Value)
        {
            throw new OperationCanceledException(Resources.CancelledByUser);
        }

        var Ids = _selectedTooltipDecoys.Select(_ => (long)_.Tag);
        await _mediator.Send(new MarkNotificationAsDoneCommand(Ids), cancellationToken)
            .ConfigureAwait(false);
    }

    [RelayCommand(CanExecute = nameof(CanDeleteSelectionCommand))]
    private async Task OnDeleteSelection(IList<object> SelectedItems, CancellationToken cancellationToken = default)
    {
        var SelectedObjects = SelectedItems.Where(item => item != RequiredNotificationsNode && item != UpcomingNotificationsNode).ToList();

        await DecorateTask(
            ExecuteNotificationsDeletion(SelectedObjects, cancellationToken),
            $"حذف {SelectedObjects.Count} إشعار").ConfigureAwait(false);
    }

    private async Task ExecuteNotificationsDeletion(List<object> SelectedObjects, CancellationToken cancellationToken)
    {
        var _selectedTooltipDecoys = SelectedObjects.Cast<TooltipItemDecoy>();
        var titleSummary = string.Join('\n', _selectedTooltipDecoys.Select(model => model.Text));

        var confirmDelete = await _dialogService.ShowAsync(
            "تأكيد الحذف",
            $"سيتم حذف جميع الإشعارات المختارة ؟! \n {titleSummary} \n ؟! هل أنت متأكد",
            "تأكيد",
            "إلغاء").ConfigureAwait(false);

        if (!confirmDelete.Value)
        {
            throw new OperationCanceledException(Resources.CancelledByUser);
        }

        var Ids = _selectedTooltipDecoys.Select(_ => (long)_.Tag);

        await _mediator.Send(
            new DeleteEntitiesByRequestCommand<NotificationEntity>(
                new BaseRequestConfig<NotificationEntity>(
                    Where: _ => Ids.Contains(_.Id)),
                false), cancellationToken)
            .ConfigureAwait(false);
    }

    private bool CanDeleteSelectionCommand(IList<object> SelectedItems)
    {
        if (SelectedItems.IsNullOrEmpty())
        {
            return false;
        }

        return !SelectedItems.Any(_ => !ItemCanBeDeleted(_));

        bool ItemCanBeDeleted(object item) =>
            RequiredNotificationsNode.Children.Contains(item) || UpcomingNotificationsNode.Children.Contains(item) ||
            (item == RequiredNotificationsNode && RequiredNotificationsNode.Children?.Count > 0) ||
            (item == UpcomingNotificationsNode && UpcomingNotificationsNode.Children?.Count > 0);
    }
}