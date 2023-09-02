namespace DailyTracker.Application.DomainOperations;

internal sealed class WriteShortcutAccessCommandHandler : ICommandHandler<WriteShortcutAccessCommand>
{
    private readonly IEntityRepository<ShortcutAccessEntity> _shortcutAccessRepository;

    public WriteShortcutAccessCommandHandler(IEntityRepository<ShortcutAccessEntity> shortcutAccessRepository)
    {
        _shortcutAccessRepository = shortcutAccessRepository;
    }

    public async Task Handle(WriteShortcutAccessCommand request, CancellationToken cancellationToken)
    {
        Guard.IsNotNull(request.ShortcutId);
        Guard.IsGreaterThan(request.ShortcutId, 0);

        var access = new ShortcutAccessEntity()
        {
            ShortcutId = request.ShortcutId,
            Datetime = DateTime.Now,
        };

        await _shortcutAccessRepository.Insert(access, cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }
}