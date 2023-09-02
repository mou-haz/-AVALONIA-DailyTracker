namespace DailyTracker.Application.DomainOperations;

internal sealed class DeleteFinanceEntityCommandHandler : DeleteEntityCommandHandler<FinanceEntity>
{
    private readonly IMediator _mediator;

    public DeleteFinanceEntityCommandHandler(IEntityRepository<FinanceEntity> entitiesRepository,IMessenger messenger,IMediator mediator)
        : base(entitiesRepository,messenger) => _mediator = mediator;

    public async override Task Handle(DeleteEntityCommand<FinanceEntity> request, CancellationToken cancellationToken)
    {
        await base.Handle(request, cancellationToken).ConfigureAwait(false);
        await _mediator.Send(new HandleFinancesRelatedWalletUpdatesCommand(new[] { request.Entity }, true), cancellationToken)
            .ConfigureAwait(false);
    }
}