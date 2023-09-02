namespace DailyTracker.Application.DomainOperations;

internal sealed class GetNotepointsForNoteStreamQueryHandler : IStreamRequestHandler<GetNotepointsForNoteStreamQuery, NotepointEntity>
{
    private readonly IEntityRepository<NotepointEntity> _notepointsRepository;

    public GetNotepointsForNoteStreamQueryHandler(IEntityRepository<NotepointEntity> notepointsRepository)
    {
        _notepointsRepository = notepointsRepository;
    }

    public IAsyncEnumerable<NotepointEntity> Handle(GetNotepointsForNoteStreamQuery query, CancellationToken cancellationToken)
    {
        return _notepointsRepository.GetAllAsEnumerable(new BaseRequestConfig<NotepointEntity>(Where:_ =>_.NoteId == query.NoteId));
    }
}