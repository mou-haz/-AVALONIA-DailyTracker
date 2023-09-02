namespace DailyTracker.Application.DomainOperations;

internal sealed class MarkLogsAsReadCommandHandler : ICommandHandler<MarkLogsAsReadCommand>
{
    private readonly IEntityRepository<ApplogEntity> _applogsRepository;

    public MarkLogsAsReadCommandHandler(IEntityRepository<ApplogEntity> applogsRepository)
    {
        _applogsRepository = applogsRepository;
    }

    public async Task Handle(MarkLogsAsReadCommand request, CancellationToken cancellationToken)
    {
        await _applogsRepository.Update(
            new BaseRequestConfig<ApplogEntity>(
                Where: _ => !_.IsRead),

            new PropertyCallExpressions<ApplogEntity>().AddPropertyCall(_ => _.IsRead,true),

            cancellationToken)
            .ConfigureAwait(false);
    }
}