namespace DailyTracker.Application.DomainOperations;

internal sealed class DeleteFinancesCommandHandler : DeleteEntitiesCommandHandler<FinanceEntity>
{
    private readonly IMediator _mediator;

    public DeleteFinancesCommandHandler(IEntityRepository<FinanceEntity> entitiesRepository, IMessenger messenger, IMediator mediator)
        : base(entitiesRepository, messenger) => _mediator = mediator;

    public async override Task Handle(DeleteEntitiesCommand<FinanceEntity> request, CancellationToken cancellationToken)
    {
        await base.Handle(request, cancellationToken).ConfigureAwait(false);
        await _mediator.Send(new HandleFinancesRelatedWalletUpdatesCommand(request.Entities, true), cancellationToken)
            .ConfigureAwait(false);
    }
}