namespace DailyTracker.Application.DomainOperations;

internal sealed class GetShortcutChildrenStreamQueryHandler : IStreamRequestHandler<GetShortcutChildrenStreamQuery, ShortcutEntity>
{
    private readonly IEntityRepository<ShortcutEntity> _shortcutsRepository;

    public GetShortcutChildrenStreamQueryHandler(IEntityRepository<ShortcutEntity> shortcutsRepository)
    {
        _shortcutsRepository = shortcutsRepository;
    }

    public IAsyncEnumerable<ShortcutEntity> Handle(GetShortcutChildrenStreamQuery query, CancellationToken cancellationToken)
    {
        return _shortcutsRepository.GetAllAsEnumerable(new BaseRequestConfig<ShortcutEntity>(Where: _ => _.ParentId == query.ShortcutId));
    }
}

internal sealed class GetShortcutChildrenStreamQueryHandler<TReturn> : IStreamRequestHandler<GetShortcutChildrenStreamQuery<TReturn>, TReturn>
{
    private readonly IEntityRepository<ShortcutEntity> _shortcutsRepository;

    public GetShortcutChildrenStreamQueryHandler(IEntityRepository<ShortcutEntity> shortcutsRepository)
    {
        _shortcutsRepository = shortcutsRepository;
    }

    public IAsyncEnumerable<TReturn> Handle(GetShortcutChildrenStreamQuery<TReturn> query, CancellationToken cancellationToken)
    {
        return _shortcutsRepository.GetAsEnumerableAsync(
            new SelectorRequestConfig<ShortcutEntity, TReturn>(
                Select:query.SelectorExpression,
                Where: _ => _.ParentId == query.ShortcutId),
            false);
    }
}