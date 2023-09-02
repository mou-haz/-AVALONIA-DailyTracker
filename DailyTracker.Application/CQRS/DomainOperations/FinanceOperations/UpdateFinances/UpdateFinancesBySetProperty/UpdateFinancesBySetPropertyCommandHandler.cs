namespace DailyTracker.Application.DomainOperations;

internal sealed class UpdateFinancesBySetPropertyCommandHandler : UpdateEntitiesBySetPropertyCommandHandler<FinanceEntity>
{
    private readonly IMediator _mediator;

    public UpdateFinancesBySetPropertyCommandHandler(IEntityRepository<FinanceEntity> entitiesRepository, IMessenger messenger, IMediator mediator)
        : base(entitiesRepository, messenger) => _mediator = mediator;

    public async override Task Handle(UpdateEntitiesBySetPropertyCommand<FinanceEntity> request, CancellationToken cancellationToken)
    {
        var oldFinances = await _mediator.CreateStream(
            new GetEntitiesStreamQuery<FinanceEntity>(request.RequestConfig),
            cancellationToken)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        await _mediator.Send(new HandleFinancesRelatedWalletUpdatesCommand(oldFinances, true), cancellationToken)
            .ConfigureAwait(false);
        
        await base.Handle(request, cancellationToken).ConfigureAwait(false);

        var newFinances = await _mediator.CreateStream(
            new GetEntitiesStreamQuery<FinanceEntity>(request.RequestConfig),
            cancellationToken)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        await _mediator.Send(new HandleFinancesRelatedWalletUpdatesCommand(newFinances), cancellationToken)
            .ConfigureAwait(false);
    }
}