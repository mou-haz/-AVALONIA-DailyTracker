using System.Runtime.CompilerServices;

namespace DailyTracker.Application.DomainOperations;

internal sealed class MarkNotificationAsDoneCommandHandler : ICommandHandler<MarkNotificationAsDoneCommand>
{
    private readonly IMediator _mediator;

    public MarkNotificationAsDoneCommandHandler(IMediator mediator) => _mediator = mediator;

    public async Task Handle(MarkNotificationAsDoneCommand request, CancellationToken cancellationToken)
    {
        Guard.IsNotNull(request.NotificationIds);
        Guard.IsGreaterThan(request.NotificationIds.Count(), 0);

        var _notifications = _mediator.CreateStream(new GetEntitiesStreamQuery<NotificationEntity>(
            new BaseRequestConfig<NotificationEntity>(
                Where:
                _ => request.NotificationIds.Contains(_.Id))), cancellationToken);

        var _UpdatedNotifications = _notifications.SelectAwaitWithCancellation
            ((entity, token) =>
            {
                entity.NotificationLastDoneDate = DateTime.Now;

                return new ValueTask<NotificationEntity>(entity);
            });

        await _mediator.Send(new UpdateEntitiesCommand<NotificationEntity>(
                await _UpdatedNotifications.ToArrayAsync(cancellationToken).ConfigureAwait(false)), cancellationToken)
            .ConfigureAwait(false);
    }
}