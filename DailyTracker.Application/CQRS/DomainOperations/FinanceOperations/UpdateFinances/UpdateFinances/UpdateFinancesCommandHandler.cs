namespace DailyTracker.Application.DomainOperations;

internal sealed class UpdateFinancesCommandHandler:UpdateEntitiesCommandHandler<FinanceEntity>
{
    private readonly IMediator _mediator;

    public UpdateFinancesCommandHandler(IEntityRepository<FinanceEntity> entitiesRepository, IMessenger messenger, IMediator mediator)
        : base(entitiesRepository, messenger) => _mediator = mediator;

    public async override Task Handle(UpdateEntitiesCommand<FinanceEntity> request, CancellationToken cancellationToken)
    {
        var oldFinances = await _mediator.CreateStream(
            new GetEntitiesStreamQuery<FinanceEntity>(
                new BaseRequestConfig<FinanceEntity>(
                    Where: _ => request.Entities.Select(_ => _.Id).Contains(_.Id))),
            cancellationToken)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        await _mediator.Send(new HandleFinancesRelatedWalletUpdatesCommand(oldFinances, true), cancellationToken)
            .ConfigureAwait(false);

        await _mediator.Send(new HandleFinancesRelatedWalletUpdatesCommand(request.Entities), cancellationToken)
            .ConfigureAwait(false);

        await base.Handle(request, cancellationToken).ConfigureAwait(false);
    }
}