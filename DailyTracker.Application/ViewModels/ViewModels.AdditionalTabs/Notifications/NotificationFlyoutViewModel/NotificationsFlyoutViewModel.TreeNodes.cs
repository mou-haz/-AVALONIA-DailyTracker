using DailyTracker.Application.Services;

namespace DailyTracker.Application.ViewModels;

public sealed partial class NotificationFlyoutViewModel
{
    public ObservableCollection<TooltipItemDecoy> TreeNodes => new()
    {
        RequiredNotificationsNode,
        AlertsNotificationsNode,
        UpcomingNotificationsNode,
    };

    [ObservableProperty]
    TooltipItemDecoy upcomingNotificationsNode = new();

    [ObservableProperty]
    TooltipItemDecoy requiredNotificationsNode = new();

    [ObservableProperty]
    TooltipItemDecoy alertsNotificationsNode = new();

    public async Task<int> RefreshRequiredCount(CancellationToken cancellationToken = default)
    {
        var RequiredCount = await _mediator.Send(
            new GetEntitiesCountQuery<NotificationEntity>(
                //new BaseRequestConfig<NotificationEntity>(Where: _ => !_.Done)),
                new BaseRequestConfig<NotificationEntity>(Where: _ => _.Required)),
            cancellationToken)
            .ConfigureAwait(false);

        Messenger.Send(new NotificationUpdated(
            new NotificationUpdateStruct(
                State,
                RequiredCount)));

        return RequiredCount;
    }

    #region RefreshUpcomingNotifications
    private async Task RefreshUpcomingNotifications(CancellationToken cancellationToken = default)
    {
        var tempUpcomingNotificationsNode = new TooltipItemDecoy();

        //datetime =  "آخر تاريخ للتنبيه : " + upcome.LastDate?.ToString("(dd/MM/yyyy hh:mm tt)") ?? "لم يتم التنبيه من قبل"
        var Upcoming = await _mediator.CreateStream(
            new GetEntitiesAsStreamQuery<NotificationEntity, TooltipItemDecoy>(
                new SelectorRequestConfig<NotificationEntity, TooltipItemDecoy>(
                    Select: _ => new TooltipItemDecoy()
                    {
                        Text = $"{_.Title}" +
                                "\n آخر تاريخ للتنبيه : " +
                                (_.NotificationLastDueDate.HasValue ? _.NotificationLastDueDate.Value.ToString("(dd/MM/yyyy hh:mm tt)") : "لم يتم التنبيه من قبل"),
                        TooltipText = $"{_.Category} \n {_.Title} \n {_.Description} \n التنبيه : {_.NotificationFirstDueDate:(dd/MM/yyyy hh:mm tt)} \n {_.Frequency} : {_.FrequencyByDays} \n {_.Repeat} : {_.NumberOfRepititions} \n التنبيه القادم :  {_.NotificationNextDueDate.Value.ToString("(dd/MM/yyyy hh:mm tt)")}",
                        Tag = _.Id,
                    },
                    Where: _ => !_.Completed && _.Done), false),
                    //Where: _ => !_.Completed && !_.Required), false),
            cancellationToken)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        if (Upcoming.IsNullOrEmpty())
        {
            tempUpcomingNotificationsNode.Text = $"التنبيهات القادمة :: (0)";

            await DispatcherService.InvokeAsync(() => UpcomingNotificationsNode.Merge(tempUpcomingNotificationsNode))
                .ConfigureAwait(false);

            return;
        }

        tempUpcomingNotificationsNode.Text = $"التنبيهات القادمة :: ({Upcoming.Count})";
        tempUpcomingNotificationsNode.Children = new(Upcoming);

        await DispatcherService.InvokeAsync(() => UpcomingNotificationsNode.Merge(tempUpcomingNotificationsNode))
            .ConfigureAwait(false);
    }

    #endregion

    #region RefreshAlerts
    private async Task RefreshAlerts(CancellationToken cancellationToken = default)
    {
        var tempAlertNotificationsNode = new TooltipItemDecoy();

        var _todoAlertCount = await _mediator.Send(new GetEntitiesCountQuery<TodoEntity>(
                    new BaseRequestConfig<TodoEntity>(
                        Where: _ => _.Required
                        )), cancellationToken).ConfigureAwait(false);

        if (_todoAlertCount > 0)
        {
            var _text = $"{ResourcesLocalizationService.LoadLocalizedResource("RequiredTodosCount")}: {_todoAlertCount}";
            tempAlertNotificationsNode.Children.Add(new TooltipItemDecoy()
            {
                Text = _text,
                TooltipText = _text
            });
        }

        var _financeAlertCount = await _mediator.Send(new GetEntitiesCountQuery<FinanceEntity>(
                    new BaseRequestConfig<FinanceEntity>(
                        Where: _ => _.Required
                        )), cancellationToken).ConfigureAwait(false);

        if (_financeAlertCount > 0)
        {
            var _text = $"{ResourcesLocalizationService.LoadLocalizedResource("RequiredFinancesCount")}: {_financeAlertCount}";
            tempAlertNotificationsNode.Children.Add(new TooltipItemDecoy()
            {
                Text = _text,
                TooltipText = _text
            });
        }

        tempAlertNotificationsNode.Text = $"{ResourcesLocalizationService.LoadLocalizedResource("Alerts")} :: ({_todoAlertCount + _financeAlertCount})";
        tempAlertNotificationsNode.TooltipText = tempAlertNotificationsNode.Text;

        await DispatcherService.InvokeAsync(() => AlertsNotificationsNode.Merge(tempAlertNotificationsNode))
            .ConfigureAwait(false);
    }
    #endregion

    #region RefreshRequiredNotifications
    private async Task RefreshRequiredNotifications(CancellationToken cancellationToken = default)
    {
        var tempRequiredNotificationsNode = new TooltipItemDecoy();

        var Required = await _mediator.CreateStream(
            new GetEntitiesAsStreamQuery<NotificationEntity, TooltipItemDecoy>(
                new SelectorRequestConfig<NotificationEntity, TooltipItemDecoy>(
                    Select: _ => new TooltipItemDecoy()
                    {
                        Text = $"{_.Title}" +
                                "\n آخر تاريخ للتنبيه : " +
                                (_.NotificationLastDueDate.HasValue ? _.NotificationLastDueDate.Value.ToString("(dd/MM/yyyy hh:mm tt)") : "لم يتم التنبيه من قبل"),
                        TooltipText = $"{_.Category} \n {_.Title} \n {_.Description} \n بداية التنبيه : {_.NotificationFirstDueDate:(dd/MM/yyyy hh:mm tt)} \n {_.Frequency} : {_.FrequencyByDays} \n {_.Repeat} : {_.NumberOfRepititions} \n التنبيه القادم :"
                        + (_.NotificationNextDueDate.HasValue ? _.NotificationNextDueDate.Value.ToString("(dd/MM/yyyy hh:mm tt)") : "لا يوجد تنبيهات قادمة"),
                        Tag = _.Id,
                    },
                    //Where: _ => !_.Done), false),
                    Where: _ => _.Required), false),
            cancellationToken)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        if (Required.IsNullOrEmpty())
        {
            tempRequiredNotificationsNode.Text = $"التنبيهات المطلوبة :: (0)";

            await DispatcherService.InvokeAsync(() => RequiredNotificationsNode.Merge(tempRequiredNotificationsNode))
                .ConfigureAwait(false);

            return;
        }

        tempRequiredNotificationsNode.Text = $"التنبيهات المطلوبة :: ({Required.Count})";
        tempRequiredNotificationsNode.Children = new(Required);

        await DispatcherService.InvokeAsync(() => RequiredNotificationsNode.Merge(tempRequiredNotificationsNode))
            .ConfigureAwait(false);
    }
    #endregion
}