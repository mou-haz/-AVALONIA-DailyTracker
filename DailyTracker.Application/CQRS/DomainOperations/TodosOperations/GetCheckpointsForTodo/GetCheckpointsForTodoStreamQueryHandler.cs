namespace DailyTracker.Application.DomainOperations;

internal sealed class GetCheckpointsForTodoStreamQueryHandler : IStreamRequestHandler<GetCheckpointsForTodoStreamQuery, CheckpointEntity>
{
    private readonly IEntityRepository<CheckpointEntity> _checkpointsRepository;

    public GetCheckpointsForTodoStreamQueryHandler(IEntityRepository<CheckpointEntity> checkpointsRepository)
    {
        _checkpointsRepository = checkpointsRepository;
    }

    public IAsyncEnumerable<CheckpointEntity> Handle(GetCheckpointsForTodoStreamQuery query, CancellationToken cancellationToken)
    {
        return _checkpointsRepository.GetAllAsEnumerable(new BaseRequestConfig<CheckpointEntity>(Where:_ =>_.TodoId == query.TodoId));
    }
}