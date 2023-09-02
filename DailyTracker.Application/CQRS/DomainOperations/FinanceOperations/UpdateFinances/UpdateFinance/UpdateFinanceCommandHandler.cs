namespace DailyTracker.Application.DomainOperations;

internal sealed class UpdateFinanceCommandHandler: UpdateEntityCommandHandler<FinanceEntity>
{
    private readonly IMediator _mediator;

    public UpdateFinanceCommandHandler(IEntityRepository<FinanceEntity> entitiesRepository,IMessenger messenger,IMediator mediator)
        : base(entitiesRepository,messenger) => _mediator = mediator;

    public async override Task Handle(UpdateEntityCommand<FinanceEntity> request, CancellationToken cancellationToken)
    {
        var oldFinance = await _mediator.Send(new GetEntityByIdQuery<FinanceEntity>(request.Entity.Id), cancellationToken)
            .ConfigureAwait(false)
            ;

        await _mediator.Send(new HandleFinancesRelatedWalletUpdatesCommand(new[] { oldFinance }, true), cancellationToken)
            .ConfigureAwait(false);
        
        await _mediator.Send(new HandleFinancesRelatedWalletUpdatesCommand(new[] { request.Entity }), cancellationToken)
            .ConfigureAwait(false);

        await base.Handle(request, cancellationToken)
            .ConfigureAwait(false);
    }
}