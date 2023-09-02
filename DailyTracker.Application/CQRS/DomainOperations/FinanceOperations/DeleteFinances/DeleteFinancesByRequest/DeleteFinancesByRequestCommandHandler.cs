namespace DailyTracker.Application.DomainOperations;

internal sealed class DeleteFinancesByRequestCommandHandler : DeleteEntitiesByRequestCommandHandler<FinanceEntity>
{
    private readonly IMediator _mediator;

    public DeleteFinancesByRequestCommandHandler(IEntityRepository<FinanceEntity> entitiesRepository, IMessenger messenger, IMediator mediator)
        : base(entitiesRepository, messenger) => _mediator = mediator;

    public async override Task Handle(DeleteEntitiesByRequestCommand<FinanceEntity> request, CancellationToken cancellationToken)
    {
        var entitiesIds = _entitiesRepository.GetAs(
            new SelectorRequestConfig<FinanceEntity, FinanceEntity>(
                _ => new() { Id = _.Id },
                Where: request.RequestConfig.Where,
                Skip: request.RequestConfig.Skip,
                Take: request.RequestConfig.Take));

        await base.Handle(request, cancellationToken).ConfigureAwait(false);

        await _mediator.Send(new HandleFinancesRelatedWalletUpdatesCommand(entitiesIds, true), cancellationToken)
            .ConfigureAwait(false);
    }
}