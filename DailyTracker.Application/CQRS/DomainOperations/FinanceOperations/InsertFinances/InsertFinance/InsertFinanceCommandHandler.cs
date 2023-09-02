namespace DailyTracker.Application.DomainOperations;

internal sealed class InsertFinanceCommandHandler : InsertEntityCommandHandler<FinanceEntity>
{
    private readonly IMediator _mediator;
    public InsertFinanceCommandHandler(IEntityRepository<FinanceEntity> entitiesRepository, IMessenger messenger, IMediator mediator)
        : base(entitiesRepository, messenger) => _mediator = mediator;

    public async override Task<long> Handle(InsertEntityCommand<FinanceEntity> request, CancellationToken cancellationToken)
    {
        var id = await base.Handle(request, cancellationToken).ConfigureAwait(false);

        await _mediator.Send(new HandleFinancesRelatedWalletUpdatesCommand(new[] { request.Entity }), cancellationToken)
            .ConfigureAwait(false);

        return id;
    }
}